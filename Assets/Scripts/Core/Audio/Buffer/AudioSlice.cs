namespace Pampero.SpectralAudio.Capture
{
    public sealed class AudioSlice
    {
        public float[] Data { get; }
        public int Frames { get; }
        public int Channels { get; }
        public int SampleRate { get; }

        public AudioSlice(float[] data, int frames, int channels, int sampleRate)
        {
            Data = data;
            Frames = frames;
            Channels = channels;
            SampleRate = sampleRate;
        }
    }
}


