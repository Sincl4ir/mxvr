using System;
using UnityEngine;

namespace Pampero.SpectralAudio
{
    [System.Serializable]
    public sealed class PitchDelayVoice
    {
        [SerializeField] private bool _enabled = true;
        [SerializeField, Range(-24, 24)] private int _semitones = 0;
        [SerializeField, Range(20f, 2000f)] private float _delayMs = 350f;
        [SerializeField, Range(0f, 0.95f)] private float _feedback = 0.35f;
        [SerializeField, Range(0f, 1f)] private float _level = 0.8f;
        [SerializeField, Range(-1f, 1f)] private float _pan = 0f;

        public bool Enabled => _enabled;
        public int Semitones => _semitones;
        public float DelayMs => _delayMs;
        public float Feedback => _feedback;
        public float Level => _level;
        public float Pan => _pan;
    }

    public sealed class PitchDelayRuntimeParams : IRuntimeParams
    {
        public float InternalWet;
        public float PreGainDb;
        public float OutputGainDb;
        public float MaxDelaySeconds;

        public PitchDelayVoice[] Voices; // length <= 3 esperado
    }

    [CreateAssetMenu(menuName = "SpectralAudio/Effects/Pitch Delay Params", fileName = "PitchDelayParams")]
    public sealed class PitchDelayParamsSO : EffectParamsSO
    {
        [Header("Gain")]
        [SerializeField, Range(-24f, 12f)] private float _preGainDb = 0f;
        [SerializeField, Range(-24f, 6f)] private float _outputGainDb = 0f;

        [Header("Buffer")]
        [SerializeField, Range(0.5f, 8f)]
        [Tooltip("Tamaño máximo de cola (segundos) para cada voz.")]
        private float _maxDelaySeconds = 3f;

        [Header("Voices (up to 3)")]
        [SerializeField] private PitchDelayVoice _voiceA = new PitchDelayVoice();
        [SerializeField] private PitchDelayVoice _voiceB = new PitchDelayVoice();
        [SerializeField] private PitchDelayVoice _voiceC = new PitchDelayVoice();

        public float PreGainDb => _preGainDb;
        public float OutputGainDb => _outputGainDb;
        public float MaxDelaySeconds => _maxDelaySeconds;

        public override IRuntimeParams CreateRuntimeParams()
        {
            // Construir array filtrando voces nulas (por si querés desactivar todas menos una)
            var list = new System.Collections.Generic.List<PitchDelayVoice>(3);
            if (_voiceA != null) { list.Add(_voiceA); }
            if (_voiceB != null) { list.Add(_voiceB); }
            if (_voiceC != null) { list.Add(_voiceC); }

            return new PitchDelayRuntimeParams
            {
                InternalWet = InternalWet,
                PreGainDb = _preGainDb,
                OutputGainDb = _outputGainDb,
                MaxDelaySeconds = Mathf.Clamp(_maxDelaySeconds, 0.5f, 8f),
                Voices = list.ToArray()
            };
        }
    }
}