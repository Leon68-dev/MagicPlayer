#include "AudioDspProcessor.h"

#include <algorithm>
#include <cmath>

namespace rp_audio
{
    namespace
    {
        constexpr double kNeutralEpsilon = 0.001;
        constexpr double kSoftLimitThreshold = 0.96;
        constexpr double kSoftLimitHeadroom = 1.0 - kSoftLimitThreshold;
        constexpr double kLimiterCeiling = 0.97;
        constexpr double kLimiterLookaheadSeconds = 0.005;
        constexpr double kLimiterAttackSeconds = 0.0008;
        constexpr double kLimiterReleaseSeconds = 0.180;
        constexpr double kFadeInSeconds = 0.006;
        constexpr double kGainSmoothSeconds = 0.008;
        constexpr double kVuAttackSeconds = 0.032;
        constexpr double kVuReleaseSeconds = 0.160;
        constexpr double kPeakThreshold = 0.86;
        constexpr double kPeakHoldSeconds = 0.24;
    }

    AudioDspProcessor::AudioDspProcessor()
    {
        Configure(44100, 2);
    }

    void AudioDspProcessor::Configure(uint32_t sampleRate, uint32_t channels) noexcept
    {
        _sampleRate = std::max<uint32_t>(8000, sampleRate);
        _channels = std::clamp<uint32_t>(channels, 1u, static_cast<uint32_t>(kMaxChannels));
        _fadeStep = 1.0 / (static_cast<double>(_sampleRate) * kFadeInSeconds);

        _lookaheadFrames = std::max<size_t>(16, static_cast<size_t>(std::lround(static_cast<double>(_sampleRate) * kLimiterLookaheadSeconds)));
        _delayBuffer.assign(_lookaheadFrames * _channels, 0.0f);
        const size_t dequeCapacity = _lookaheadFrames + 2;
        _dequePeaks.assign(dequeCapacity, 0.0);
        _dequeIndices.assign(dequeCapacity, 0);

        ResetState();
        UpdateFiltersIfNeeded(true);
    }

    void AudioDspProcessor::ResetState() noexcept
    {
        for (size_t ch = 0; ch < kMaxChannels; ++ch)
        {
            _eq40Filters[ch].Reset();
            _eq125Filters[ch].Reset();
            _eq630Filters[ch].Reset();
            _eq4kFilters[ch].Reset();
            _eq14kFilters[ch].Reset();
            _bassFilters[ch].Reset();
            _trebleFilters[ch].Reset();
            _noiseFilters[ch].Reset();
        }

        double targetL = 0.0;
        double targetR = 0.0;
        ComputeTargetGains(targetL, targetR);
        _currentGainL = targetL;
        _currentGainR = targetR;
        _fadeGain = 1.0;
        _fadeActive = false;
        _limiterWasActive = false;
        ResetLimiter();
    }

    void AudioDspProcessor::ResetLimiter() noexcept
    {
        _limiterGain = 1.0;
        _delayPos = 0;
        _dequeHead = 0;
        _dequeTail = 0;
        _sampleIndex = 0;
        std::fill(_delayBuffer.begin(), _delayBuffer.end(), 0.0f);
    }

    void AudioDspProcessor::ResetMeters() noexcept
    {
        _vuLeft.store(0.0f, std::memory_order_relaxed);
        _vuRight.store(0.0f, std::memory_order_relaxed);
        _peakHoldLeft.store(0.0f, std::memory_order_relaxed);
        _peakHoldRight.store(0.0f, std::memory_order_relaxed);
    }

    void AudioDspProcessor::TriggerFadeIn() noexcept
    {
        _fadeGain = 0.0;
        _fadeActive = true;
    }

