#pragma once

#include "DspTypes.h"

#include <cstddef>
#include <cstdint>

namespace rp_audio
{
    // Abstract audio decoder contract producing interleaved float32 PCM frames.
    class IAudioDecoder
    {
    public:
        virtual ~IAudioDecoder() = default;
        virtual bool Open(const wchar_t* filePath) = 0;
        virtual void Close() noexcept = 0;
        virtual bool IsOpen() const noexcept = 0;
        virtual AudioFormat GetFormat() const noexcept = 0;
        virtual double GetDurationSeconds() const noexcept = 0;
        virtual double GetPositionSeconds() const noexcept = 0;
        virtual bool SeekSeconds(double positionSeconds) noexcept = 0;
        virtual size_t ReadFrames(float* outputBuffer, size_t maxFrames, bool& reachedEnd) noexcept = 0;
        virtual double ProbeDurationSeconds(const wchar_t* filePath) noexcept = 0;
    };
}