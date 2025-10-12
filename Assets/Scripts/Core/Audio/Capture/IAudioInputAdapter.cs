namespace Pampero.SpectralAudio.Capture
{
    public interface IAudioInputAdapter
    {
        bool StartAdapter(InputAdapterContext context);
        void StopAdapter();
        bool IsActive { get; }
        int SampleRate { get; }
        int Channels { get; }
    }

    public sealed class InputAdapterContext
    {
        public RingBuffer Buffer { get; }
        public int DesiredSampleRate { get; }
        public int Channels { get; }
        public int BlockSize { get; }
        public string DeviceName { get; }

        public InputAdapterContext(RingBuffer buffer, int desiredSampleRate, int channels, int blockSize, string deviceName)
        {
            Buffer = buffer;
            DesiredSampleRate = desiredSampleRate;
            Channels = channels;
            BlockSize = blockSize;
            DeviceName = deviceName;
        }
    }
}