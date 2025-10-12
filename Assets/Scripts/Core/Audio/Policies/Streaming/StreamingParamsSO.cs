using UnityEngine;

namespace Pampero.SpectralAudio.Capture
{
    [CreateAssetMenu(menuName = "SpectralAudio/Capture/Policies/Streaming Params", fileName = "StreamingParams")]
    public sealed class StreamingParamsSO : PolicyParamsSO
    {
        [SerializeField, Range(0f, 500f)] private float _openHoldMs = 120f;
        [SerializeField, Range(0f, 500f)] private float _closeHoldMs = 200f;

        public float OpenHoldMs => _openHoldMs;
        public float CloseHoldMs => _closeHoldMs;
    }
}