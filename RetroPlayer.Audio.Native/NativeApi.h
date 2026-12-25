#pragma once

#include <cstdint>

#ifdef RETROPLAYER_AUDIO_NATIVE_EXPORTS
#define RP_API __declspec(dllexport)
#else
#define RP_API __declspec(dllimport)
#endif

extern "C"
{
    using rp_ended_cb = void(__cdecl*)(void* userData);
    using rp_status_cb = void(__cdecl*)(void* userData, int32_t status);

    // Opaque native audio engine C ABI exports.
    RP_API void* __cdecl rp_a_new();
    RP_API void __cdecl rp_a_del(void* handle);
    RP_API void __cdecl rp_a_cb(void* handle, rp_ended_cb endedCb, void* endedUser, rp_status_cb statusCb, void* statusUser);
    RP_API int32_t __cdecl rp_a_open(void* handle, const wchar_t* path);
    RP_API int32_t __cdecl rp_a_play(void* handle);
    RP_API void __cdecl rp_a_pause(void* handle);
    RP_API void __cdecl rp_a_stop(void* handle);
    RP_API void __cdecl rp_a_seek(void* handle, double seconds);
    RP_API double __cdecl rp_a_pos(void* handle);
    RP_API double __cdecl rp_a_dur(void* handle);
    RP_API int32_t __cdecl rp_a_stat(void* handle);
    RP_API void __cdecl rp_a_set(void* handle, int32_t paramId, float value);
    RP_API float __cdecl rp_a_get(void* handle, int32_t telemetryId);
    RP_API double __cdecl rp_a_probe(void* handle, const wchar_t* path);
}