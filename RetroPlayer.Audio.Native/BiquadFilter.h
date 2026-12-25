#pragma once

#include <algorithm>
#include <cmath>
#include <numbers>

namespace rp_audio
{
    // Double-precision Direct Form II Transposed biquad filter with click-free coefficient updates.
    class BiquadFilter final
    {
    public:
        void Reset() noexcept
        {
            _z1 = 0.0;
            _z2 = 0.0;
        }

        void SetIdentity() noexcept
        {
            _b0 = 1.0;
            _b1 = 0.0;
            _b2 = 0.0;
            _a1 = 0.0;
            _a2 = 0.0;
        }

        void SetPeakingEq(double sampleRate, double frequency, double q, double gainDb) noexcept
        {
            const double sr = std::max(8000.0, sampleRate);
            const double freq = std::clamp(frequency, 10.0, sr * 0.45);
            const double safeQ = std::max(0.1, q);
            const double omega = 2.0 * std::numbers::pi * freq / sr;
            const double sn = std::sin(omega);
            const double cs = std::cos(omega);
            const double alpha = sn / (2.0 * safeQ);
            const double amp = std::pow(10.0, gainDb / 40.0);

            const double b0 = 1.0 + alpha * amp;
            const double b1 = -2.0 * cs;
            const double b2 = 1.0 - alpha * amp;
            const double a0 = 1.0 + alpha / amp;
            const double a1 = -2.0 * cs;
            const double a2 = 1.0 - alpha / amp;

            SetNormalized(b0, b1, b2, a0, a1, a2);
        }

        void SetLowShelf(double sampleRate, double frequency, double q, double gainDb) noexcept
        {
            const double sr = std::max(8000.0, sampleRate);
            const double freq = std::clamp(frequency, 10.0, sr * 0.45);
            const double safeQ = std::max(0.1, q);
            const double omega = 2.0 * std::numbers::pi * freq / sr;
            const double sn = std::sin(omega);
            const double cs = std::cos(omega);
            const double alpha = sn / (2.0 * safeQ);
            const double amp = std::pow(10.0, gainDb / 40.0);
            const double twoSqrtAAlpha = 2.0 * std::sqrt(amp) * alpha;

            const double b0 = amp * ((amp + 1.0) - (amp - 1.0) * cs + twoSqrtAAlpha);
            const double b1 = 2.0 * amp * ((amp - 1.0) - (amp + 1.0) * cs);
            const double b2 = amp * ((amp + 1.0) - (amp - 1.0) * cs - twoSqrtAAlpha);
            const double a0 = (amp + 1.0) + (amp - 1.0) * cs + twoSqrtAAlpha;
            const double a1 = -2.0 * ((amp - 1.0) + (amp + 1.0) * cs);
            const double a2 = (amp + 1.0) + (amp - 1.0) * cs - twoSqrtAAlpha;

            SetNormalized(b0, b1, b2, a0, a1, a2);
        }

        void SetHighShelf(double sampleRate, double frequency, double q, double gainDb) noexcept
        {
            const double sr = std::max(8000.0, sampleRate);
            const double freq = std::clamp(frequency, 10.0, sr * 0.45);
            const double safeQ = std::max(0.1, q);
            const double omega = 2.0 * std::numbers::pi * freq / sr;
            const double sn = std::sin(omega);
            const double cs = std::cos(omega);
            const double alpha = sn / (2.0 * safeQ);
            const double amp = std::pow(10.0, gainDb / 40.0);
            const double twoSqrtAAlpha = 2.0 * std::sqrt(amp) * alpha;

            const double b0 = amp * ((amp + 1.0) + (amp - 1.0) * cs + twoSqrtAAlpha);
            const double b1 = -2.0 * amp * ((amp - 1.0) + (amp + 1.0) * cs);
            const double b2 = amp * ((amp + 1.0) + (amp - 1.0) * cs - twoSqrtAAlpha);
            const double a0 = (amp + 1.0) - (amp - 1.0) * cs + twoSqrtAAlpha;
            const double a1 = 2.0 * ((amp - 1.0) - (amp + 1.0) * cs);
            const double a2 = (amp + 1.0) - (amp - 1.0) * cs - twoSqrtAAlpha;

            SetNormalized(b0, b1, b2, a0, a1, a2);
        }

        void SetLowPass(double sampleRate, double frequency, double q) noexcept
        {
            const double sr = std::max(8000.0, sampleRate);
            const double freq = std::clamp(frequency, 10.0, sr * 0.45);
            const double safeQ = std::max(0.1, q);
            const double omega = 2.0 * std::numbers::pi * freq / sr;
            const double sn = std::sin(omega);
            const double cs = std::cos(omega);
            const double alpha = sn / (2.0 * safeQ);

            const double b0 = (1.0 - cs) * 0.5;
            const double b1 = 1.0 - cs;
            const double b2 = (1.0 - cs) * 0.5;
            const double a0 = 1.0 + alpha;
            const double a1 = -2.0 * cs;
            const double a2 = 1.0 - alpha;

            SetNormalized(b0, b1, b2, a0, a1, a2);
        }

        double Process(double input) noexcept
        {
            const double output = _b0 * input + _z1;
            _z1 = _b1 * input - _a1 * output + _z2;
            _z2 = _b2 * input - _a2 * output;
            return output;
        }

        void FlushDenormals() noexcept
        {
            if (std::abs(_z1) < 1.0e-24)
            {
                _z1 = 0.0;
            }
            if (std::abs(_z2) < 1.0e-24)
            {
                _z2 = 0.0;
            }
        }

    private:
        void SetNormalized(double b0, double b1, double b2, double a0, double a1, double a2) noexcept
        {
            const double invA0 = 1.0 / a0;
            _b0 = b0 * invA0;
            _b1 = b1 * invA0;
            _b2 = b2 * invA0;
            _a1 = a1 * invA0;
            _a2 = a2 * invA0;
        }

        double _b0 = 1.0;
        double _b1 = 0.0;
        double _b2 = 0.0;
        double _a1 = 0.0;
        double _a2 = 0.0;
        double _z1 = 0.0;
        double _z2 = 0.0;
    };
}