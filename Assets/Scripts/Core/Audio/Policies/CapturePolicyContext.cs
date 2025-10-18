namespace Pampero.SpectralAudio.Capture
{
    public sealed class CapturePolicyContext
    {
        public RingBuffer Buffer { get; }
        public IAudioAnalyzer Analyzer { get; }
        public int SampleRate { get; }
        public int Channels { get; }

        // Callbacks hacia controller:
        public System.Action OnStreamGateOpen { get; }
        public System.Action OnStreamGateClose { get; }
        public System.Action<AudioSlice> OnBurst { get; }

        public CapturePolicyContext(RingBuffer buffer, IAudioAnalyzer analyzer, int sampleRate, int channels,
            System.Action onStreamGateOpen, System.Action onStreamGateClose, System.Action<AudioSlice> onBurst)
        {
            Buffer = buffer;
            Analyzer = analyzer;
            SampleRate = sampleRate;
            Channels = channels;
            OnStreamGateOpen = onStreamGateOpen;
            OnStreamGateClose = onStreamGateClose;
            OnBurst = onBurst;
        }
    }
}