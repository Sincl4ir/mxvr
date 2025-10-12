using System;
using UnityEngine;

namespace Pampero.SpectralAudio
{
    /// <summary>Runtime snapshot for Sample & Hold Filter parameters.</summary>
    public sealed class SampleHoldFilterRuntimeParams : IRuntimeParams
    {
        public float InternalWet;     // from base SO
        public float RateHz;          // step rate of S&H
        public float Slew;            // 0..1 smoothing between steps
        public float CutoffMinHz;     // min cutoff mapped from S&H
        public float CutoffMaxHz;     // max cutoff mapped from S&H
        public float ResonanceQ;      // 0.2..4 typical
        public float PreGainDb;       // pre-filter gain
        public float OutputGainDb;    // post-filter gain
        public float StereoSpread;    // 0..1 (how different L/R S&H are)
    }

    [CreateAssetMenu(menuName = "SpectralAudio/Effects/Sample & Hold Filter Params", fileName = "SampleHoldFilterParams")]
    public sealed class SampleHoldFilterParamsSO : EffectParamsSO
    {
        [Header("Sample & Hold")]
        [SerializeField, Range(0.0f, 20.0f)]
        private float _rateHz = 4.0f;

        [SerializeField, Range(0.0f, 1.0f)]
        [Tooltip("0 = hard steps, 1 = strong smoothing between steps.")]
        private float _slew = 0.15f;

        [SerializeField, Min(10.0f)]
        private float _cutoffMinHz = 80.0f;

        [SerializeField, Min(20.0f)]
        private float _cutoffMaxHz = 2000.0f;

        [SerializeField, Range(0.2f, 4.0f)]
        private float _resonanceQ = 0.8f;

        [Header("Gain / Stereo")]
        [SerializeField, Range(-24.0f, +12.0f)]
        private float _preGainDb = 0.0f;

        [SerializeField, Range(-24.0f, +6.0f)]
        private float _outputGainDb = 0.0f;

        [SerializeField, Range(0.0f, 1.0f)]
        [Tooltip("0 = same random for L/R, 1 = independent sequences.")]
        private float _stereoSpread = 0.75f;

        public float RateHz => _rateHz;
        public float Slew => _slew;
        public float CutoffMinHz => _cutoffMinHz;
        public float CutoffMaxHz => _cutoffMaxHz;
        public float ResonanceQ => _resonanceQ;
        public float PreGainDb => _preGainDb;
        public float OutputGainDb => _outputGainDb;
        public float StereoSpread => _stereoSpread;

        public override IRuntimeParams CreateRuntimeParams()
        {
            // Ensure min <= max
            float min = Mathf.Max(10.0f, Mathf.Min(_cutoffMinHz, _cutoffMaxHz));
            float max = Mathf.Max(min + 1.0f, _cutoffMaxHz);

            return new SampleHoldFilterRuntimeParams
            {
                InternalWet = InternalWet,
                RateHz = Mathf.Max(0.0f, _rateHz),
                Slew = Mathf.Clamp01(_slew),
                CutoffMinHz = min,
                CutoffMaxHz = max,
                ResonanceQ = Mathf.Clamp(_resonanceQ, 0.2f, 4.0f),
                PreGainDb = _preGainDb,
                OutputGainDb = _outputGainDb,
                StereoSpread = Mathf.Clamp01(_stereoSpread)
            };
        }
    }
}