namespace Pampero.SpectralAudio.Capture
{
    public interface IAudioAnalyzer
    {
        void ProcessBlock(float[] interleaved, int frames, int channels);
        float LevelRms { get; }
        float LevelPeak { get; }
        bool IsActiveVoice { get; }
    }
}