    void AudioDspProcessor::SetParam(ParamId id, float value) noexcept
    {
        const float clamped = std::clamp(value, 0.0f, 1.0f);

        switch (id)
        {
        case ParamId::VolumeMode:
            _volumeMode.store(static_cast<int32_t>(value >= 0.5f ? VolumeMode::DualChannels : VolumeMode::MasterAndBalance), std::memory_order_relaxed);
            break;
        case ParamId::MasterVolume:
            _masterVolume.store(clamped, std::memory_order_relaxed);
            break;
        case ParamId::VolumeLeft:
            _volumeLeft.store(clamped, std::memory_order_relaxed);
            break;
        case ParamId::VolumeRight:
            _volumeRight.store(clamped, std::memory_order_relaxed);
            break;
        case ParamId::Balance:
            _balance.store(clamped, std::memory_order_relaxed);
            break;
        case ParamId::Bass:
            _bass.store(clamped, std::memory_order_relaxed);
            _filtersDirty.store(true, std::memory_order_release);
            break;
        case ParamId::Treble:
            _treble.store(clamped, std::memory_order_relaxed);
            _filtersDirty.store(true, std::memory_order_release);
            break;
        case ParamId::NoiseReductionEnabled:
            _noiseReductionEnabled.store(value >= 0.5f, std::memory_order_relaxed);
            _filtersDirty.store(true, std::memory_order_release);
            break;
        case ParamId::NoiseReductionAmount:
            _noiseReductionAmount.store(clamped, std::memory_order_relaxed);
            _filtersDirty.store(true, std::memory_order_release);
            break;
        case ParamId::Mono:
            _isMono.store(value >= 0.5f, std::memory_order_relaxed);
            break;
        case ParamId::Muted:
            _isMuted.store(value >= 0.5f, std::memory_order_relaxed);
            break;
        case ParamId::Eq40Hz:
            _eq40Hz.store(clamped, std::memory_order_relaxed);
            _filtersDirty.store(true, std::memory_order_release);
            break;
        case ParamId::Eq125Hz:
            _eq125Hz.store(clamped, std::memory_order_relaxed);
            _filtersDirty.store(true, std::memory_order_release);
            break;
        case ParamId::Eq630Hz:
            _eq630Hz.store(clamped, std::memory_order_relaxed);
            _filtersDirty.store(true, std::memory_order_release);
            break;
        case ParamId::Eq4kHz:
            _eq4kHz.store(clamped, std::memory_order_relaxed);
            _filtersDirty.store(true, std::memory_order_release);
            break;
        case ParamId::Eq14kHz:
            _eq14kHz.store(clamped, std::memory_order_relaxed);
            _filtersDirty.store(true, std::memory_order_release);
            break;
        default:
            break;
        }
    }

    float AudioDspProcessor::GetTelemetry(TelemetryId id) const noexcept
    {
        switch (id)
        {
        case TelemetryId::VuLeft:
            return _vuLeft.load(std::memory_order_relaxed);
        case TelemetryId::VuRight:
            return _vuRight.load(std::memory_order_relaxed);
        case TelemetryId::PeakLeft:
            return _peakHoldLeft.load(std::memory_order_relaxed) > 0.0f ? 1.0f : 0.0f;
        case TelemetryId::PeakRight:
            return _peakHoldRight.load(std::memory_order_relaxed) > 0.0f ? 1.0f : 0.0f;
        default:
            return 0.0f;
        }
    }

