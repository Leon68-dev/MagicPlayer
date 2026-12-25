#include "WasapiRenderer.h"

#include <Windows.h>
#include <Audioclient.h>
#include <Mmdeviceapi.h>
#include <avrt.h>
#include <ks.h>
#include <ksmedia.h>
#include <wrl/client.h>

#include <algorithm>
#include <cmath>
#include <cstdint>
#include <cstring>
#include <vector>

namespace rp_audio
{
    namespace
    {
        constexpr REFERENCE_TIME kSharedBufferDuration = 600000; // 60 ms in 100-ns units.
        constexpr double kTicksPerSecond = 10000000.0;

        enum class OutputSampleFormat
        {
            Float32,
            Pcm32,
            Pcm16
        };

        DWORD GetChannelMask(uint32_t channels) noexcept
        {
            switch (channels)
            {
            case 1:
                return SPEAKER_FRONT_CENTER;
            case 2:
                return SPEAKER_FRONT_LEFT | SPEAKER_FRONT_RIGHT;
            case 4:
                return SPEAKER_FRONT_LEFT | SPEAKER_FRONT_RIGHT | SPEAKER_BACK_LEFT | SPEAKER_BACK_RIGHT;
            case 6:
                return SPEAKER_FRONT_LEFT | SPEAKER_FRONT_RIGHT | SPEAKER_FRONT_CENTER | SPEAKER_LOW_FREQUENCY | SPEAKER_BACK_LEFT | SPEAKER_BACK_RIGHT;
            case 8:
                return KSAUDIO_SPEAKER_7POINT1_SURROUND;
            default:
                return channels < 32 ? ((1u << channels) - 1u) : 0u;
            }
        }

        void FillExtensibleFormat(WAVEFORMATEXTENSIBLE& wf, const AudioFormat& format, OutputSampleFormat sampleFormat) noexcept
        {
            std::memset(&wf, 0, sizeof(wf));
            const uint16_t bytesPerSample = sampleFormat == OutputSampleFormat::Pcm16 ? 2 : 4;
            wf.Format.wFormatTag = WAVE_FORMAT_EXTENSIBLE;
            wf.Format.nChannels = static_cast<WORD>(format.channels);
            wf.Format.nSamplesPerSec = format.sampleRate;
            wf.Format.wBitsPerSample = static_cast<WORD>(bytesPerSample * 8);
            wf.Format.nBlockAlign = static_cast<WORD>(format.channels * bytesPerSample);
            wf.Format.nAvgBytesPerSec = wf.Format.nSamplesPerSec * wf.Format.nBlockAlign;
            wf.Format.cbSize = sizeof(WAVEFORMATEXTENSIBLE) - sizeof(WAVEFORMATEX);
            wf.Samples.wValidBitsPerSample = wf.Format.wBitsPerSample;
            wf.dwChannelMask = GetChannelMask(format.channels);
            wf.SubFormat = sampleFormat == OutputSampleFormat::Float32 ? KSDATAFORMAT_SUBTYPE_IEEE_FLOAT : KSDATAFORMAT_SUBTYPE_PCM;
        }

        uint32_t NextFastRand(uint32_t& state) noexcept
        {
            state = state * 1664525u + 1013904223u;
            return state;
        }

        void WriteConvertedSamples(BYTE* destination, const float* source, size_t sampleCount, OutputSampleFormat sampleFormat, uint32_t& rngState) noexcept
        {
            if (sampleFormat == OutputSampleFormat::Float32)
            {
                std::memcpy(destination, source, sampleCount * sizeof(float));
                return;
            }

            if (sampleFormat == OutputSampleFormat::Pcm32)
            {
                auto* dst = reinterpret_cast<int32_t*>(destination);
                for (size_t i = 0; i < sampleCount; ++i)
                {
                    const double clamped = std::clamp(static_cast<double>(source[i]), -1.0, 1.0);
                    dst[i] = static_cast<int32_t>(std::llround(clamped * 2147483647.0));
                }
                return;
            }

            auto* dst = reinterpret_cast<int16_t*>(destination);
            constexpr double invRange = 1.0 / 4294967296.0;
            for (size_t i = 0; i < sampleCount; ++i)
            {
                const double r1 = static_cast<double>(NextFastRand(rngState)) * invRange;
                const double r2 = static_cast<double>(NextFastRand(rngState)) * invRange;
                const double dither = (r1 - r2) / 32768.0;
                const double clamped = std::clamp(static_cast<double>(source[i]) + dither, -1.0, 1.0);
                dst[i] = static_cast<int16_t>(std::llround(clamped * 32767.0));
            }
        }

