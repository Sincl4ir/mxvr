using UnityEngine;

namespace Pampero.SpectralAudio.Capture
{
    public enum CapturePolicyKind
    {
        Streaming,
        // Burst,
        // Phrase,
        // LoopWindow,
    }

    public abstract class PolicyParamsSO : ScriptableObject
    {
    }
}