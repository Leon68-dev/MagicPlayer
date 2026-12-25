#pragma once

#include "AudioDspProcessor.h"
#include "DspTypes.h"
#include "IAudioDecoder.h"
#include "WasapiRenderer.h"

#include <atomic>
#include <cstddef>
#include <cstdint>
#include <memory>
#include <mutex>

namespace rp_audio
{
    // Orchestrates audio decoding, double-precision DSP processing, and WASAPI rendering.
    class AudioEngine final
    {
    public:
        AudioEngine();
        ~AudioEngine();
        AudioEngine(const AudioEngine&) = delete;
        AudioEngine& operator=(const AudioEngine&) = delete;
        void SetCallbacks(PlaybackEndedCallback endedCallback, void* endedUserData, StatusChangedCallback statusCallback, void* statusUserData) noexcept;
        bool Load(const wchar_t* filePath);
        bool Play();
        void Pause();
        void Stop();
        void SeekSeconds(double positionSeconds);
        double GetPositionSeconds() const noexcept;
        double GetDurationSeconds() const noexcept;
        PlaybackStatus GetStatus() const noexcept;
        void SetParam(ParamId id, float value) noexcept;
        float GetTelemetry(TelemetryId id) const noexcept;
        double ProbeDurationSeconds(const wchar_t* filePath) noexcept;

    private:
        void SetStatus(PlaybackStatus status) noexcept;
        void NotifyPlaybackEnded() noexcept;
        size_t RenderFrames(float* buffer, size_t maxFrames, bool& reachedEnd) noexcept;

        std::unique_ptr<IAudioDecoder> _decoder;
        AudioDspProcessor _dsp;
        WasapiRenderer _renderer;
        std::mutex _controlMutex;
        std::mutex _callbackMutex;
        PlaybackEndedCallback _onPlaybackEnded = nullptr;
        void* _onPlaybackEndedUserData = nullptr;
        StatusChangedCallback _onStatusChanged = nullptr;
        void* _onStatusChangedUserData = nullptr;
        std::atomic<int32_t> _status{ static_cast<int32_t>(PlaybackStatus::Stopped) };
        std::atomic<bool> _exclusiveMode{ false };
        std::atomic<bool> _pendingNaturalEnd{ false };
    };
}