        bool TryInitializeExclusive(IMMDevice* device, const AudioFormat& format, Microsoft::WRL::ComPtr<IAudioClient>& outClient, OutputSampleFormat& outFormat) noexcept
        {
            const OutputSampleFormat candidates[] = { OutputSampleFormat::Float32, OutputSampleFormat::Pcm32, OutputSampleFormat::Pcm16 };

            for (OutputSampleFormat candidate : candidates)
            {
                Microsoft::WRL::ComPtr<IAudioClient> client;
                if (FAILED(device->Activate(__uuidof(IAudioClient), CLSCTX_ALL, nullptr, reinterpret_cast<void**>(client.GetAddressOf()))) || !client)
                {
                    return false;
                }

                WAVEFORMATEXTENSIBLE wf{};
                FillExtensibleFormat(wf, format, candidate);
                if (client->IsFormatSupported(AUDCLNT_SHAREMODE_EXCLUSIVE, reinterpret_cast<const WAVEFORMATEX*>(&wf), nullptr) != S_OK)
                {
                    continue;
                }

                REFERENCE_TIME defaultPeriod = 0;
                REFERENCE_TIME minPeriod = 0;
                if (FAILED(client->GetDevicePeriod(&defaultPeriod, &minPeriod)) || defaultPeriod <= 0)
                {
                    defaultPeriod = 100000;
                }

                HRESULT hr = client->Initialize(AUDCLNT_SHAREMODE_EXCLUSIVE, AUDCLNT_STREAMFLAGS_EVENTCALLBACK, defaultPeriod, defaultPeriod, reinterpret_cast<const WAVEFORMATEX*>(&wf), nullptr);
                if (hr == AUDCLNT_E_BUFFER_SIZE_NOT_ALIGNED)
                {
                    UINT32 alignedFrames = 0;
                    if (FAILED(client->GetBufferSize(&alignedFrames)) || alignedFrames == 0)
                    {
                        continue;
                    }

                    const REFERENCE_TIME alignedDuration = static_cast<REFERENCE_TIME>((kTicksPerSecond * static_cast<double>(alignedFrames) / static_cast<double>(format.sampleRate)) + 0.5);
                    client.Reset();
                    if (FAILED(device->Activate(__uuidof(IAudioClient), CLSCTX_ALL, nullptr, reinterpret_cast<void**>(client.GetAddressOf()))) || !client)
                    {
                        return false;
                    }

                    hr = client->Initialize(AUDCLNT_SHAREMODE_EXCLUSIVE, AUDCLNT_STREAMFLAGS_EVENTCALLBACK, alignedDuration, alignedDuration, reinterpret_cast<const WAVEFORMATEX*>(&wf), nullptr);
                }

                if (SUCCEEDED(hr))
                {
                    outClient = std::move(client);
                    outFormat = candidate;
                    return true;
                }
            }

            return false;
        }

        bool TryInitializeShared(IMMDevice* device, const AudioFormat& format, Microsoft::WRL::ComPtr<IAudioClient>& outClient) noexcept
        {
            Microsoft::WRL::ComPtr<IAudioClient> client;
            if (FAILED(device->Activate(__uuidof(IAudioClient), CLSCTX_ALL, nullptr, reinterpret_cast<void**>(client.GetAddressOf()))) || !client)
            {
                return false;
            }

            WAVEFORMATEXTENSIBLE wf{};
            FillExtensibleFormat(wf, format, OutputSampleFormat::Float32);

            // Try exact format match first to avoid unnecessary resampling.
            HRESULT hr = client->Initialize(AUDCLNT_SHAREMODE_SHARED, AUDCLNT_STREAMFLAGS_EVENTCALLBACK, kSharedBufferDuration, 0, reinterpret_cast<const WAVEFORMATEX*>(&wf), nullptr);
            if (SUCCEEDED(hr))
            {
                outClient = std::move(client);
                return true;
            }

            client.Reset();
            if (FAILED(device->Activate(__uuidof(IAudioClient), CLSCTX_ALL, nullptr, reinterpret_cast<void**>(client.GetAddressOf()))) || !client)
            {
                return false;
            }

            const DWORD flags = AUDCLNT_STREAMFLAGS_EVENTCALLBACK | AUDCLNT_STREAMFLAGS_AUTOCONVERTPCM | AUDCLNT_STREAMFLAGS_SRC_DEFAULT_QUALITY;
            hr = client->Initialize(AUDCLNT_SHAREMODE_SHARED, flags, kSharedBufferDuration, 0, reinterpret_cast<const WAVEFORMATEX*>(&wf), nullptr);
            if (SUCCEEDED(hr))
            {
                outClient = std::move(client);
                return true;
            }

            return false;
        }
    }

    WasapiRenderer::WasapiRenderer() = default;

    WasapiRenderer::~WasapiRenderer()
    {
        Stop();
    }

