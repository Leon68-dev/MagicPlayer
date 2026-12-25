#include "MediaFoundationDecoder.h"

#include <mfapi.h>
#include <mferror.h>
#include <mfobjects.h>
#include <objbase.h>
#include <propvarutil.h>

#include <algorithm>
#include <cstring>

namespace rp_audio
{
    namespace
    {
        constexpr double kTicksPerSecond = 10000000.0;
        constexpr uint32_t kMaxSupportedChannels = 8;
    }

    MediaFoundationDecoder::MediaFoundationDecoder()
    {
        EnsureMfInitialized();
    }

    MediaFoundationDecoder::~MediaFoundationDecoder()
    {
        Close();

        if (_mfInitialized)
        {
            MFShutdown();
            _mfInitialized = false;
        }

        if (_comInitialized)
        {
            CoUninitialize();
            _comInitialized = false;
        }
    }

    bool MediaFoundationDecoder::EnsureMfInitialized() noexcept
    {
        if (!_comInitialized)
        {
            const HRESULT comHr = CoInitializeEx(nullptr, COINIT_MULTITHREADED);
            if (SUCCEEDED(comHr))
            {
                _comInitialized = true;
            }
            else if (comHr != RPC_E_CHANGED_MODE)
            {
                return false;
            }
        }

        if (!_mfInitialized)
        {
            const HRESULT mfHr = MFStartup(MF_VERSION, MFSTARTUP_NOSOCKET);
            if (FAILED(mfHr))
            {
                return false;
            }

            _mfInitialized = true;
        }

        return true;
    }

    double MediaFoundationDecoder::QueryDurationSeconds(IMFSourceReader* reader) noexcept
    {
        if (reader == nullptr)
        {
            return 0.0;
        }

        PROPVARIANT var;
        PropVariantInit(&var);
        double duration = 0.0;

        const HRESULT hr = reader->GetPresentationAttribute(static_cast<DWORD>(MF_SOURCE_READER_MEDIASOURCE), MF_PD_DURATION, &var);
        if (SUCCEEDED(hr) && var.vt == VT_UI8)
        {
            duration = static_cast<double>(var.uhVal.QuadPart) / kTicksPerSecond;
        }
        else if (SUCCEEDED(hr) && var.vt == VT_I8 && var.hVal.QuadPart > 0)
        {
            duration = static_cast<double>(var.hVal.QuadPart) / kTicksPerSecond;
        }

        PropVariantClear(&var);
        return duration;
    }

    bool MediaFoundationDecoder::Open(const wchar_t* filePath)
    {
        Close();

        if (filePath == nullptr || filePath[0] == L'\0')
        {
            return false;
        }

        std::lock_guard<std::mutex> lock(_mutex);

        if (!EnsureMfInitialized())
        {
            return false;
        }

        Microsoft::WRL::ComPtr<IMFSourceReader> reader;
        HRESULT hr = MFCreateSourceReaderFromURL(filePath, nullptr, &reader);
        if (FAILED(hr) || !reader)
        {
            return false;
        }

        reader->SetStreamSelection(static_cast<DWORD>(MF_SOURCE_READER_ALL_STREAMS), FALSE);
        hr = reader->SetStreamSelection(static_cast<DWORD>(MF_SOURCE_READER_FIRST_AUDIO_STREAM), TRUE);
        if (FAILED(hr))
        {
            return false;
        }

        Microsoft::WRL::ComPtr<IMFMediaType> requestedType;
        hr = MFCreateMediaType(&requestedType);
        if (FAILED(hr) || !requestedType)
        {
            return false;
        }

        requestedType->SetGUID(MF_MT_MAJOR_TYPE, MFMediaType_Audio);
        requestedType->SetGUID(MF_MT_SUBTYPE, MFAudioFormat_Float);

        hr = reader->SetCurrentMediaType(static_cast<DWORD>(MF_SOURCE_READER_FIRST_AUDIO_STREAM), nullptr, requestedType.Get());
        if (FAILED(hr))
        {
            return false;
        }

        Microsoft::WRL::ComPtr<IMFMediaType> actualType;
        hr = reader->GetCurrentMediaType(static_cast<DWORD>(MF_SOURCE_READER_FIRST_AUDIO_STREAM), &actualType);
        if (FAILED(hr) || !actualType)
        {
            return false;
        }

        UINT32 sampleRate = 0;
        UINT32 channels = 0;
        if (FAILED(actualType->GetUINT32(MF_MT_AUDIO_SAMPLES_PER_SECOND, &sampleRate)) ||
            FAILED(actualType->GetUINT32(MF_MT_AUDIO_NUM_CHANNELS, &channels)))
        {
            return false;
        }

        if (sampleRate < 8000 || channels == 0 || channels > kMaxSupportedChannels)
        {
            return false;
        }

        _reader = std::move(reader);
        _format.sampleRate = sampleRate;
        _format.channels = channels;
        _pendingSamples.clear();
        _pendingOffset = 0;
        _eof = false;

        _durationSeconds.store(QueryDurationSeconds(_reader.Get()), std::memory_order_relaxed);
        _positionSeconds.store(0.0, std::memory_order_relaxed);
        _isOpen.store(true, std::memory_order_release);
        return true;
    }

