using UnityEngine;

namespace Pampero.SpectralAudio.Capture
{
    /// <summary>RMS con ventana y compuerta por histéresis.</summary>
    public sealed class LevelAnalyzer : IAudioAnalyzer
    {
        private readonly int _sampleRate;
        private readonly int _channels;
        private readonly int _windowSamples;
        private readonly float _thOnLin;
        private readonly float _thOffLin;

        private float _rms;
        private float _peak;
        private bool _isActive;

        public float LevelRms => _rms;
        public float LevelPeak => _peak;
        public bool IsActiveVoice => _isActive;

        public LevelAnalyzer(int sampleRate, int channels, AnalyzerConfigSO cfg)
        {
            _sampleRate = Mathf.Max(1, sampleRate);
            _channels = Mathf.Clamp(channels, 1, 2);
            _windowSamples = Mathf.Max(1, (int)(cfg.RmsWindowMs * 0.001f * _sampleRate));
            _thOnLin = DbToLin(cfg.ThresholdOnDb);
            _thOffLin = DbToLin(cfg.ThresholdOffDb);
        }

        public void ProcessBlock(float[] interleaved, int frames, int channels)
        {
            if (channels != _channels) { /* tolerante */ }

            // RMS simple por bloque (suficiente para gating)
            double sumSq = 0.0;
            float peak = 0f;
            int samples = frames * channels;
            for (int i = 0; i < samples; i++)
            {
                float v = interleaved[i];
                sumSq += v * v;
                float a = Mathf.Abs(v);
                if (a > peak) { peak = a; }
            }

            float rms = Mathf.Sqrt((float)(sumSq / Mathf.Max(1, samples)));
            // Suavizado leve
            _rms = Mathf.Lerp(_rms, rms, 0.2f);
            _peak = Mathf.Max(peak, _peak * 0.9f);

            // Histéresis on/off
            if (_isActive)
            {
                if (_rms < _thOffLin) { _isActive = false; }
            }
            else
            {
                if (_rms > _thOnLin) { _isActive = true; }
            }
        }

        private static float DbToLin(float db) { return Mathf.Pow(10f, db / 20f); }
    }
}