    bool WasapiRenderer::ConfigureWaveFormat(const AudioFormat& format, void* waveFormatPtr) noexcept
    {
        if (waveFormatPtr == nullptr || format.sampleRate < 8000 || format.channels == 0)
        {
            return false;
        }

        auto* wf = static_cast<WAVEFORMATEXTENSIBLE*>(waveFormatPtr);
        FillExtensibleFormat(*wf, format, OutputSampleFormat::Float32);
        return true;
    }

    bool WasapiRenderer::Start(const AudioFormat& format, bool exclusiveMode, RenderCallback renderCallback, EndCallback endCallback)
    {
        Stop();

        if (!renderCallback || format.sampleRate < 8000 || format.channels == 0)
        {
            return false;
        }

        HANDLE stopEvent = CreateEventW(nullptr, TRUE, FALSE, nullptr);
        HANDLE readyEvent = CreateEventW(nullptr, TRUE, FALSE, nullptr);
        if (stopEvent == nullptr || readyEvent == nullptr)
        {
            if (stopEvent != nullptr) { CloseHandle(stopEvent); }
            if (readyEvent != nullptr) { CloseHandle(readyEvent); }
            return false;
        }

        _stopEvent = stopEvent;
        _readyEvent = readyEvent;
        _stopRequested.store(false, std::memory_order_relaxed);
        _paused.store(false, std::memory_order_relaxed);
        _startSucceeded.store(false, std::memory_order_relaxed);

        _thread = std::thread(&WasapiRenderer::ThreadMain, this, format, exclusiveMode, std::move(renderCallback), std::move(endCallback));
        WaitForSingleObject(readyEvent, INFINITE);

        const bool ok = _startSucceeded.load(std::memory_order_acquire);
        if (!ok)
        {
            Stop();
        }

        return ok;
    }

    void WasapiRenderer::Stop() noexcept
    {
        _stopRequested.store(true, std::memory_order_release);
        if (_stopEvent != nullptr)
        {
            SetEvent(static_cast<HANDLE>(_stopEvent));
        }

        if (_thread.joinable())
        {
            _thread.join();
        }

        if (_stopEvent != nullptr)
        {
            CloseHandle(static_cast<HANDLE>(_stopEvent));
            _stopEvent = nullptr;
        }

        if (_readyEvent != nullptr)
        {
            CloseHandle(static_cast<HANDLE>(_readyEvent));
            _readyEvent = nullptr;
        }

        _running.store(false, std::memory_order_release);
        _paused.store(false, std::memory_order_release);
    }

    void WasapiRenderer::Pause() noexcept
    {
        _paused.store(true, std::memory_order_release);
    }

    void WasapiRenderer::Resume() noexcept
    {
        _paused.store(false, std::memory_order_release);
    }

    bool WasapiRenderer::IsRunning() const noexcept
    {
        return _running.load(std::memory_order_acquire);
    }

    bool WasapiRenderer::IsPaused() const noexcept
    {
        return _paused.load(std::memory_order_acquire);
    }