    void MediaFoundationDecoder::Close() noexcept
    {
        std::lock_guard<std::mutex> lock(_mutex);
        _reader.Reset();
        _pendingSamples.clear();
        _pendingOffset = 0;
        _eof = false;
        _isOpen.store(false, std::memory_order_release);
        _durationSeconds.store(0.0, std::memory_order_relaxed);
        _positionSeconds.store(0.0, std::memory_order_relaxed);
    }

    bool MediaFoundationDecoder::IsOpen() const noexcept
    {
        return _isOpen.load(std::memory_order_acquire);
    }

    AudioFormat MediaFoundationDecoder::GetFormat() const noexcept
    {
        std::lock_guard<std::mutex> lock(_mutex);
        return _format;
    }

    double MediaFoundationDecoder::GetDurationSeconds() const noexcept
    {
        return _durationSeconds.load(std::memory_order_relaxed);
    }

    double MediaFoundationDecoder::GetPositionSeconds() const noexcept
    {
        return _positionSeconds.load(std::memory_order_relaxed);
    }

    bool MediaFoundationDecoder::SeekSeconds(double positionSeconds) noexcept
    {
        std::lock_guard<std::mutex> lock(_mutex);
        if (!_reader)
        {
            return false;
        }

        const double duration = _durationSeconds.load(std::memory_order_relaxed);
        const double clamped = duration > 0.0 ? std::clamp(positionSeconds, 0.0, duration) : std::max(0.0, positionSeconds);

        PROPVARIANT target;
        PropVariantInit(&target);
        target.vt = VT_I8;
        target.hVal.QuadPart = static_cast<LONGLONG>(clamped * kTicksPerSecond);

        const HRESULT hr = _reader->SetCurrentPosition(GUID_NULL, target);
        PropVariantClear(&target);

        if (FAILED(hr))
        {
            return false;
        }

        _pendingSamples.clear();
        _pendingOffset = 0;
        _eof = false;
        _positionSeconds.store(clamped, std::memory_order_relaxed);
        return true;
    }

