#pragma once

#include "DspTypes.h"

#include <atomic>
#include <cstddef>
#include <functional>
#include <thread>

namespace rp_audio
{
    // Event-driven WASAPI audio renderer running on a dedicated MMCSS Pro Audio thread.
    class WasapiRenderer final
    {
    public:
        using RenderCallback = std::function<size_t(float* buffer, size_t maxFrames, bool& reachedEnd)>;
        using EndCallback = std::function<void()>;

        WasapiRenderer();
        ~WasapiRenderer();
        WasapiRenderer(const WasapiRenderer&) = delete;
        WasapiRenderer& operator=(const WasapiRenderer&) = delete;
        bool Start(const AudioFormat& format, bool exclusiveMode, RenderCallback renderCallback, EndCallback endCallback);
        void Stop() noexcept;
        void Pause() noexcept;
        void Resume() noexcept;
        bool IsRunning() const noexcept;
        bool IsPaused() const noexcept;

    private:
        void ThreadMain(AudioFormat format, bool exclusiveMode, RenderCallback renderCallback, EndCallback endCallback) noexcept;

        static bool ConfigureWaveFormat(const AudioFormat& format, void* waveFormatPtr) noexcept;

        std::thread _thread;
        std::atomic<bool> _stopRequested{ false };
        std::atomic<bool> _paused{ false };
        std::atomic<bool> _running{ false };
        void* _stopEvent = nullptr;
        void* _readyEvent = nullptr;
        std::atomic<bool> _startSucceeded{ false };
    };
}