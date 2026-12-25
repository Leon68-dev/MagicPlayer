#include "AudioEngine.h"

#include "MediaFoundationDecoder.h"

#include <utility>

namespace rp_audio
{
    AudioEngine::AudioEngine() : _decoder(std::make_unique<MediaFoundationDecoder>())
    {
    }

    AudioEngine::~AudioEngine()
    {
        Stop();
        if (_decoder)
        {
            _decoder->Close();
        }
    }

    void AudioEngine::SetCallbacks(PlaybackEndedCallback endedCallback, void* endedUserData, StatusChangedCallback statusCallback, void* statusUserData) noexcept
    {
        std::lock_guard<std::mutex> lock(_callbackMutex);
        _onPlaybackEnded = endedCallback;
        _onPlaybackEndedUserData = endedUserData;
        _onStatusChanged = statusCallback;
        _onStatusChangedUserData = statusUserData;
    }

    bool AudioEngine::Load(const wchar_t* filePath)
    {
        std::lock_guard<std::mutex> lock(_controlMutex);
        _renderer.Stop();
        _pendingNaturalEnd.store(false, std::memory_order_release);

        if (!_decoder || !_decoder->Open(filePath))
        {
            _dsp.ResetMeters();
            SetStatus(PlaybackStatus::Stopped);
            return false;
        }

        const AudioFormat format = _decoder->GetFormat();
        _dsp.Configure(format.sampleRate, format.channels);
        _dsp.ResetMeters();

        SetStatus(PlaybackStatus::Stopped);
        return true;
    }

    bool AudioEngine::Play()
    {
        std::lock_guard<std::mutex> lock(_controlMutex);
        if (!_decoder || !_decoder->IsOpen())
        {
            return false;
        }

        if (_renderer.IsRunning())
        {
            _dsp.TriggerFadeIn();
            _renderer.Resume();
            SetStatus(PlaybackStatus::Playing);
            return true;
        }

        if (_pendingNaturalEnd.exchange(false, std::memory_order_acq_rel))
        {
            _decoder->SeekSeconds(0.0);
            _dsp.ResetState();
        }

        const AudioFormat format = _decoder->GetFormat();
        const bool exclusive = _exclusiveMode.load(std::memory_order_acquire);
        _dsp.TriggerFadeIn();

        const bool started = _renderer.Start(
            format,
            exclusive,
            [this](float* buffer, size_t maxFrames, bool& reachedEnd) noexcept -> size_t
            {
                return RenderFrames(buffer, maxFrames, reachedEnd);
            },
            [this]() noexcept
            {
                _dsp.ResetMeters();
                _pendingNaturalEnd.store(true, std::memory_order_release);
                SetStatus(PlaybackStatus::Stopped);
                NotifyPlaybackEnded();
            });

        if (!started)
        {
            SetStatus(PlaybackStatus::Stopped);
            return false;
        }

        SetStatus(PlaybackStatus::Playing);
        return true;
    }

    void AudioEngine::Pause()
    {
        std::lock_guard<std::mutex> lock(_controlMutex);
        if (GetStatus() != PlaybackStatus::Playing)
        {
            return;
        }

        _renderer.Pause();
        _dsp.ResetMeters();
        SetStatus(PlaybackStatus::Paused);
    }

    void AudioEngine::Stop()
    {
        std::lock_guard<std::mutex> lock(_controlMutex);
        _renderer.Stop();
        _pendingNaturalEnd.store(false, std::memory_order_release);

        if (_decoder && _decoder->IsOpen())
        {
            _decoder->SeekSeconds(0.0);
        }

        _dsp.ResetState();
        _dsp.ResetMeters();
        SetStatus(PlaybackStatus::Stopped);
    }

    void AudioEngine::SeekSeconds(double positionSeconds)
    {
        std::lock_guard<std::mutex> lock(_controlMutex);
        if (!_decoder || !_decoder->IsOpen())
        {
            return;
        }

        _pendingNaturalEnd.store(false, std::memory_order_release);
        _decoder->SeekSeconds(positionSeconds);
        _dsp.ResetState();

        if (_renderer.IsRunning() && !_renderer.IsPaused())
        {
            _dsp.TriggerFadeIn();
        }
    }

    double AudioEngine::GetPositionSeconds() const noexcept
    {
        return _decoder ? _decoder->GetPositionSeconds() : 0.0;
    }

    double AudioEngine::GetDurationSeconds() const noexcept
    {
        return _decoder ? _decoder->GetDurationSeconds() : 0.0;
    }

    PlaybackStatus AudioEngine::GetStatus() const noexcept
    {
        return static_cast<PlaybackStatus>(_status.load(std::memory_order_acquire));
    }

    void AudioEngine::SetParam(ParamId id, float value) noexcept
    {
        if (id == ParamId::ExclusiveMode)
        {
            _exclusiveMode.store(value >= 0.5f, std::memory_order_release);
            return;
        }

        _dsp.SetParam(id, value);
    }

    float AudioEngine::GetTelemetry(TelemetryId id) const noexcept
    {
        if (GetStatus() != PlaybackStatus::Playing)
        {
            return 0.0f;
        }

        return _dsp.GetTelemetry(id);
    }

    double AudioEngine::ProbeDurationSeconds(const wchar_t* filePath) noexcept
    {
        return _decoder ? _decoder->ProbeDurationSeconds(filePath) : 0.0;
    }

    void AudioEngine::SetStatus(PlaybackStatus status) noexcept
    {
        const auto next = static_cast<int32_t>(status);
        const int32_t previous = _status.exchange(next, std::memory_order_acq_rel);
        if (previous == next)
        {
            return;
        }

        StatusChangedCallback callback = nullptr;
        void* userData = nullptr;
        {
            std::lock_guard<std::mutex> lock(_callbackMutex);
            callback = _onStatusChanged;
            userData = _onStatusChangedUserData;
        }

        if (callback != nullptr)
        {
            callback(userData, next);
        }
    }

    void AudioEngine::NotifyPlaybackEnded() noexcept
    {
        PlaybackEndedCallback callback = nullptr;
        void* userData = nullptr;
        {
            std::lock_guard<std::mutex> lock(_callbackMutex);
            callback = _onPlaybackEnded;
            userData = _onPlaybackEndedUserData;
        }

        if (callback != nullptr)
        {
            callback(userData);
        }
    }

    size_t AudioEngine::RenderFrames(float* buffer, size_t maxFrames, bool& reachedEnd) noexcept
    {
        if (!_decoder)
        {
            reachedEnd = true;
            return 0;
        }

        const size_t framesRead = _decoder->ReadFrames(buffer, maxFrames, reachedEnd);
        if (framesRead > 0)
        {
            _dsp.Process(buffer, framesRead);
        }

        return framesRead;
    }
}