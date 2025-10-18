using System;
using UnityEngine;

namespace Pampero.SpectralAudio.Capture
{
    /// <summary>
    /// RingBuffer interleaved (mono/stereo). Un writer, un reader.
    /// </summary>
    public sealed class RingBuffer
    {
        private float[] _data;
        private int _frames;
        private int _channels;
        private int _writeHead; // en frames

        public int FramesCapacity => _frames;
        public int Channels => _channels;

        public RingBuffer(int framesCapacity, int channels)
        {
            _frames = Mathf.Max(1, framesCapacity);
            _channels = Mathf.Clamp(channels, 1, 2);
            _data = new float[_frames * _channels];
            _writeHead = 0;
        }

        public void Clear()
        {
            Array.Clear(_data, 0, _data.Length);
            _writeHead = 0;
        }

        /// <summary>Escribe frames interleaved; sobrescribe lo más viejo.</summary>
        public void Write(float[] srcInterleaved, int frames, int channels)
        {
            if (channels != _channels) { Debug.LogWarning("[RingBuffer] Channel mismatch on Write."); }
            int samples = frames * _channels;

            int frame = 0;
            while (frame < frames)
            {
                int framesToEnd = _frames - _writeHead;
                int blockFrames = Mathf.Min(framesToEnd, frames - frame);
                int dstOffset = _writeHead * _channels;
                int srcOffset = frame * _channels;
                Array.Copy(srcInterleaved, srcOffset, _data, dstOffset, blockFrames * _channels);

                _writeHead += blockFrames;
                if (_writeHead >= _frames) { _writeHead = 0; }
                frame += blockFrames;
            }
        }

        /// <summary>Lee los últimos 'frames' en dst. Si piden más que el buffer, se devuelve lo que hay (silencio implícito).</summary>
        public void ReadLatest(float[] dstInterleaved, int frames)
        {
            int framesToRead = Mathf.Min(frames, _frames);
            int start = _writeHead - framesToRead;
            if (start < 0) { start += _frames; }

            int written = 0;
            while (written < framesToRead)
            {
                int framesToEnd = _frames - start;
                int blockFrames = Mathf.Min(framesToEnd, framesToRead - written);
                int srcOffset = start * _channels;
                int dstOffset = written * _channels;
                Array.Copy(_data, srcOffset, dstInterleaved, dstOffset, blockFrames * _channels);

                written += blockFrames;
                start += blockFrames;
                if (start >= _frames) { start = 0; }
            }
        }

        /// <summary>Crea un slice copiando del pasado reciente (con preRoll y longitud en ms).</summary>
        public AudioSlice CreateSliceMs(int sampleRate, int preRollMs, int lengthMs)
        {
            int preFrames = Mathf.Max(0, (int)(preRollMs * 0.001f * sampleRate));
            int totalFrames = Mathf.Max(1, (int)(lengthMs * 0.001f * sampleRate));

            int start = _writeHead - totalFrames;
            if (start < 0) { start += _frames; }

            // incluir pre-roll adicional (si hay espacio)
            start -= preFrames;
            if (start < 0) { start += _frames; }
            totalFrames = Mathf.Min(totalFrames + preFrames, _frames);

            float[] copy = new float[totalFrames * _channels];

            int written = 0;
            int cur = start;
            while (written < totalFrames)
            {
                int framesToEnd = _frames - cur;
                int blockFrames = Mathf.Min(framesToEnd, totalFrames - written);
                Array.Copy(_data, cur * _channels, copy, written * _channels, blockFrames * _channels);
                written += blockFrames;
                cur += blockFrames;
                if (cur >= _frames) { cur = 0; }
            }

            return new AudioSlice(copy, totalFrames, _channels, sampleRate);
        }
    }
}