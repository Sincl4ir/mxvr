using System;
using UnityEngine;

namespace Pampero.SpectralAudio
{
    /// <summary>
    /// Simple ring modulator:
    /// out = HP( (in * pregain) * carrier ) * outGain, then mix via InternalWet at the engine or effect level.
    /// - Carrier: sine or triangle oscillator
    /// - LFO (sine) modulates carrier frequency linearly: f = base * (1 + depth * lfo)
    /// - 1st-order high-pass at ~30 Hz to reduce DC/rumble
    /// </summary>
    public sealed class RingModDsp : IEffectDsp
    {
        // Params
        private float _internalWet;
        private float _carrierFreqHz;
        private float _lfoRateHz;
        private float _lfoDepth;
        private Waveform _carrierWave;
        private float _preGain;   // linear
        private float _outGain;   // linear

        // Runtime
        private int _sampleRate;
        private int _channels;

        private double _carrierPhase; // 0..1
        private double _lfoPhase;     // 0..1

        // DC-blocker: y[n] = x[n] - x[n-1] + R*y[n-1]
        private float _dcR;
        private float _prevInL;
        private float _prevOutL;
        private float _prevInR;
        private float _prevOutR;

        public void Init(int sampleRate, int channels, IRuntimeParams runtimeParams)
        {
            _sampleRate = Mathf.Max(1, sampleRate);
            _channels = Mathf.Clamp(channels, 1, 2);

            _carrierPhase = 0.0;
            _lfoPhase = 0.0;

            // DC-blocker coefficient (fc ≈ 30 Hz)
            float fc = 30.0f;
            float twoPiFcFs = 2.0f * Mathf.PI * fc / _sampleRate;
            _dcR = Mathf.Exp(-twoPiFcFs);         // ~0.996–0.999
            _prevInL = 0.0f; _prevOutL = 0.0f;
            _prevInR = 0.0f; _prevOutR = 0.0f;

            ApplyParams(runtimeParams);
        }

        public void ApplyParams(IRuntimeParams runtimeParams)
        {
            var p = (RingModRuntimeParams)runtimeParams;

            _internalWet = Mathf.Clamp01(p.InternalWet);
            _carrierFreqHz = Mathf.Max(0.1f, p.CarrierFreqHz);
            _lfoRateHz = Mathf.Max(0.0f, p.LfoRateHz);
            _lfoDepth = Mathf.Clamp01(p.LfoDepth);
            _carrierWave = p.CarrierWave;

            _preGain = DbToLin(p.PreGainDb);
            _outGain = DbToLin(p.OutputGainDb);
        }

        public void ProcessBlock(float[] inBuffer, float[] outBuffer, int frames, int channels)
        {
            double lfoInc = (_lfoRateHz / _sampleRate); // phase in [0..1) per sample

            for (int n = 0; n < frames; n++)
            {
                // LFO in [-1,1]
                float lfo = (float)Math.Sin(2.0 * Math.PI * _lfoPhase);

                // Carrier freq mod: f = base * (1 + depth * lfo)
                float modFactor = 1.0f + _lfoDepth * lfo;
                if (modFactor < 0.01f)
                {
                    modFactor = 0.01f; // avoid negative/near-zero freq
                }
                float curFreq = _carrierFreqHz * modFactor;
                double carrierInc = curFreq / _sampleRate;

                // Advance phases
                _lfoPhase += lfoInc;
                if (_lfoPhase >= 1.0) { _lfoPhase -= 1.0; }

                _carrierPhase += carrierInc;
                if (_carrierPhase >= 1.0) { _carrierPhase -= 1.0; }

                // Carrier sample
                float carrier = GenerateWave(_carrierWave, _carrierPhase);

                // LEFT
                float inL = inBuffer[n * channels + 0] * _preGain;
                float wetL = DcBlocker(inL * carrier, ref _prevInL, ref _prevOutL) * _outGain;
                float outL = inL * (1.0f - _internalWet) + wetL * _internalWet;

                if (channels == 2)
                {
                    float inR = inBuffer[n * 2 + 1] * _preGain;
                    float wetR = DcBlocker(inR * carrier, ref _prevInR, ref _prevOutR) * _outGain;
                    float outR = inR * (1.0f - _internalWet) + wetR * _internalWet;

                    outBuffer[n * 2 + 0] = outL;
                    outBuffer[n * 2 + 1] = outR;
                }
                else
                {
                    outBuffer[n] = outL;
                }
            }
        }

        public void ResetState()
        {
            _carrierPhase = 0.0;
            _lfoPhase = 0.0;
            _prevInL = 0.0f; _prevOutL = 0.0f;
            _prevInR = 0.0f; _prevOutR = 0.0f;
        }

        private static float DbToLin(float db)
        {
            return Mathf.Pow(10.0f, db / 20.0f);
        }

        private static float GenerateWave(Waveform wf, double phase01)
        {
            if (wf == Waveform.Triangle)
            {
                float x = (float)phase01;
                return 4.0f * Mathf.Abs(x - 0.5f) - 1.0f;
            }
            else
            {
                return (float)Math.Sin(2.0 * Math.PI * phase01);
            }
        }

        private float DcBlocker(float x, ref float xPrev, ref float yPrev)
        {
            // y[n] = x[n] - x[n-1] + R * y[n-1]
            float y = x - xPrev + _dcR * yPrev;
            xPrev = x;
            yPrev = y;
            return y;
        }
    }
}