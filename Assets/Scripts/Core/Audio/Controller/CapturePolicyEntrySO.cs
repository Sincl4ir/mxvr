using UnityEngine;

namespace Pampero.SpectralAudio.Capture
{
    [CreateAssetMenu(menuName = "SpectralAudio/Capture/Policy Entry", fileName = "CapturePolicyEntry")]
    public sealed class CapturePolicyEntrySO : ScriptableObject
    {
        [SerializeField] private CapturePolicyKind _kind = CapturePolicyKind.Streaming;
        [SerializeField] private PolicyParamsSO _params;

        public CapturePolicyKind Kind => _kind;
        public PolicyParamsSO Params => _params;
    }
}