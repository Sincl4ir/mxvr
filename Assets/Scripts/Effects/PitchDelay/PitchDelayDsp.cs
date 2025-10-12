using System;
using UnityEngine;

namespace Pampero.SpectralAudio
{
    public sealed class PitchDelayDsp : IEffectDsp
    {
        private const int MaxVoices = 3;

        // Params
        private float _internalWet;
        private float _preGain;   // linear
        private float _outGain;   // linear
        private float _maxDelaySeconds;

        private VoiceParams[] _voices; // runtime copy

        // Runtime buffers
        private int _sampleRate;
        private int _channels;
        private int _bufferLen; // per-voice, per-channel

        private float[][] _bufL; // [voice][sample]
        private float[][] _bufR; // [voice][sample] if stereo

        private int[] _writeIdx;
        private double[] _readPosL;
        private double[] _readPosR;

        public void Init(int sampleRate, int channels, IRuntimeParams runtimeParams)
        {
            _sampleRate = Mathf.Max(1, sampleRate);
            _channels = Mathf.Clamp(channels, 1, 2);

            ApplyParams(runtimeParams);

            _bufferLen = Mathf.Max(1, (int)Mathf.Ceil(_maxDelaySeconds * _sampleRate) + 4);

            int voiceCount = _voices.Length;

            _bufL = new float[voiceCount][];
            _bufR = (_channels == 2) ? new float[voiceCount][] : null;

            _writeIdx = new int[voiceCount];
            _readPosL = new double[voiceCount];
            _readPosR = (_channels == 2) ? new double[voiceCount] : null;

            for (int v = 0; v < voiceCount; v++)
            {
                _bufL[v] = new float[_bufferLen];
                _writeIdx[v] = 0;

                double startRead = _bufferLen - _voices[v].DelaySamples;
                _readPosL[v] = startRead;

                if (_channels == 2)
                {
                    _bufR[v] = new float[_bufferLen];
                    _readPosR[v] = startRead;
                }
            }
        }

        public void ApplyParams(IRuntimeParams runtimeParams)
        {
            var p = (PitchDelayRuntimeParams)runtimeParams;

            _internalWet = Mathf.Clamp01(p.InternalWet);
            _preGain = DbToLin(p.PreGainDb);
            _outGain = DbToLin(p.OutputGainDb);
            _maxDelaySeconds = Mathf.Clamp(p.MaxDelaySeconds, 0.5f, 8f);

            // Copiar voces y precomputar ratios/delays
            var src = p.Voices ?? Array.Empty<PitchDelayVoice>();
            int count = Mathf.Min(src.Length, MaxVoices);

            _voices = new VoiceParams[count];
            for (int i = 0; i < count; i++)
            {
                var sv = src[i];
                _voices[i] = new VoiceParams
                {
                    Enabled = sv.Enabled,
                    Ratio = (float)Math.Pow(2.0, sv.Semitones / 12.0),
                    DelayMs = Mathf.Clamp(sv.DelayMs, 20f, 2000f),
                    Feedback = Mathf.Clamp(sv.Feedback, 0f, 0.95f),
                    Level = Mathf.Clamp01(sv.Level),
                    Pan = Mathf.Clamp(sv.Pan, -1f, 1f)
                };
            }

            // Si ya hay buffers, actualizar DelaySamples
            if (_sampleRate > 0 && _voices != null)
            {
                for (int v = 0; v < _voices.Length; v++)
                {
                    _voices[v].DelaySamples = Mathf.Max(1, (int)(_voices[v].DelayMs * 0.001f * _sampleRate));
                }
            }
        }