    void AudioDspProcessor::Process(float* buffer, size_t frameCount) noexcept
    {
        if (buffer == nullptr || frameCount == 0)
        {
            return;
        }

        UpdateFiltersIfNeeded(false);

        double targetL = 0.0;
        double targetR = 0.0;
        ComputeTargetGains(targetL, targetR);

        const bool isMono = _isMono.load(std::memory_order_relaxed);
        const double sr = static_cast<double>(_sampleRate);
        const double gainSmooth = 1.0 - std::exp(-1.0 / (sr * kGainSmoothSeconds));
        const double limiterAttack = 1.0 - std::exp(-1.0 / (sr * kLimiterAttackSeconds));
        const double limiterRelease = 1.0 - std::exp(-1.0 / (sr * kLimiterReleaseSeconds));
        const uint32_t channels = _channels;
        const bool anyFilterActive = _eq40Active || _eq125Active || _eq630Active || _eq4kActive || _eq14kActive || _bassActive || _trebleActive || _noiseActive;
        const size_t dequeCapacity = _dequePeaks.size();

        if (anyFilterActive != _limiterWasActive)
        {
            ResetLimiter();
            _limiterWasActive = anyFilterActive;
        }

        double peakL = 0.0;
        double peakR = 0.0;

        for (size_t frame = 0; frame < frameCount; ++frame)
        {
            const double diffL = targetL - _currentGainL;
            const double diffR = targetR - _currentGainR;
            _currentGainL = std::abs(diffL) < 1.0e-6 ? targetL : (_currentGainL + diffL * gainSmooth);
            _currentGainR = std::abs(diffR) < 1.0e-6 ? targetR : (_currentGainR + diffR * gainSmooth);

            double env = 1.0;
            if (_fadeActive)
            {
                env = _fadeGain;
                _fadeGain += _fadeStep;
                if (_fadeGain >= 1.0)
                {
                    _fadeGain = 1.0;
                    _fadeActive = false;
                }
            }

            const double gL = _currentGainL * env;
            const double gR = _currentGainR * env;
            const double gMid = (gL + gR) * 0.5;
            float* samplePtr = buffer + frame * channels;

            if (anyFilterActive)
            {
                for (uint32_t ch = 0; ch < channels; ++ch)
                {
                    double s = static_cast<double>(samplePtr[ch]);
                    if (_eq40Active) { s = _eq40Filters[ch].Process(s); }
                    if (_eq125Active) { s = _eq125Filters[ch].Process(s); }
                    if (_eq630Active) { s = _eq630Filters[ch].Process(s); }
                    if (_eq4kActive) { s = _eq4kFilters[ch].Process(s); }
                    if (_eq14kActive) { s = _eq14kFilters[ch].Process(s); }
                    if (_bassActive) { s = _bassFilters[ch].Process(s); }
                    if (_trebleActive) { s = _trebleFilters[ch].Process(s); }
                    if (_noiseActive) { s = _noiseFilters[ch].Process(s); }
                    samplePtr[ch] = static_cast<float>(s);
                }
            }

            if (!anyFilterActive)
            {
                if (channels == 1)
                {
                    const double monoGain = isMono ? gL : gMid;
                    const double s = static_cast<double>(samplePtr[0]) * monoGain;
                    samplePtr[0] = static_cast<float>(s);
                    const double absS = std::abs(s);
                    if (absS > peakL) { peakL = absS; }
                    peakR = peakL;
                }
                else
                {
                    double l = static_cast<double>(samplePtr[0]);
                    double r = static_cast<double>(samplePtr[1]);

                    if (isMono)
                    {
                        const double mono = (l + r) * 0.5;
                        l = mono;
                        r = mono;
                    }

                    l *= gL;
                    r *= gR;
                    samplePtr[0] = static_cast<float>(l);
                    samplePtr[1] = static_cast<float>(r);

                    const double absL = std::abs(l);
                    const double absR = std::abs(r);
                    if (absL > peakL) { peakL = absL; }
                    if (absR > peakR) { peakR = absR; }

                    for (uint32_t ch = 2; ch < channels; ++ch)
                    {
                        samplePtr[ch] = static_cast<float>(static_cast<double>(samplePtr[ch]) * gMid);
                    }
                }

                continue;
            }

            float current[kMaxChannels]{};
            double framePeak = 0.0;

            if (channels == 1)
            {
                const double monoGain = isMono ? gL : gMid;
                const double s = static_cast<double>(samplePtr[0]) * monoGain;
                current[0] = static_cast<float>(s);
                framePeak = std::abs(s);
            }
            else
            {
                double l = static_cast<double>(samplePtr[0]);
                double r = static_cast<double>(samplePtr[1]);

                if (isMono)
                {
                    const double mono = (l + r) * 0.5;
                    l = mono;
                    r = mono;
                }

                l *= gL;
                r *= gR;
                current[0] = static_cast<float>(l);
                current[1] = static_cast<float>(r);
                framePeak = std::max(std::abs(l), std::abs(r));

                for (uint32_t ch = 2; ch < channels; ++ch)
                {
                    const double extra = static_cast<double>(samplePtr[ch]) * gMid;
                    current[ch] = static_cast<float>(extra);
                    const double absExtra = std::abs(extra);
                    if (absExtra > framePeak) { framePeak = absExtra; }
                }
            }

            // Lookahead delay buffer with O(1) monotonic deque for click-free peak limiting.
            float* delaySlot = _delayBuffer.data() + _delayPos * channels;
            float delayed[kMaxChannels]{};
            for (uint32_t ch = 0; ch < channels; ++ch)
            {
                delayed[ch] = delaySlot[ch];
                delaySlot[ch] = current[ch];
            }

            _delayPos = (_delayPos + 1) % _lookaheadFrames;

            if (dequeCapacity >= 2)
            {
                while (_dequeHead != _dequeTail)
                {
                    const size_t backIdx = (_dequeTail + dequeCapacity - 1) % dequeCapacity;
                    if (_dequePeaks[backIdx] <= framePeak)
                    {
                        _dequeTail = backIdx;
                    }
                    else
                    {
                        break;
                    }
                }

                _dequePeaks[_dequeTail] = framePeak;
                _dequeIndices[_dequeTail] = _sampleIndex;
                _dequeTail = (_dequeTail + 1) % dequeCapacity;

                while (_dequeHead != _dequeTail && _sampleIndex > _lookaheadFrames && _dequeIndices[_dequeHead] < _sampleIndex - _lookaheadFrames)
                {
                    _dequeHead = (_dequeHead + 1) % dequeCapacity;
                }

                const double windowPeak = _dequePeaks[_dequeHead];
                const double desiredGain = windowPeak > kLimiterCeiling ? (kLimiterCeiling / windowPeak) : 1.0;
                const double coeff = desiredGain < _limiterGain ? limiterAttack : limiterRelease;
                _limiterGain += (desiredGain - _limiterGain) * coeff;
                if (_limiterGain > 0.999999) { _limiterGain = 1.0; }
                ++_sampleIndex;
            }

            for (uint32_t ch = 0; ch < channels; ++ch)
            {
                const double out = std::clamp(static_cast<double>(delayed[ch]) * _limiterGain, -1.0, 1.0);
                samplePtr[ch] = static_cast<float>(out);
            }

            if (channels == 1)
            {
                const double absS = std::abs(static_cast<double>(samplePtr[0]));
                if (absS > peakL) { peakL = absS; }
                peakR = peakL;
            }
            else
            {
                const double absL = std::abs(static_cast<double>(samplePtr[0]));
                const double absR = std::abs(static_cast<double>(samplePtr[1]));
                if (absL > peakL) { peakL = absL; }
                if (absR > peakR) { peakR = absR; }
            }
        }

        if (anyFilterActive)
        {
            for (uint32_t ch = 0; ch < channels; ++ch)
            {
                _eq40Filters[ch].FlushDenormals();
                _eq125Filters[ch].FlushDenormals();
                _eq630Filters[ch].FlushDenormals();
                _eq4kFilters[ch].FlushDenormals();
                _eq14kFilters[ch].FlushDenormals();
                _bassFilters[ch].FlushDenormals();
                _trebleFilters[ch].FlushDenormals();
                _noiseFilters[ch].FlushDenormals();
            }
        }

        UpdateMeters(peakL, peakR, frameCount);
    }

