#pragma once

#include <cstdint>

namespace rp_audio
{
    // Playback states matching managed AudioPlaybackStatus.
    enum class PlaybackStatus : int32_t
    {
        Stopped = 0,
        Playing = 1,
        Paused = 2
    };

    // Volume topology matching managed AudioVolumeMode.
    enum class VolumeMode : int32_t
    {
        MasterAndBalance = 0,
        DualChannels = 1
    };

    // Numeric parameter identifiers for the opaque C ABI boundary.
    enum class ParamId : int32_t
    {
        VolumeMode = 1,
        MasterVolume = 2,
        VolumeLeft = 3,
        VolumeRight = 4,
        Balance = 5,
        Bass = 6,
        Treble = 7,
        NoiseReductionEnabled = 8,
        NoiseReductionAmount = 9,
        Mono = 10,
        Muted = 11,
        Eq40Hz = 12,
        Eq125Hz = 13,
        Eq630Hz = 14,
        Eq4kHz = 15,
        Eq14kHz = 16,
        ExclusiveMode = 17
    };

    // Numeric telemetry identifiers for VU and peak readbacks.
    enum class TelemetryId : int32_t
    {
        VuLeft = 1,
        VuRight = 2,
        PeakLeft = 3,
        PeakRight = 4
    };

    // Interleaved float32 PCM stream format descriptor.
    struct AudioFormat
    {
        uint32_t sampleRate = 44100;
        uint32_t channels = 2;
    };

    // Snapshot of user-adjustable DSP and output parameters.
    struct AudioParams
    {
        VolumeMode volumeMode = VolumeMode::MasterAndBalance;
        float masterVolume = 0.75f;
        float volumeLeft = 0.75f;
        float volumeRight = 0.75f;
        float balance = 0.5f;
        float bass = 0.5f;
        float treble = 0.5f;
        bool noiseReductionEnabled = false;
        float noiseReductionAmount = 0.6f;
        bool isMono = false;
        bool isMuted = false;
        float eq40Hz = 0.5f;
        float eq125Hz = 0.5f;
        float eq630Hz = 0.5f;
        float eq4kHz = 0.5f;
        float eq14kHz = 0.5f;
        bool exclusiveMode = false;
    };

    using PlaybackEndedCallback = void(__cdecl*)(void* userData);
    using StatusChangedCallback = void(__cdecl*)(void* userData, int32_t status);
}