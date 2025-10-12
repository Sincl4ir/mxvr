namespace Pampero.SpectralAudio
{
    /// <summary>
    /// Provides interleaved audio blocks (frames * channels) to the engine.
    /// Implementations should be GC-friendly and avoid allocations in hot paths.
    /// </summary>
    public interface IAudioInput
    {
        /// <summary>
        /// Called by the engine to fill the provided buffer with audio input.
        /// </summary>
        /// <param name="outputInterleaved">Destination buffer (length = frames * channels).</param>
        /// <param name="frames">Number of frames requested.</param>
        /// <param name="channels">Number of channels requested (matches engine output).</param>
        void Read(float[] outputInterleaved, int frames, int channels);

        /// <summary>True if provider is currently playing/producing audio.</summary>
        bool IsActive { get; }
    }
}