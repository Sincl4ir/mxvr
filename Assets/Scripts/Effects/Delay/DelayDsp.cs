using System;

namespace Pampero.SpectralAudio
{
    /// <summary>Runtime snapshot of Delay parameters.</summary>
    public sealed class DelayRuntimeParams : IRuntimeParams
    {
        public float InternalWet; // copied from SO.InternalWet
        public float DelayMs;
        public float Feedback;    // 0..0.95 recommended
        public float Tone;        // 0..1   (simple LP tone in feedback path)
    }

    /// <summary>
    /// Simple delay with feedback and a one-pole low-pass tone inside the feedback loop.
    /// </summary>
    public sealed class DelayDsp : IEffectDsp
    {
        private float[] _delayL;
        private float[] _delayR;
        private int _writeL;
        private int _writeR;
        private int _delaySamples;

        private float _feedback;
        private float _tone;      // 0..1 : blends input into the feedback path (simple "darker repeats")
        private float _internalWet;

        private int _sampleRate;
        private int _channels;

        public void Init(int sampleRate, int channels, IRuntimeParams runtimeParams)
        {
            _sampleRate = sampleRate;
            _channels = channels;
            ApplyParams(runtimeParams);

            int minLen = Math.Max(_delaySamples + _sampleRate, 2048);
            _delayL = new float[minLen];
            _writeL = 0;
            if (channels == 2)
            {
                _delayR = new float[minLen];
                _writeR = 0;
            }
            else
            {
                _delayR = null;
                _writeR = 0;
            }
        }

        public void ApplyParams(IRuntimeParams runtimeParams)
        {
            var p = (DelayRuntimeParams)runtimeParams;

            _internalWet = p.InternalWet;
            _delaySamples = Math.Max(1, (int)(p.DelayMs * 0.001f * _sampleRate));
            _feedback = Math.Clamp(p.Feedback, 0f, 0.95f);
            _tone = Math.Clamp(p.Tone, 0f, 1f);
        }

        public void ProcessBlock(float[] inBuffer, float[] outBuffer, int frames, int channels)
        {
            // Per-sample processing; simple and clear for a first implementation.
            for (int n = 0; n < frames; n++)
            {
                // Left
                float inL = inBuffer[n * channels + 0];
                int readL = _writeL - _delaySamples; if (readL < 0) readL += _delayL.Length;
                float delayedL = _delayL[readL];

                // Feedback with a very simple "tone" as low-pass blend
                float fbL = delayedL * (1f - _tone) + inL * _feedback * _tone;
                _delayL[_writeL] = inL + fbL;
                _writeL = (_writeL + 1) % _delayL.Length;

                float wetL = delayedL;

                if (channels == 2)
                {
                    float inR = inBuffer[n * 2 + 1];
                    int readR = _writeR - _delaySamples; if (readR < 0) readR += _delayR.Length;
                    float delayedR = _delayR[readR];
                    float fbR = delayedR * (1f - _tone) + inR * _feedback * _tone;
                    _delayR[_writeR] = inR + fbR;
                    _writeR = (_writeR + 1) % _delayR.Length;

                    float wetR = delayedR;

                    // Local dry/wet (effect-level), the engine also has a global dry/wet if desired
                    outBuffer[n * 2 + 0] = inL * (1f - _internalWet) + wetL * _internalWet;
                    outBuffer[n * 2 + 1] = inR * (1f - _internalWet) + wetR * _internalWet;
                }
                else
                {
                    outBuffer[n] = inL * (1f - _internalWet) + wetL * _internalWet;
                }
            }
        }

        public void ResetState()
        {
            if (_delayL != null && _delayL.Length > 0)
            {
                Array.Clear(_delayL, 0, _delayL.Length);
            }
            if (_delayR != null && _delayR.Length > 0)
            {
                Array.Clear(_delayR, 0, _delayR.Length);
            }
            _writeL = 0;
            _writeR = 0;
        }
    }
}