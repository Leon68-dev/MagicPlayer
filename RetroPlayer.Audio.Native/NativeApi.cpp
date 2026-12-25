#include "NativeApi.h"

#include "AudioEngine.h"

#include <new>

namespace
{
    rp_audio::AudioEngine* AsEngine(void* handle) noexcept
    {
        return static_cast<rp_audio::AudioEngine*>(handle);
    }
}

extern "C"
{
    RP_API void* __cdecl rp_a_new()
    {
        try
        {
            return new (std::nothrow) rp_audio::AudioEngine();
        }
        catch (...)
        {
            return nullptr;
        }
    }

    RP_API void __cdecl rp_a_del(void* handle)
    {
        try
        {
            delete AsEngine(handle);
        }
        catch (...)
        {
        }
    }

    RP_API void __cdecl rp_a_cb(void* handle, rp_ended_cb endedCb, void* endedUser, rp_status_cb statusCb, void* statusUser)
    {
        if (auto* engine = AsEngine(handle))
        {
            engine->SetCallbacks(endedCb, endedUser, statusCb, statusUser);
        }
    }

    RP_API int32_t __cdecl rp_a_open(void* handle, const wchar_t* path)
    {
        if (auto* engine = AsEngine(handle); engine != nullptr && path != nullptr)
        {
            try
            {
                return engine->Load(path) ? 1 : 0;
            }
            catch (...)
            {
                return 0;
            }
        }

        return 0;
    }

    RP_API int32_t __cdecl rp_a_play(void* handle)
    {
        if (auto* engine = AsEngine(handle))
        {
            try
            {
                return engine->Play() ? 1 : 0;
            }
            catch (...)
            {
                return 0;
            }
        }

        return 0;
    }

    RP_API void __cdecl rp_a_pause(void* handle)
    {
        if (auto* engine = AsEngine(handle))
        {
            try
            {
                engine->Pause();
            }
            catch (...)
            {
            }
        }
    }

    RP_API void __cdecl rp_a_stop(void* handle)
    {
        if (auto* engine = AsEngine(handle))
        {
            try
            {
                engine->Stop();
            }
            catch (...)
            {
            }
        }
    }

    RP_API void __cdecl rp_a_seek(void* handle, double seconds)
    {
        if (auto* engine = AsEngine(handle))
        {
            try
            {
                engine->SeekSeconds(seconds);
            }
            catch (...)
            {
            }
        }
    }

    RP_API double __cdecl rp_a_pos(void* handle)
    {
        if (auto* engine = AsEngine(handle))
        {
            return engine->GetPositionSeconds();
        }

        return 0.0;
    }

    RP_API double __cdecl rp_a_dur(void* handle)
    {
        if (auto* engine = AsEngine(handle))
        {
            return engine->GetDurationSeconds();
        }

        return 0.0;
    }

    RP_API int32_t __cdecl rp_a_stat(void* handle)
    {
        if (auto* engine = AsEngine(handle))
        {
            return static_cast<int32_t>(engine->GetStatus());
        }

        return static_cast<int32_t>(rp_audio::PlaybackStatus::Stopped);
    }

    RP_API void __cdecl rp_a_set(void* handle, int32_t paramId, float value)
    {
        if (auto* engine = AsEngine(handle))
        {
            engine->SetParam(static_cast<rp_audio::ParamId>(paramId), value);
        }
    }

    RP_API float __cdecl rp_a_get(void* handle, int32_t telemetryId)
    {
        if (auto* engine = AsEngine(handle))
        {
            return engine->GetTelemetry(static_cast<rp_audio::TelemetryId>(telemetryId));
        }

        return 0.0f;
    }

    RP_API double __cdecl rp_a_probe(void* handle, const wchar_t* path)
    {
        if (auto* engine = AsEngine(handle); engine != nullptr && path != nullptr)
        {
            try
            {
                return engine->ProbeDurationSeconds(path);
            }
            catch (...)
            {
                return 0.0;
            }
        }

        return 0.0;
    }
}