    void AudioDspProcessor::UpdateFiltersIfNeeded(bool force) noexcept
    {
        if (!force && !_filtersDirty.exchange(false, std::memory_order_acquire))
        {
            return;
        }

        const double sr = static_cast<double>(_sampleRate);
        const double eq40 = static_cast<double>(_eq40Hz.load(std::memory_order_relaxed));
        const double eq125 = static_cast<double>(_eq125Hz.load(std::memory_order_relaxed));
        const double eq630 = static_cast<double>(_eq630Hz.load(std::memory_order_relaxed));
        const double eq4k = static_cast<double>(_eq4kHz.load(std::memory_order_relaxed));
        const double eq14k = static_cast<double>(_eq14kHz.load(std::memory_order_relaxed));
        const double bass = static_cast<double>(_bass.load(std::memory_order_relaxed));
        const double treble = static_cast<double>(_treble.load(std::memory_order_relaxed));
        const bool nrEnabled = _noiseReductionEnabled.load(std::memory_order_relaxed);
        const double nrAmount = static_cast<double>(_noiseReductionAmount.load(std::memory_order_relaxed));

        _eq40Active = std::abs(eq40 - 0.5) > kNeutralEpsilon;
        _eq125Active = std::abs(eq125 - 0.5) > kNeutralEpsilon;
        _eq630Active = std::abs(eq630 - 0.5) > kNeutralEpsilon;
        _eq4kActive = std::abs(eq4k - 0.5) > kNeutralEpsilon;
        _eq14kActive = std::abs(eq14k - 0.5) > kNeutralEpsilon;
        _bassActive = std::abs(bass - 0.5) > kNeutralEpsilon;
        _trebleActive = std::abs(treble - 0.5) > kNeutralEpsilon;
        _noiseActive = nrEnabled;

        const double db40 = (eq40 - 0.5) * 24.0;
        const double db125 = (eq125 - 0.5) * 24.0;
        const double db630 = (eq630 - 0.5) * 24.0;
        const double db4k = (eq4k - 0.5) * 24.0;
        const double db14k = (eq14k - 0.5) * 24.0;
        const double bassDb = (bass - 0.5) * 22.0;
        const double trebleDb = (treble - 0.5) * 22.0;
        const double nrCutoff = 14500.0 - nrAmount * 9500.0;

        for (uint32_t ch = 0; ch < _channels; ++ch)
        {
            if (_eq40Active) { _eq40Filters[ch].SetPeakingEq(sr, 40.0, 0.9, db40); }
            else { _eq40Filters[ch].SetIdentity(); }
            if (_eq125Active) { _eq125Filters[ch].SetPeakingEq(sr, 125.0, 0.9, db125); }
            else { _eq125Filters[ch].SetIdentity(); }
            if (_eq630Active) { _eq630Filters[ch].SetPeakingEq(sr, 630.0, 0.9, db630); }
            else { _eq630Filters[ch].SetIdentity(); }
            if (_eq4kActive) { _eq4kFilters[ch].SetPeakingEq(sr, 4000.0, 0.9, db4k); }
            else { _eq4kFilters[ch].SetIdentity(); }
            if (_eq14kActive) { _eq14kFilters[ch].SetPeakingEq(sr, 14000.0, 0.9, db14k); }
            else { _eq14kFilters[ch].SetIdentity(); }
            if (_bassActive) { _bassFilters[ch].SetLowShelf(sr, 100.0, 0.707, bassDb); }
            else { _bassFilters[ch].SetIdentity(); }
            if (_trebleActive) { _trebleFilters[ch].SetHighShelf(sr, 4500.0, 0.707, trebleDb); }
            else { _trebleFilters[ch].SetIdentity(); }
            if (_noiseActive) { _noiseFilters[ch].SetLowPass(sr, nrCutoff, 0.707); }
            else { _noiseFilters[ch].SetIdentity(); }
        }
    }

