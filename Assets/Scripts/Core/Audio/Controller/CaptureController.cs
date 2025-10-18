using Pampero.Editor;
using System;
using UnityEngine;

namespace Pampero.SpectralAudio.Capture
{
    /// <summary>
    /// Orquesta InputAdapter → RingBuffer → Analyzer → Policy. Expone eventos.
    /// </summary>
    public sealed class CaptureController : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private CaptureConfigSO _config;
        [Header("Adapter (PC Mic)")]
        [SerializeField] private MicInputAdapter _micAdapter; // simple por ahora

        // Estado
        private RingBuffer _buffer;
        private IAudioAnalyzer _analyzer;
        private ICapturePolicy _policy;
        private int _currentPolicyIndex;
        private bool _isRunning;
        private bool _isStreamGateOpen;

        // Eventos públicos (suscribite desde tu app/engine/UI)
        public event Action OnStreamGateOpen;
        public event Action OnStreamGateClose;
        public event Action<AudioSlice> OnBurst;

        public RingBuffer Buffer => _buffer;
        public int SampleRate => _config != null ? _config.DesiredSampleRate : 48000;
        public int Channels => _config != null ? _config.Channels : 1;
        public bool IsStreamGateOpen => _isStreamGateOpen;


        [MethodButton("Initialize", false, true)]
        public void Initialize()
        {
            if (_config == null)
            {
                Debug.LogError("[CaptureController] Missing CaptureConfigSO."); return;
            }

            int framesCapacity = Mathf.CeilToInt(_config.RingBufferSeconds * _config.DesiredSampleRate);
            _buffer = new RingBuffer(framesCapacity, _config.Channels);

            var analyzerCfg = _config.AnalyzerConfig;
            if (analyzerCfg == null)
            {
                Debug.LogError("[CaptureController] Missing AnalyzerConfigSO."); return;
            }

            _analyzer = new LevelAnalyzer(_config.DesiredSampleRate, _config.Channels, analyzerCfg);

            if (_micAdapter == null)
            {
                _micAdapter = gameObject.GetComponent<MicInputAdapter>();
                if (_micAdapter == null) { _micAdapter = gameObject.AddComponent<MicInputAdapter>(); }
            }

            _currentPolicyIndex = Mathf.Clamp(_config.InitialPolicyIndex, 0, Mathf.Max(0, _config.Policies.Count - 1));
            BuildAndActivatePolicy(_currentPolicyIndex);
        }

        [MethodButton("StartCapture", false , true)]
        public void StartCapture()
        {
            if (_isRunning) { return; }
            var ctx = new InputAdapterContext(_buffer, _config.DesiredSampleRate, _config.Channels, _config.BlockSize, _config.DeviceName);
            if (!_micAdapter.StartAdapter(ctx)) { return; }
            _isRunning = true;
            enabled = true;
        }

        [MethodButton("StopCapture", false, true)]
        public void StopCapture()
        {
            if (!_isRunning) { return; }
            _micAdapter.StopAdapter();
            _policy?.Deactivate();
            _isRunning = false;
            enabled = false;
        }

        public void SetPolicy(CapturePolicyKind kind)
        {
            int idx = IndexOf(kind);
            if (idx < 0) { Debug.LogWarning($"[CaptureController] Policy {kind} not found in config."); return; }
            if (idx == _currentPolicyIndex) { return; }
            BuildAndActivatePolicy(idx);
        }

        public void NextPolicy()
        {
            if (_config.Policies.Count == 0) { return; }
            int next = (_currentPolicyIndex + 1) % _config.Policies.Count;
            BuildAndActivatePolicy(next);
        }

        public void PrevPolicy()
        {
            if (_config.Policies.Count == 0) { return; }
            int prev = (_currentPolicyIndex - 1 + _config.Policies.Count) % _config.Policies.Count;
            BuildAndActivatePolicy(prev);
        }

        private void Update()
        {
            if (!_isRunning) { return; }

            // Alimentar analyzer con la última ventana (blockSize)
            int frames = _config.BlockSize;
            float[] temp = new float[frames * _config.Channels];
            _buffer.ReadLatest(temp, frames);
            _analyzer.ProcessBlock(temp, frames, _config.Channels);

            _policy?.OnUpdate();
        }

        private void BuildAndActivatePolicy(int index)
        {
            _policy?.Deactivate();
            if (index < 0 || index >= _config.Policies.Count) { return; }
            _currentPolicyIndex = index;

            var entry = _config.Policies[index];
            _policy = CreatePolicy(entry.Kind);

            var ctx = new CapturePolicyContext(
                _buffer,
                _analyzer,
                _config.DesiredSampleRate,
                _config.Channels,
                // Callbacks: además de disparar eventos, actualizamos flag interno
                () => { _isStreamGateOpen = true; OnStreamGateOpen?.Invoke(); },
                () => { _isStreamGateOpen = false; OnStreamGateClose?.Invoke(); },
                (slice) => { OnBurst?.Invoke(slice); }
            );

            _policy?.Activate(ctx, entry.Params);
        }

        private int IndexOf(CapturePolicyKind kind)
        {
            for (int i = 0; i < _config.Policies.Count; i++)
            {
                if (_config.Policies[i] != null && _config.Policies[i].Kind == kind) { return i; }
            }
            return -1;
        }

        private static ICapturePolicy CreatePolicy(CapturePolicyKind kind)
        {
            switch (kind)
            {
                case CapturePolicyKind.Streaming: { return new StreamingPolicy(); }
                default: { Debug.LogError($"[CaptureController] Unsupported policy kind: {kind}"); return null; }
            }
        }
    }
}