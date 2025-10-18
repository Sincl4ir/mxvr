using UnityEngine;

namespace Pampero.SpectralAudio.InputRouting
{
    [CreateAssetMenu(menuName = "SpectralAudio/Capture/Input Routing Config", fileName = "InputRoutingConfig")]
    public sealed class InputRoutingConfigSO : ScriptableObject
    {
        [Header("Provider Keys (must exist in AudioInputRouter)")]
        [SerializeField] private string _defaultKey = "clip";   // fallback cuando nada está activo
        [SerializeField] private string _liveKey = "live";      // live stream desde CaptureController
        [SerializeField] private string _sliceQueueKey = "slice"; // futura cola de slices

        [Header("Rules")]
        [SerializeField, Tooltip("Si el stream live está abierto, usar Live por sobre el default.")]
        private bool _liveOverridesDefault = true;

        public string DefaultKey => _defaultKey;
        public string LiveKey => _liveKey;
        public string SliceQueueKey => _sliceQueueKey;
        public bool LiveOverridesDefault => _liveOverridesDefault;
    }
}
