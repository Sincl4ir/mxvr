using Pampero.SpectralAudio.Capture;
using UnityEngine;

namespace Pampero.SpectralAudio.InputRouting
{
    public static class AudioInputFactory
    {
        public static IAudioInput Create(AudioInputProviderKind kind, CaptureController capture)
        {
            switch (kind)
            {
                case AudioInputProviderKind.LiveStream: { return new LiveStreamInput(capture); }
                case AudioInputProviderKind.Clip: { return new ClipStreamInput(); }
                default: { Debug.LogError($"[AudioInputFactory] Unsupported provider kind: {kind}"); return null; }
            }
        }
    }
}