using UnityEngine;

namespace Pampero.SpectralAudio.Capture
{
    /// <summary>
    /// PC mic adapter usando Unity Microphone API.
    /// Pull: en Update() copia bloques nuevos al RingBuffer.
    /// </summary>
    public sealed class MicInputAdapter : MonoBehaviour, IAudioInputAdapter
    {
        [Tooltip("Leave empty to auto-pick the first available mic. Otherwise, type the exact device name from Microphone.devices.")]
        [SerializeField] private string _deviceName = string.Empty;

        private RingBuffer _buffer;
        private AudioClip _clip;
        private int _sampleRate;
        private int _channels;
        private int _lastReadPosition;
        private bool _isActive;

        public bool IsActive => _isActive;
        public int SampleRate => _sampleRate;
        public int Channels => _channels;

        public bool StartAdapter(InputAdapterContext context)
        {
            _buffer = context.Buffer;
            _channels = Mathf.Max(1, context.Channels);
            _sampleRate = Mathf.Max(8000, context.DesiredSampleRate);

            var device = string.IsNullOrEmpty(_deviceName) ? context.DeviceName : _deviceName;
            if (string.IsNullOrEmpty(device))
            {
                if (Microphone.devices.Length > 0) { device = Microphone.devices[0]; } else { Debug.LogError("[MicInputAdapter] No microphone devices found."); return false; }
            }

            Debug.Log($"[MIC INPUT ADAPTER] Using device: {device}");
            // 10 segundos de circular interno del Microphone; nosotros hacemos el RingBuffer externo aparte.
            _clip = Microphone.Start(device, true, 10, _sampleRate);
            if (_clip == null)
            {
                Debug.LogError($"[MicInputAdapter] Failed to start Microphone device '{device}'.");
                return false;
            }

            _lastReadPosition = 0;
            _isActive = true;
            enabled = true;
            return true;
        }

        public void StopAdapter()
        {
            if (!_isActive) { return; }
            _isActive = false;
            enabled = false;

            if (_clip != null)
            {
                for (int i = 0; i < Microphone.devices.Length; i++)
                {
                    // Parar todos por simplicidad (Unity no mapea clip->device directo)
                    Microphone.End(Microphone.devices[i]);
                }
                Destroy(_clip);
                _clip = null;
            }
        }

        private void Update()
        {
            if (!_isActive || _clip == null) { return; }

            int pos = Microphone.GetPosition(null);
            if (pos < 0) { return; }
            int samplesAvailable = pos - _lastReadPosition;
            if (samplesAvailable < 0) { samplesAvailable += _clip.samples; } // wrapped

            if (samplesAvailable == 0) { return; }

            // Leer en bloques razonables
            const int maxChunk = 2048;
            int remaining = samplesAvailable;
            while (remaining > 0)
            {
                int chunk = Mathf.Min(remaining, maxChunk);
                float[] temp = new float[chunk * _channels];
                _clip.GetData(temp, _lastReadPosition);
                _buffer.Write(temp, chunk, _channels);

                _lastReadPosition += chunk;
                if (_lastReadPosition >= _clip.samples) { _lastReadPosition -= _clip.samples; }
                remaining -= chunk;
            }
        }
    }
}