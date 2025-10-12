using UnityEngine;

namespace Pampero.SpectralAudio
{
    /// <summary>Runtime snapshot for Ring Mod parameters.</summary>
    public sealed class RingModRuntimeParams : IRuntimeParams
    {
        public float InternalWet;     // from EffectParamsSO.InternalWet
        public float CarrierFreqHz;   // base frequency of the carrier
        public float LfoRateHz;       // LFO rate in Hz
        public float LfoDepth;        // 0..1, depth applied to carrier freq
        public Waveform CarrierWave;  // Sine or Triangle
        public float PreGainDb;       // input pregain (dB)
        public float OutputGainDb;    // output gain (dB)
    }

    public enum Waveform
    {
        Sine = 0,
        Triangle = 1
    }

    /// <summary>ScriptableObject that defines Ring Mod parameters (Editor-friendly).</summary>
    [CreateAssetMenu(menuName = "SpectralAudio/Effects/Ring Mod Params", fileName = "RingModParams")]
    public sealed class RingModParamsSO : EffectParamsSO
    {
        [Header("Carrier")]
        [SerializeField, Tooltip("Base frequency of the carrier oscillator in Hz.")]
        [Min(0.1f)] private float _carrierFreqHz = 110.0f;

        [SerializeField, Tooltip("Carrier waveform shape.")]
        private Waveform _carrierWave = Waveform.Sine;

        [Header("LFO (modulates carrier frequency)")]
        [SerializeField, Tooltip("LFO rate in Hz.")]
        [Range(0.0f, 20.0f)] private float _lfoRateHz = 2.0f;

        [SerializeField, Tooltip("Depth applied to the carrier frequency (0..1).")]
        [Range(0.0f, 1.0f)] private float _lfoDepth = 0.5f;

        [Header("Gain")]
        [SerializeField, Tooltip("Pregain applied to the input before modulation (dB).")]
        [Range(-24.0f, +12.0f)] private float _preGainDb = 0.0f;

        [SerializeField, Tooltip("Output gain applied after processing (dB).")]
        [Range(-24.0f, +6.0f)] private float _outputGainDb = 0.0f;

        public float CarrierFreqHz => _carrierFreqHz;
        public Waveform CarrierWave => _carrierWave;
        public float LfoRateHz => _lfoRateHz;
        public float LfoDepth => _lfoDepth;
        public float PreGainDb => _preGainDb;
        public float OutputGainDb => _outputGainDb;

        public override IRuntimeParams CreateRuntimeParams()
        {
            return new RingModRuntimeParams
            {
                InternalWet = InternalWet,
                CarrierFreqHz = Mathf.Max(0.1f, _carrierFreqHz),
                LfoRateHz = Mathf.Max(0.0f, _lfoRateHz),
                LfoDepth = Mathf.Clamp01(_lfoDepth),
                CarrierWave = _carrierWave,
                PreGainDb = _preGainDb,
                OutputGainDb = _outputGainDb
            };
        }
    }
}