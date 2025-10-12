using Pampero.SpectralAudio.Capture;
using UnityEngine;

namespace Pampero.SpectralAudio.InputRouting
{
    /// <summary>
    /// Puente entre CaptureController y AudioInputRouter.
    /// Escucha eventos (gate open/close, bursts) y enrutra según InputRoutingConfigSO.
    /// </summary>
    public sealed class CaptureToInputBridge : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private CaptureController _capture;
        [SerializeField] private AudioInputRouter _router;
        [SerializeField] private InputRoutingConfigSO _routing;

        private void Awake()
        {
            if (_capture == null) { _capture = FindObjectOfType<CaptureController>(); }
            if (_router == null) { _router = FindObjectOfType<AudioInputRouter>(); }
        }

        private void OnEnable()
        {
            if (_capture != null)
            {
                _capture.OnStreamGateOpen += HandleStreamOpen;
                _capture.OnStreamGateClose += HandleStreamClose;
                _capture.OnBurst += HandleBurst; // aún no lo usamos (slice provider futuro)
            }
        }

        private void OnDisable()
        {
            if (_capture != null)
            {
                _capture.OnStreamGateOpen -= HandleStreamOpen;
                _capture.OnStreamGateClose -= HandleStreamClose;
                _capture.OnBurst -= HandleBurst;
            }
        }

        private void Start()
        {
            // En el arranque, cae al default.
            if (_router != null && _routing != null)
            {
                if (!string.IsNullOrEmpty(_routing.DefaultKey)) { _router.SetActiveByKey(_routing.DefaultKey); }
            }
        }

        private void HandleStreamOpen()
        {
            if (_router == null || _routing == null) { return; }
            if (_routing.LiveOverridesDefault)
            {
                if (!string.IsNullOrEmpty(_routing.LiveKey)) { _router.SetActiveByKey(_routing.LiveKey); }
            }
        }

        private void HandleStreamClose()
        {
            if (_router == null || _routing == null) { return; }
            // Si hubiera slices en cola, acá podríamos chequear y activar sliceQueueKey.
            // Por ahora, simple fallback al default.
            if (!string.IsNullOrEmpty(_routing.DefaultKey)) { _router.SetActiveByKey(_routing.DefaultKey); }
        }

        private void HandleBurst(AudioSlice slice)
        {
            // Placeholder para el futuro SliceQueueInputProvider:
            // - Encolar slice y, si la config lo pide, activar _routing.SliceQueueKey.
            // Por ahora, no hacemos nada para mantener el MVP en live/default.
        }
    }
}
