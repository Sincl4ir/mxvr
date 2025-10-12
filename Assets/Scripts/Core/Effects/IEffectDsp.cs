namespace Pampero.SpectralAudio
{
    /// <summary>
    /// Low-level DSP interface. Stateless w.r.t. editor; keeps only runtime state.
    /// </summary>
    public interface IEffectDsp
    {
        /// <summary>Initialize buffers and constants.</summary>
        void Init(int sampleRate, int channels, IRuntimeParams runtimeParams);

        /// <summary>Update mutable parameters (smoothing can be applied internally).</summary>
        void ApplyParams(IRuntimeParams runtimeParams);

        /// <summary>
        /// Process interleaved block in/out (frames * channels).
        /// Input and output buffers can be the same (in-place) if supported.
        /// </summary>
        void ProcessBlock(float[] inBuffer, float[] outBuffer, int frames, int channels);

        /// <summary>Clear internal state (delay lines, filters, indices, etc.).</summary>
        void ResetState();
    }
}