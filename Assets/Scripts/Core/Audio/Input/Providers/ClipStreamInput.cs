using UnityEngine;

namespace Pampero.SpectralAudio
{
    /// <summary>
    /// Runtime AudioClip reader (no MonoBehaviour). Loops or stops at end.
    /// </summary>
    public sealed class ClipStreamInput : IAudioInput
    {
        private readonly AudioClip _clip;
        private readonly bool _loop;
        private int _position; // in samples (per-channel frames, not interleaved)
        private bool _isPlaying;

        public ClipStreamInput() { }
        public ClipStreamInput(AudioClip clip, bool loop)
        {
            _clip = clip;
            _loop = loop;
            _position = 0;
            _isPlaying = _clip != null;
        }

        public bool IsActive
        {
            get
            {
                if (_clip == null) { return false; }
                return _isPlaying;
            }
        }

        public void Read(float[] dst, int frames, int channels)
        {
            if (_clip == null || !_isPlaying)
            {
                System.Array.Clear(dst, 0, dst.Length);
                return;
            }

            int clipCh = _clip.channels;
            int clipFrames = _clip.samples;

            int framesRemaining = frames;
            int dstWriteFrame = 0;

            while (framesRemaining > 0 && _isPlaying)
            {
                int framesToEnd = clipFrames - _position;
                int blockFrames = Mathf.Min(framesRemaining, framesToEnd);
                if (blockFrames <= 0)
                {
                    if (_loop)
                    {
                        _position = 0;
                        continue;
                    }
                    else
                    {
                        _isPlaying = false;
                        // Rellenar resto con silencio
                        int remainingSamples = framesRemaining * channels;
                        System.Array.Clear(dst, dstWriteFrame * channels, remainingSamples);
                        return;
                    }
                }

                // Leer del clip este bloque
                float[] temp = new float[blockFrames * clipCh];
                _clip.GetData(temp, _position);

                // Copiar/convertir canales al dst
                if (clipCh == channels)
                {
                    System.Array.Copy(temp, 0, dst, dstWriteFrame * channels, temp.Length);
                }
                else if (clipCh == 1 && channels == 2)
                {
                    for (int n = 0; n < blockFrames; n++)
                    {
                        float s = temp[n];
                        int idx = (dstWriteFrame + n) * 2;
                        dst[idx] = s;
                        dst[idx + 1] = s;
                    }
                }
                else if (clipCh == 2 && channels == 1)
                {
                    for (int n = 0; n < blockFrames; n++)
                    {
                        float l = temp[n * 2];
                        float r = temp[n * 2 + 1];
                        dst[dstWriteFrame + n] = 0.5f * (l + r);
                    }
                }
                else
                {
                    // Otros casos de canales no contemplados por simplicidad
                    int count = blockFrames * channels;
                    System.Array.Clear(dst, dstWriteFrame * channels, count);
                }

                _position += blockFrames;
                dstWriteFrame += blockFrames;
                framesRemaining -= blockFrames;

                if (_position >= clipFrames)
                {
                    if (_loop) { _position = 0; } else { _isPlaying = false; }
                }
            }

            // Si sobró algo por escribir (porque el clip terminó), ya lo rellenamos con silencio arriba.
        }
    }
}