    void AudioDspProcessor::ComputeTargetGains(double& targetL, double& targetR) const noexcept
    {
        if (_isMuted.load(std::memory_order_relaxed))
        {
            targetL = 0.0;
            targetR = 0.0;
            return;
        }

        const auto mode = static_cast<VolumeMode>(_volumeMode.load(std::memory_order_relaxed));
        const bool isMono = _isMono.load(std::memory_order_relaxed);

        if (mode == VolumeMode::DualChannels)
        {
            const double left = VolumeToLinear(static_cast<double>(_volumeLeft.load(std::memory_order_relaxed)));
            if (isMono)
            {
                targetL = left;
                targetR = left;
                return;
            }

            targetL = left;
            targetR = VolumeToLinear(static_cast<double>(_volumeRight.load(std::memory_order_relaxed)));
            return;
        }

        const double master = VolumeToLinear(static_cast<double>(_masterVolume.load(std::memory_order_relaxed)));
        const double balance = static_cast<double>(_balance.load(std::memory_order_relaxed));
        const double panL = balance <= 0.5 ? 1.0 : (1.0 - balance) * 2.0;
        const double panR = balance >= 0.5 ? 1.0 : balance * 2.0;
        targetL = master * panL;
        targetR = master * panR;
    }

    double AudioDspProcessor::VolumeToLinear(double normalized) noexcept
    {
        if (normalized <= 0.0001)
        {
            return 0.0;
        }

        if (normalized >= 0.9999)
        {
            return 1.0;
        }

        // Power curve matches vintage deck taper while keeping 70-100% loud and full.
        return std::pow(normalized, 1.5);
    }

