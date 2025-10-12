using UnityEngine;

namespace Pampero.SpectralAudio.Capture
{
    /// <summary>
    /// Política de streaming reactivo: abre/cierra compuerta según Analyzer.IsActiveVoice.
    /// </summary>
    public sealed class StreamingPolicy : ICapturePolicy
    {
        private CapturePolicyContext _ctx;
        private StreamingParamsSO _params;
        private bool _gateOpen;
        private float _openTimer;
        private float _closeTimer;

        public void Activate(CapturePolicyContext context, PolicyParamsSO parameters)
        {
            _ctx = context;
            _params = parameters as StreamingParamsSO;
            _gateOpen = false;
            _openTimer = 0f;
            _closeTimer = 0f;
        }

        public void Deactivate()
        {
            if (_gateOpen) { _ctx.OnStreamGateClose?.Invoke(); }
            _gateOpen = false;
        }

        public void OnUpdate()
        {
            // timers en tiempo de juego; usan Time.deltaTime
            bool active = _ctx.Analyzer.IsActiveVoice;

            if (!_gateOpen)
            {
                if (active)
                {
                    _openTimer += Time.deltaTime * 1000f;
                    if (_openTimer >= _params.OpenHoldMs)
                    {
                        _gateOpen = true;
                        _ctx.OnStreamGateOpen?.Invoke();
                        _openTimer = 0f;
                        _closeTimer = 0f;
                    }
                }
                else
                {
                    _openTimer = 0f;
                }
            }
            else
            {
                if (!active)
                {
                    _closeTimer += Time.deltaTime * 1000f;
                    if (_closeTimer >= _params.CloseHoldMs)
                    {
                        _gateOpen = false;
                        _ctx.OnStreamGateClose?.Invoke();
                        _closeTimer = 0f;
                        _openTimer = 0f;
                    }
                }
                else
                {
                    _closeTimer = 0f;
                }
            }
        }

        public void OnAudioTick()
        {
            // No hace falta por ahora; el analyzer se alimenta antes.
        }
    }
}