    size_t MediaFoundationDecoder::ReadFrames(float* outputBuffer, size_t maxFrames, bool& reachedEnd) noexcept
    {
        reachedEnd = false;
        if (outputBuffer == nullptr || maxFrames == 0)
        {
            return 0;
        }

        std::lock_guard<std::mutex> lock(_mutex);
        if (!_reader)
        {
            reachedEnd = true;
            return 0;
        }

        const size_t channels = _format.channels;
        size_t framesWritten = 0;

        while (framesWritten < maxFrames)
        {
            const size_t pendingSamplesCount = _pendingSamples.size() - _pendingOffset;
            if (pendingSamplesCount >= channels)
            {
                const size_t pendingFrames = pendingSamplesCount / channels;
                const size_t framesToCopy = std::min(pendingFrames, maxFrames - framesWritten);
                const size_t samplesToCopy = framesToCopy * channels;

                std::memcpy(outputBuffer + framesWritten * channels, _pendingSamples.data() + _pendingOffset, samplesToCopy * sizeof(float));
                _pendingOffset += samplesToCopy;
                framesWritten += framesToCopy;

                if (_pendingOffset >= _pendingSamples.size())
                {
                    _pendingSamples.clear();
                    _pendingOffset = 0;
                }

                continue;
            }

            if (_eof)
            {
                reachedEnd = true;
                break;
            }

            DWORD flags = 0;
            LONGLONG timestamp = 0;
            Microsoft::WRL::ComPtr<IMFSample> sample;

            const HRESULT readHr = _reader->ReadSample(static_cast<DWORD>(MF_SOURCE_READER_FIRST_AUDIO_STREAM), 0, nullptr, &flags, &timestamp, &sample);
            if (FAILED(readHr))
            {
                _eof = true;
                reachedEnd = true;
                break;
            }

            if (sample)
            {
                Microsoft::WRL::ComPtr<IMFMediaBuffer> mediaBuffer;
                if (SUCCEEDED(sample->ConvertToContiguousBuffer(&mediaBuffer)) && mediaBuffer)
                {
                    BYTE* rawData = nullptr;
                    DWORD currentLength = 0;
                    if (SUCCEEDED(mediaBuffer->Lock(&rawData, nullptr, &currentLength)) && rawData != nullptr)
                    {
                        const size_t sampleCount = static_cast<size_t>(currentLength) / sizeof(float);
                        const size_t sampleFrames = sampleCount / channels;
                        const auto* floatData = reinterpret_cast<const float*>(rawData);

                        const size_t framesNeeded = maxFrames - framesWritten;
                        const size_t directFrames = std::min(sampleFrames, framesNeeded);
                        if (directFrames > 0)
                        {
                            const size_t directSamples = directFrames * channels;
                            std::memcpy(outputBuffer + framesWritten * channels, floatData, directSamples * sizeof(float));
                            framesWritten += directFrames;

                            const size_t leftoverSamples = sampleCount - directSamples;
                            if (leftoverSamples > 0)
                            {
                                _pendingSamples.assign(floatData + directSamples, floatData + directSamples + leftoverSamples);
                                _pendingOffset = 0;
                            }
                        }

                        mediaBuffer->Unlock();
                    }
                }
            }

            if ((flags & MF_SOURCE_READERF_ENDOFSTREAM) != 0)
            {
                _eof = true;
                if (_pendingOffset >= _pendingSamples.size())
                {
                    reachedEnd = true;
                    break;
                }
            }
        }

        if (framesWritten > 0 && _format.sampleRate > 0)
        {
            const double advanced = static_cast<double>(framesWritten) / static_cast<double>(_format.sampleRate);
            const double duration = _durationSeconds.load(std::memory_order_relaxed);
            double nextPos = _positionSeconds.load(std::memory_order_relaxed) + advanced;
            if (duration > 0.0 && nextPos > duration)
            {
                nextPos = duration;
            }

            _positionSeconds.store(nextPos, std::memory_order_relaxed);
        }

        return framesWritten;
    }

    double MediaFoundationDecoder::ProbeDurationSeconds(const wchar_t* filePath) noexcept
    {
        if (filePath == nullptr || filePath[0] == L'\0')
        {
            return 0.0;
        }

        const HRESULT comHr = CoInitializeEx(nullptr, COINIT_MULTITHREADED);
        const bool shouldUninitCom = SUCCEEDED(comHr);
        if (FAILED(comHr) && comHr != RPC_E_CHANGED_MODE)
        {
            return 0.0;
        }

        const HRESULT mfHr = MFStartup(MF_VERSION, MFSTARTUP_NOSOCKET);
        double duration = 0.0;

        if (SUCCEEDED(mfHr))
        {
            Microsoft::WRL::ComPtr<IMFSourceReader> probeReader;
            if (SUCCEEDED(MFCreateSourceReaderFromURL(filePath, nullptr, &probeReader)) && probeReader)
            {
                duration = QueryDurationSeconds(probeReader.Get());
            }

            MFShutdown();
        }

        if (shouldUninitCom)
        {
            CoUninitialize();
        }

        return duration;
    }
}