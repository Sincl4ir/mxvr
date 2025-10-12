using UnityEngine;

namespace Pampero.SpectralAudio
{
    /// <summary>ScriptableObject defining Delay parameters (Editor).</summary>
    [CreateAssetMenu(menuName = "SpectralAudio/Effects/Delay Params", fileName = "DelayParams")]
    public sealed class DelayParamsSO : EffectParamsSO
    {
        [SerializeField, Range(5f, 2000f)]
        private float _delayMs = 300f;

        [SerializeField, Range(0f, 0.95f)]
        private float _feedback = 0.4f;

        [SerializeField, Range(0f, 1f)]
        private float _tone = 0.15f;

        public float DelayMs => _delayMs;
        public float Feedback => _feedback;
        public float Tone => _tone;

        public override IRuntimeParams CreateRuntimeParams()
        {
            return new DelayRuntimeParams
            {
                InternalWet = InternalWet,
                DelayMs = _delayMs,
                Feedback = _feedback,
                Tone = _tone
            };
        }
    }
}