    double AudioDspProcessor::SoftLimit(double sample) noexcept
    {
        const double absSample = std::abs(sample);
        if (absSample <= kSoftLimitThreshold)
        {
            return sample;
        }

        const double excess = (absSample - kSoftLimitThreshold) / kSoftLimitHeadroom;
        const double limited = kSoftLimitThreshold + kSoftLimitHeadroom * std::tanh(excess);
        return sample < 0.0 ? -limited : limited;
    }

    void AudioDspProcessor::UpdateMeters(double peakL, double peakR, size_t frameCount) noexcept
    {
        const double dt = static_cast<double>(frameCount) / static_cast<double>(_sampleRate);
        const double targetL = std::clamp(std::sqrt(peakL) * 1.05, 0.0, 1.0);
        const double targetR = std::clamp(std::sqrt(peakR) * 1.05, 0.0, 1.0);

        const double attack = 1.0 - std::exp(-dt / kVuAttackSeconds);
        const double release = 1.0 - std::exp(-dt / kVuReleaseSeconds);

        const double prevVuL = static_cast<double>(_vuLeft.load(std::memory_order_relaxed));
        const double prevVuR = static_cast<double>(_vuRight.load(std::memory_order_relaxed));

        const double nextVuL = targetL > prevVuL ? prevVuL + (targetL - prevVuL) * attack : prevVuL + (targetL - prevVuL) * release;
        const double nextVuR = targetR > prevVuR ? prevVuR + (targetR - prevVuR) * attack : prevVuR + (targetR - prevVuR) * release;

        _vuLeft.store(static_cast<float>(nextVuL), std::memory_order_relaxed);
        _vuRight.store(static_cast<float>(nextVuR), std::memory_order_relaxed);

        const double prevPeakL = static_cast<double>(_peakHoldLeft.load(std::memory_order_relaxed));
        const double prevPeakR = static_cast<double>(_peakHoldRight.load(std::memory_order_relaxed));

        const double nextPeakL = peakL >= kPeakThreshold ? kPeakHoldSeconds : std::max(0.0, prevPeakL - dt);
        const double nextPeakR = peakR >= kPeakThreshold ? kPeakHoldSeconds : std::max(0.0, prevPeakR - dt);

        _peakHoldLeft.store(static_cast<float>(nextPeakL), std::memory_order_relaxed);
        _peakHoldRight.store(static_cast<float>(nextPeakR), std::memory_order_relaxed);
    }
}