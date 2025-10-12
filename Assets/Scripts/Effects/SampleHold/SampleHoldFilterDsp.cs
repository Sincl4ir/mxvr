using System;
using UnityEngine;

namespace Pampero.SpectralAudio
{
    /// <summary>
    /// Sample & Hold controlled low-pass filter:
    /// - Random steps at RateHz, smoothed by Slew.
    /// - Cutoff maps from [min,max] Hz based on S&H value.
    /// - 2-pole state-variable filter (Chamberlin) low-pass output.
    /// </summary>
    public sealed class SampleHoldFilterDsp : IEffectDsp
    {
        // Params
        private float _internalWet;
        private float _rateHz;
        private float _slew;
        private float _cutoffMinHz;
        private float _cutoffMaxHz;
        private float _resonanceQ;
        private float _preGain;
        private float _outGain;
        private float _stereoSpread;

        // Runtime
        private int _sampleRate;
        private int _channels;

        // S&H per channel
        private double _timerL;
        private double _timerR;
        private double _period;
        private float _targetL;
        private float _targetR;
        private float _valueL;
        private float _valueR;
        private uint _rngL;
        private uint _rngR;

        // SVF state per channel
        private float _ic1eqL, _ic2eqL;
        private float _ic1eqR, _ic2eqR;

        public void Init(int sampleRate, int channels, IRuntimeParams runtimeParams)
        {
            _sampleRate = Mathf.Max(1, sampleRate);
            _channels = Mathf.Clamp(channels, 1, 2);

            ResetState();
            ApplyParams(runtimeParams);
        }

        public void ApplyParams(IRuntimeParams runtimeParams)
        {
            var p = (SampleHoldFilterRuntimeParams)runtimeParams;

            _internalWet = Mathf.Clamp01(p.InternalWet);
            _rateHz = Mathf.Max(0.0f, p.RateHz);
            _slew = Mathf.Clamp01(p.Slew);
            _cutoffMinHz = Mathf.Max(10.0f, p.CutoffMinHz);
            _cutoffMaxHz = Mathf.Max(_cutoffMinHz + 1.0f, p.CutoffMaxHz);
            _resonanceQ = Mathf.Clamp(p.ResonanceQ, 0.2f, 4.0f);
            _preGain = DbToLin(p.PreGainDb);
            _outGain = DbToLin(p.OutputGainDb);
            _stereoSpread = Mathf.Clamp01(p.StereoSpread);

            _period = (_rateHz > 0.0001f) ? 1.0 / _rateHz : 1e9;
        }

        public void ProcessBlock(float[] inBuffer, float[] outBuffer, int frames, int channels)
        {
            for (int n = 0; n < frames; n++)
            {
                // --- Update S&H per channel ---
                // Left
                _timerL += 1.0 / _sampleRate;
                if (_timerL >= _period)
                {
                    _timerL -= _period;
                    _targetL = NextRandomBipolar(ref _rngL);
                }
                _valueL += (_targetL - _valueL) * _slew;

                // Right (only if stereo)
                if (channels == 2)
                {
                    _timerR += 1.0 / _sampleRate;
                    if (_timerR >= _period)
                    {
                        _timerR -= _period;

                        // With spread, decorrelate target for R (mix new random with L's value)
                        float rnd = NextRandomBipolar(ref _rngR);
                        _targetR = Mathf.Lerp(_targetL, rnd, _stereoSpread);
                    }
                    _valueR += (_targetR - _valueR) * _slew;
                }

                // Map S&H in [-1,1] to cutoff [min,max] (skewed to feel musical)
                float cutoffL = MapSnHToCutoff(_valueL);
                float gL = CalcG(cutoffL);
                float k = 1.0f / Mathf.Max(0.0001f, _resonanceQ);

                // Left input
                float inL = inBuffer[n * channels + 0] * _preGain;
                float lpL = SvfLowpass(inL, gL, k, ref _ic1eqL, ref _ic2eqL);
                float outL = inL * (1.0f - _internalWet) + lpL * _internalWet;

                if (channels == 2)
                {
                    float cutoffR = MapSnHToCutoff(_valueR);
                    float gR = CalcG(cutoffR);

                    float inR = inBuffer[n * 2 + 1] * _preGain;
                    float lpR = SvfLowpass(inR, gR, k, ref _ic1eqR, ref _ic2eqR);
                    float outR = inR * (1.0f - _internalWet) + lpR * _internalWet;

                    outBuffer[n * 2 + 0] = outL * _outGain;
                    outBuffer[n * 2 + 1] = outR * _outGain;
                }
                else
                {
                    outBuffer[n] = outL * _outGain;
                }
            }
        }

        public void ResetState()
        {
            _timerL = 0.0;
            _timerR = 0.0;
            _targetL = 0.0f;
            _targetR = 0.0f;
            _valueL = 0.0f;
            _valueR = 0.0f;

            _rngL = 0xA3C59ACu;
            _rngR = 0x3C6EF35Fu;

            _ic1eqL = _ic2eqL = 0.0f;
            _ic1eqR = _ic2eqR = 0.0f;
        }

        // --- Helpers ---

        private static float DbToLin(float db)
        {
            return Mathf.Pow(10.0f, db / 20.0f);
        }

        private float MapSnHToCutoff(float x)
        {
            // x in [-1,1] → t in [0,1]
            float t = (x * 0.5f) + 0.5f;

            // perceptual skew toward lower freqs (feel more musical on bass):
            // t' = t^0.5 (sqrt)
            t = Mathf.Sqrt(Mathf.Clamp01(t));

            // map to [min,max]
            return Mathf.Lerp(_cutoffMinHz, _cutoffMaxHz, t);
        }

        // Chamberlin SVF helper: g = tan(pi*fc/fs) approx.
        private float CalcG(float cutoffHz)
        {
            float fc = Mathf.Clamp(cutoffHz, 10.0f, _sampleRate * 0.45f);
            // fast approx for tan(pi*fc/fs): 2*sin(pi*fc/fs) / (1 + cos(...)) works but tanf is ok here.
            double x = Math.PI * fc / _sampleRate;
            return (float)Math.Tan(x);
        }

        // SVF (Zavalishin “Linear Trapezoidal” form)
        private static float SvfLowpass(float v0, float g, float k, ref float ic1eq, ref float ic2eq)
        {
            // v1 = (v0 - ic2eq - k * ic1eq) / (1 + k*g + g*g)
            float a = 1.0f / (1.0f + k * g + g * g);
            float v1 = (v0 - ic2eq - k * ic1eq) * a;
            float v2 = ic1eq + g * v1;
            float lp = ic2eq + g * v2;

            ic1eq = v2 + g * v1;
            ic2eq = lp + g * v2;

            return lp;
        }

        private static float NextRandomBipolar(ref uint state)
        {
            // xorshift32
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
            float u = (state & 0x7FFFFFFFu) / 2147483648.0f; // [0,1)
            return u * 2.0f - 1.0f; // [-1,1]
        }
    }
}