#pragma once

#include "IAudioDecoder.h"

#include <mfidl.h>
#include <mfreadwrite.h>
#include <wrl/client.h>

#include <atomic>
#include <cstddef>
#include <cstdint>
#include <mutex>
#include <vector>

namespace rp_audio
{
    // Windows Media Foundation decoder outputting interleaved float32 PCM frames.
    class MediaFoundationDecoder final : public IAudioDecoder
    {
    public:
        MediaFoundationDecoder();
        ~MediaFoundationDecoder() override;
        MediaFoundationDecoder(const MediaFoundationDecoder&) = delete;
        MediaFoundationDecoder& operator=(const MediaFoundationDecoder&) = delete;
        bool Open(const wchar_t* filePath) override;
        void Close() noexcept override;
        bool IsOpen() const noexcept override;
        AudioFormat GetFormat() const noexcept override;
        double GetDurationSeconds() const noexcept override;
        double GetPositionSeconds() const noexcept override;
        bool SeekSeconds(double positionSeconds) noexcept override;
        size_t ReadFrames(float* outputBuffer, size_t maxFrames, bool& reachedEnd) noexcept override;
        double ProbeDurationSeconds(const wchar_t* filePath) noexcept override;

    private:
        bool EnsureMfInitialized() noexcept;
        static double QueryDurationSeconds(IMFSourceReader* reader) noexcept;
        mutable std::mutex _mutex;
        Microsoft::WRL::ComPtr<IMFSourceReader> _reader;
        AudioFormat _format{};
        std::vector<float> _pendingSamples;
        size_t _pendingOffset = 0;
        bool _eof = false;
        bool _mfInitialized = false;
        bool _comInitialized = false;
        std::atomic<bool> _isOpen{ false };
        std::atomic<double> _durationSeconds{ 0.0 };
        std::atomic<double> _positionSeconds{ 0.0 };
    };
}