    void WasapiRenderer::ThreadMain(AudioFormat format, bool exclusiveMode, RenderCallback renderCallback, EndCallback endCallback) noexcept
    {
        const HRESULT comHr = CoInitializeEx(nullptr, COINIT_MULTITHREADED);
        const bool shouldUninitCom = SUCCEEDED(comHr);

        DWORD mmcssTaskIndex = 0;
        HANDLE mmcssHandle = AvSetMmThreadCharacteristicsW(L"Pro Audio", &mmcssTaskIndex);
        HANDLE bufferEvent = CreateEventW(nullptr, FALSE, FALSE, nullptr);

        Microsoft::WRL::ComPtr<IMMDeviceEnumerator> enumerator;
        Microsoft::WRL::ComPtr<IMMDevice> device;
        Microsoft::WRL::ComPtr<IAudioClient> audioClient;
        Microsoft::WRL::ComPtr<IAudioRenderClient> renderClient;

        OutputSampleFormat sampleFormat = OutputSampleFormat::Float32;
        bool usingExclusive = false;
        bool initialized = false;
        UINT32 bufferFrameCount = 0;

        if (bufferEvent != nullptr &&
            SUCCEEDED(CoCreateInstance(__uuidof(MMDeviceEnumerator), nullptr, CLSCTX_ALL, IID_PPV_ARGS(&enumerator))) &&
            SUCCEEDED(enumerator->GetDefaultAudioEndpoint(eRender, eConsole, &device)) && device)
        {
            if (exclusiveMode && TryInitializeExclusive(device.Get(), format, audioClient, sampleFormat))
            {
                usingExclusive = true;
            }
            else if (TryInitializeShared(device.Get(), format, audioClient))
            {
                usingExclusive = false;
                sampleFormat = OutputSampleFormat::Float32;
            }

            if (audioClient &&
                SUCCEEDED(audioClient->SetEventHandle(bufferEvent)) &&
                SUCCEEDED(audioClient->GetBufferSize(&bufferFrameCount)) &&
                bufferFrameCount > 0 &&
                SUCCEEDED(audioClient->GetService(IID_PPV_ARGS(&renderClient))) && renderClient)
            {
                initialized = true;
            }
        }

        if (!initialized)
        {
            _startSucceeded.store(false, std::memory_order_release);
            if (_readyEvent != nullptr) { SetEvent(static_cast<HANDLE>(_readyEvent)); }
            if (bufferEvent != nullptr) { CloseHandle(bufferEvent); }
            if (mmcssHandle != nullptr) { AvRevertMmThreadCharacteristics(mmcssHandle); }
            if (shouldUninitCom) { CoUninitialize(); }
            return;
        }

        std::vector<float> scratchBuffer(static_cast<size_t>(bufferFrameCount) * format.channels, 0.0f);
        uint32_t rngState = 0x6A09E667u;
        bool naturalEnd = false;

        // Prime the initial hardware buffer with silence for a pop-free start.
        BYTE* initialData = nullptr;
        if (SUCCEEDED(renderClient->GetBuffer(bufferFrameCount, &initialData)))
        {
            renderClient->ReleaseBuffer(bufferFrameCount, AUDCLNT_BUFFERFLAGS_SILENT);
        }

        if (FAILED(audioClient->Start()))
        {
            _startSucceeded.store(false, std::memory_order_release);
            if (_readyEvent != nullptr) { SetEvent(static_cast<HANDLE>(_readyEvent)); }
            if (bufferEvent != nullptr) { CloseHandle(bufferEvent); }
            if (mmcssHandle != nullptr) { AvRevertMmThreadCharacteristics(mmcssHandle); }
            if (shouldUninitCom) { CoUninitialize(); }
            return;
        }

        _running.store(true, std::memory_order_release);
        _startSucceeded.store(true, std::memory_order_release);
        if (_readyEvent != nullptr) { SetEvent(static_cast<HANDLE>(_readyEvent)); }

        HANDLE waitHandles[2] = { static_cast<HANDLE>(_stopEvent), bufferEvent };

        while (!_stopRequested.load(std::memory_order_acquire))
        {
            const DWORD waitResult = WaitForMultipleObjects(2, waitHandles, FALSE, 250);
            if (waitResult == WAIT_OBJECT_0 || _stopRequested.load(std::memory_order_acquire))
            {
                break;
            }

            UINT32 framesToWrite = bufferFrameCount;
            if (!usingExclusive)
            {
                UINT32 padding = 0;
                if (FAILED(audioClient->GetCurrentPadding(&padding)))
                {
                    break;
                }

                if (padding >= bufferFrameCount)
                {
                    continue;
                }

                framesToWrite = bufferFrameCount - padding;
            }

            BYTE* outputData = nullptr;
            if (FAILED(renderClient->GetBuffer(framesToWrite, &outputData)) || outputData == nullptr)
            {
                break;
            }

            if (_paused.load(std::memory_order_acquire))
            {
                renderClient->ReleaseBuffer(framesToWrite, AUDCLNT_BUFFERFLAGS_SILENT);
                continue;
            }

            bool reachedEnd = false;
            const size_t framesRendered = renderCallback(scratchBuffer.data(), static_cast<size_t>(framesToWrite), reachedEnd);
            if (framesRendered < framesToWrite)
            {
                const size_t offset = framesRendered * format.channels;
                const size_t tailSamples = (static_cast<size_t>(framesToWrite) - framesRendered) * format.channels;
                std::fill_n(scratchBuffer.data() + offset, tailSamples, 0.0f);
            }

            WriteConvertedSamples(outputData, scratchBuffer.data(), static_cast<size_t>(framesToWrite) * format.channels, sampleFormat, rngState);
            renderClient->ReleaseBuffer(framesToWrite, 0);

            if (reachedEnd && framesRendered == 0)
            {
                naturalEnd = true;
                break;
            }
        }

        if (naturalEnd && !_stopRequested.load(std::memory_order_acquire))
        {
            const DWORD drainMs = std::min<DWORD>(200, static_cast<DWORD>((static_cast<uint64_t>(bufferFrameCount) * 1000u) / format.sampleRate) + 10u);
            WaitForSingleObject(static_cast<HANDLE>(_stopEvent), drainMs);
        }

        audioClient->Stop();
        _running.store(false, std::memory_order_release);

        renderClient.Reset();
        audioClient.Reset();
        device.Reset();
        enumerator.Reset();

        if (bufferEvent != nullptr) { CloseHandle(bufferEvent); }
        if (mmcssHandle != nullptr) { AvRevertMmThreadCharacteristics(mmcssHandle); }
        if (shouldUninitCom) { CoUninitialize(); }

        if (naturalEnd && !_stopRequested.load(std::memory_order_acquire) && endCallback)
        {
            endCallback();
        }
    }
}