        public void ProcessBlock(float[] inBuffer, float[] outBuffer, int frames, int channels)
        {
            // Limpio salida
            Array.Clear(outBuffer, 0, frames * channels);

            // Ganancias de panorámica constantes
            // pan ∈ [-1,1] → gains L,R por voz
            for (int n = 0; n < frames; n++)
            {
                float dryL = inBuffer[n * channels + 0] * _preGain;
                float dryR = (channels == 2) ? inBuffer[n * 2 + 1] * _preGain : dryL;

                float wetL = 0f;
                float wetR = (channels == 2) ? 0f : 0f;

                for (int v = 0; v < _voices.Length; v++)
                {
                    if (!_voices[v].Enabled)
                    {
                        continue;
                    }

                    // Pan gains
                    float pan = _voices[v].Pan;
                    float gL = Mathf.Cos(0.25f * Mathf.PI * (pan + 1f)); // constant-power
                    float gR = Mathf.Sin(0.25f * Mathf.PI * (pan + 1f));

                    // --- Escribir en buffers (input + feedback de la voz) ---
                    // usamos el output de la voz previo (feedback sample by sample)
                    // Para estabilidad simple, acumulamos feedback del sample anterior directamente.
                    // (efecto clásico de delay)
                    float fbL = _voices[v].LastOutL * _voices[v].Feedback;
                    float writeL = dryL + fbL;
                    _bufL[v][_writeIdx[v]] = writeL;

                    float fbR = (channels == 2) ? _voices[v].LastOutR * _voices[v].Feedback : fbL;
                    if (channels == 2)
                    {
                        float writeR = dryR + fbR;
                        _bufR[v][_writeIdx[v]] = writeR;
                    }

                    // --- Leer con pitch (interp lineal), desde lectura fraccional ---
                    float yL = ReadInterp(_bufL[v], _readPosL[v]);
                    float yR = (channels == 2) ? ReadInterp(_bufR[v], _readPosR[v]) : yL;

                    // Avanzar punteros
                    _writeIdx[v]++;
                    if (_writeIdx[v] >= _bufferLen)
                    {
                        _writeIdx[v] = 0;
                    }

                    // La lectura arranca delaySamples atrás; avanza a 'ratio'
                    double inc = _voices[v].Ratio;
                    _readPosL[v] += inc;
                    if (_readPosL[v] >= _bufferLen)
                    {
                        _readPosL[v] -= _bufferLen;
                    }

                    if (channels == 2)
                    {
                        _readPosR[v] += inc;
                        if (_readPosR[v] >= _bufferLen)
                        {
                            _readPosR[v] -= _bufferLen;
                        }
                    }

                    // Guardar para feedback del próximo sample
                    _voices[v].LastOutL = yL;
                    if (channels == 2)
                    {
                        _voices[v].LastOutR = yR;
                    }
                    else
                    {
                        _voices[v].LastOutR = yL;
                    }

                    // Mezclar a wet con nivel y pan
                    float lvl = _voices[v].Level;
                    wetL += yL * lvl * gL;
                    if (channels == 2)
                    {
                        wetR += yR * lvl * gR;
                    }
                }

                // Mezcla local (internalWet) y salida global
                float outL = dryL * (1f - _internalWet) + wetL * _internalWet;
                outL *= _outGain;

                if (channels == 2)
                {
                    float outR = dryR * (1f - _internalWet) + wetR * _internalWet;
                    outR *= _outGain;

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
            if (_voices == null || _voices.Length == 0)
            {
                return;
            }

            // Limpiar estados de feedback por voz
            for (int v = 0; v < _voices.Length; v++)
            {
                _voices[v].LastOutL = 0f;
                _voices[v].LastOutR = 0f;
            }

            // Si no hay buffers aún (p.ej. antes de Init), nada que hacer
            if (_bufL == null || _writeIdx == null)
            {
                return;
            }

            // Ring buffers a cero y punteros reiniciados
            for (int v = 0; v < _voices.Length; v++)
            {
                if (_bufL[v] != null && _bufL[v].Length > 0)
                {
                    Array.Clear(_bufL[v], 0, _bufL[v].Length);
                }
                if (_channels == 2 && _bufR != null && _bufR[v] != null && _bufR[v].Length > 0)
                {
                    Array.Clear(_bufR[v], 0, _bufR[v].Length);
                }

                _writeIdx[v] = 0;

                // La lectura debe comenzar "delaySamples" atrás del write pointer.
                // Con write=0 y buffer ya en cero, es equivalente a:
                int delay = Math.Max(1, _voices[v].DelaySamples);
                double startRead = _bufferLen - delay;

                _readPosL[v] = startRead;
                if (_channels == 2 && _readPosR != null)
                {
                    _readPosR[v] = startRead;
                }
            }
        }

        // --- helpers ---

        private static float DbToLin(float db)
        {
            return Mathf.Pow(10f, db / 20f);
        }

        private static float ReadInterp(float[] buf, double pos)
        {
            int i0 = (int)pos;
            int i1 = (i0 + 1) % buf.Length;
            float t = (float)(pos - i0);
            return buf[i0] + (buf[i1] - buf[i0]) * t;
        }

        private struct VoiceParams
        {
            public bool Enabled;
            public float Ratio;
            public float DelayMs;
            public int DelaySamples;
            public float Feedback;
            public float Level;
            public float Pan;

            // feedback state
            public float LastOutL;
            public float LastOutR;
        }
    }
}