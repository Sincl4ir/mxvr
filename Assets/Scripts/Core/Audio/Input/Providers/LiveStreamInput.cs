using Pampero.SpectralAudio.Capture;

namespace Pampero.SpectralAudio
{
    /// <summary>
    /// Live mic stream provider (plain class). Reads from CaptureController ring buffer.
    /// </summary>
    public sealed class LiveStreamInput : IAudioInput
    {
        private readonly CaptureController _capture;

        public LiveStreamInput(CaptureController capture)
        {
            _capture = capture;
        }

        public bool IsActive
        {
            get
            {
                if (_capture == null) { return false; }
                return _capture.IsStreamGateOpen;
            }
        }

        public void Read(float[] dst, int frames, int channels)
        {
            if (_capture == null || _capture.Buffer == null)
            {
                System.Array.Clear(dst, 0, dst.Length);
                return;
            }

            var buffer = _capture.Buffer;
            int srcCh = _capture.Channels;

            float[] temp = new float[frames * srcCh];
            buffer.ReadLatest(temp, frames);

            if (srcCh == channels)
            {
                System.Array.Copy(temp, dst, temp.Length);
                return;
            }

            if (srcCh == 1 && channels == 2)
            {
                for (int n = 0; n < frames; n++)
                {
                    float s = temp[n];
                    int idx = n * 2;
                    dst[idx] = s;
                    dst[idx + 1] = s;
                }
                return;
            }

            if (srcCh == 2 && channels == 1)
            {
                for (int n = 0; n < frames; n++)
                {
                    float l = temp[n * 2];
                    float r = temp[n * 2 + 1];
                    dst[n] = 0.5f * (l + r);
                }
                return;
            }

            System.Array.Clear(dst, 0, dst.Length);
        }
    }
}