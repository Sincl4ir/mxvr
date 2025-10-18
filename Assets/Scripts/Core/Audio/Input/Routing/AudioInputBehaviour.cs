using UnityEngine;

namespace Pampero.SpectralAudio.InputRouting
{
    /// <summary>
    /// Base class for any audio input provider component in Unity.
    /// Lets us serialize a concrete type (MonoBehaviour) that implements IAudioInput.
    /// </summary>
    public abstract class AudioInputBehaviour : MonoBehaviour, IAudioInput
    {
        /// <summary>Whether this input is currently providing meaningful audio.</summary>
        public abstract bool IsActive { get; }

        /// <summary>Fill dst with 'frames' samples (interleaved) at 'channels'.</summary>
        public abstract void Read(float[] dst, int frames, int channels);
    }
}