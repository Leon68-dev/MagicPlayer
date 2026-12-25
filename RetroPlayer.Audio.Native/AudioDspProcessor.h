#pragma once

#include "BiquadFilter.h"
#include "DspTypes.h"

#include <array>
#include <atomic>
#include <cstddef>
#include <cstdint>
#include <vector>

namespace rp_audio
{
    // Lock-free, double-precision real-time DSP processor for interleaved float32 PCM audio.
    class AudioDspProcessor final
    {
    public:
        static constexpr size_t kMaxChannels = 8;
        AudioDspProcessor();
        void Configure(uint32_t sampleRate, uint32_t channels) noexcept;
        void ResetState() noexcept;
        void ResetMeters() noexcept;
        void TriggerFadeIn() noexcept;
        void SetParam(ParamId id, float value) noexcept;
        float GetTelemetry(TelemetryId id) const noexcept;
        void Process(float* buffer, size_t frameCount) noexcept;

    private:
        void UpdateFiltersIfNeeded(bool force) noexcept;
        void ComputeTargetGains(double& targetL, double& targetR) const noexcept;
        static double VolumeToLinear(double normalized) noexcept;
        static double SoftLimit(double sample) noexcept;
        void UpdateMeters(double peakL, double peakR, size_t frameCount) noexcept;
        void ResetLimiter() noexcept;

        uint32_t _sampleRate = 44100;
        uint32_t _channels = 2;

        std::atomic<int32_t> _volumeMode{ static_cast<int32_t>(VolumeMode::MasterAndBalance) };
        std::atomic<float> _masterVolume{ 0.75f };
        std::atomic<float> _volumeLeft{ 0.75f };
        std::atomic<float> _volumeRight{ 0.75f };
        std::atomic<float> _balance{ 0.5f };
        std::atomic<float> _bass{ 0.5f };
        std::atomic<float> _treble{ 0.5f };
        std::atomic<bool> _noiseReductionEnabled{ false };
        std::atomic<float> _noiseReductionAmount{ 0.6f };
        std::atomic<bool> _isMono{ false };
        std::atomic<bool> _isMuted{ false };
        std::atomic<float> _eq40Hz{ 0.5f };
        std::atomic<float> _eq125Hz{ 0.5f };
        std::atomic<float> _eq630Hz{ 0.5f };
        std::atomic<float> _eq4kHz{ 0.5f };
        std::atomic<float> _eq14kHz{ 0.5f };
        std::atomic<bool> _filtersDirty{ true };

        std::atomic<float> _vuLeft{ 0.0f };
        std::atomic<float> _vuRight{ 0.0f };
        std::atomic<float> _peakHoldLeft{ 0.0f };
        std::atomic<float> _peakHoldRight{ 0.0f };

        std::array<BiquadFilter, kMaxChannels> _eq40Filters{};
        std::array<BiquadFilter, kMaxChannels> _eq125Filters{};
        std::array<BiquadFilter, kMaxChannels> _eq630Filters{};
        std::array<BiquadFilter, kMaxChannels> _eq4kFilters{};
        std::array<BiquadFilter, kMaxChannels> _eq14kFilters{};
        std::array<BiquadFilter, kMaxChannels> _bassFilters{};
        std::array<BiquadFilter, kMaxChannels> _trebleFilters{};
        std::array<BiquadFilter, kMaxChannels> _noiseFilters{};

        bool _eq40Active = false;
        bool _eq125Active = false;
        bool _eq630Active = false;
        bool _eq4kActive = false;
        bool _eq14kActive = false;
        bool _bassActive = false;
        bool _trebleActive = false;
        bool _noiseActive = false;

        double _currentGainL = 0.0;
        double _currentGainR = 0.0;
        double _fadeGain = 1.0;
        double _fadeStep = 0.004;
        double _limiterGain = 1.0;
        size_t _lookaheadFrames = 220;
        size_t _delayPos = 0;
        size_t _dequeHead = 0;
        size_t _dequeTail = 0;
        uint64_t _sampleIndex = 0;
        bool _limiterWasActive = false;
        std::vector<float> _delayBuffer;
        std::vector<double> _dequePeaks;
        std::vector<uint64_t> _dequeIndices;
        bool _fadeActive = false;

    };
}