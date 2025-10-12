using UnityEngine;

namespace Pampero.SpectralAudio
{
    /// <summary>
    /// Simple AudioClip-based input provider for Editor testing.
    /// Loops the clip and adapts channel count (mono→stereo duplication).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ClipInputProvider : MonoBehaviour, IAudioInput
    {
        [SerializeField] private AudioClip _clip;
        [SerializeField] private bool _loop = true;

        private float[] _samples;     // Interleaved source data
        private int _cursor;          // Sample index
        private int _clipChannels;
        private bool _active;

        public bool IsActive => _active && _samples != null && _samples.Length > 0;

        private void Awake()
        {
            if (_clip == null) { return; }

            _clipChannels = _clip.channels;
            _samples = new float[_clip.samples * _clip.channels];
            _clip.GetData(_samples, 0);
            _cursor = 0;
            _active = false;
        }

        public void Play()
        {
            if (_samples == null || _samples.Length == 0) { return; }

            _cursor = 0;
            _active = true;
        }

        public void Stop() => _active = false;

        public void Read(float[] outputInterleaved, int frames, int channels)
        {
            if (!IsActive)
            {
                System.Array.Clear(outputInterleaved, 0, outputInterleaved.Length);
                return;
            }

            int total = frames * channels;
            int remaining = total;
            int dst = 0;

            while (remaining > 0)
            {
                int available = _samples.Length - _cursor;
                if (available <= 0)
                {
                    if (_loop)
                    {
                        _cursor = 0;
                        available = _samples.Length;
                    }
                    else
                    {
                        _active = false;
                        System.Array.Clear(outputInterleaved, dst, remaining);
                        return;
                    }
                }

                // Copy in the requested channel configuration
                int srcFramesAvailable = available / _clipChannels;
                int framesToCopy = Mathf.Min(srcFramesAvailable, remaining / channels);

                // Per-frame copy with basic channel adaptation
                for (int n = 0; n < framesToCopy; n++)
                {
                    if (_clipChannels == channels)
                    {
                        // Same channel count: copy directly
                        for (int ch = 0; ch < channels; ch++)
                        {
                            outputInterleaved[dst + ch] = _samples[_cursor + ch];
                        }
                    }
                    else if (_clipChannels == 1 && channels == 2)
                    {
                        // Mono source → duplicate to stereo
                        float m = _samples[_cursor];
                        outputInterleaved[dst] = m;
                        outputInterleaved[dst + 1] = m;
                    }
                    else
                    {
                        // Fallback: downmix first two channels to mono, then duplicate
                        float sum = 0f;
                        int chCount = Mathf.Min(_clipChannels, 2);
                        for (int ch = 0; ch < chCount; ch++)
                            sum += _samples[_cursor + ch];
                        float mono = sum / chCount;

                        for (int ch = 0; ch < channels; ch++)
                            outputInterleaved[dst + ch] = mono;
                    }

                    _cursor += _clipChannels;
                    dst += channels;
                }

                remaining -= framesToCopy * channels;
            }
        }
    }
}