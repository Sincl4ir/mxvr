using UnityEngine;
using Pampero.SpectralAudio.InputRouting;

namespace Pampero.SpectralAudio
{
    /// <summary>
    /// Simple AudioClip provider. Loops a clip and feeds the engine.
    /// </summary>
    public sealed class ClipInputProvider : AudioInputBehaviour
    {
        [SerializeField] private AudioClip _clip;
        [SerializeField] private bool _loop = true;

        private int _position;
        private bool _isPlaying;

        public override bool IsActive => _isPlaying && _clip != null;

        private void OnEnable()
        {
            // Start playback automatically if clip is set
            if (_clip != null)
            {
                _position = 0;
                _isPlaying = true;
            }
        }

        public override void Read(float[] dst, int frames, int channels)
        {
            if (_clip == null || !_isPlaying)
            {
                System.Array.Clear(dst, 0, dst.Length);
                return;
            }

            int clipChannels = _clip.channels;
            float[] temp = new float[frames * clipChannels];

            _clip.GetData(temp, _position);

            // Copy or convert channels
            if (clipChannels == channels)
            {
                System.Array.Copy(temp, dst, temp.Length);
            }
            else if (clipChannels == 1 && channels == 2)
            {
                for (int n = 0; n < frames; n++)
                {
                    float s = temp[n];
                    int idx = n * 2;
                    dst[idx] = s;
                    dst[idx + 1] = s;
                }
            }
            else if (clipChannels == 2 && channels == 1)
            {
                for (int n = 0; n < frames; n++)
                {
                    float l = temp[n * 2];
                    float r = temp[n * 2 + 1];
                    dst[n] = 0.5f * (l + r);
                }
            }

            // advance position
            _position += frames;
            if (_position >= _clip.samples)
            {
                if (_loop)
                {
                    _position %= _clip.samples;
                }
                else
                {
                    _isPlaying = false;
                }
            }
        }
    }
}