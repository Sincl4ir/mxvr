namespace Pampero.SpectralAudio
{
    /// <summary>
    /// Safe fallback DSP that just copies input to output. Useful if factory fails.
    /// </summary>
    internal sealed class NoOpDsp : IEffectDsp
    {
        public void Init(int sampleRate, int channels, IRuntimeParams runtimeParams) { }

        public void ApplyParams(IRuntimeParams runtimeParams) { }

        public void ProcessBlock(float[] inBuffer, float[] outBuffer, int frames, int channels)
        {
            System.Array.Copy(inBuffer, outBuffer, frames * channels);
        }

        public void ResetState() { }
    }
}