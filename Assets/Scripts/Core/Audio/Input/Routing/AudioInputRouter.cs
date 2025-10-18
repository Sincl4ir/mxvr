using Pampero.Editor;
using Pampero.SpectralAudio.Capture;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Pampero.SpectralAudio.InputRouting
{
    public enum AudioInputProviderKind
    {
        LiveStream,
        Clip
    }

    /// <summary>
    /// Router that itself is an audio input provider.
    /// AudioEngine sees only this component; it delegates to the active provider.
    /// </summary>
    public sealed class AudioInputRouter : AudioInputBehaviour
    {
        [Header("Provider Selection")]
        [SerializeField] private AudioInputProviderKind _providerKind = AudioInputProviderKind.LiveStream;

        [SerializeField] private CaptureController _capture;

        private IAudioInput _active;

        public override bool IsActive
        {
            get
            {
                var p = Volatile.Read(ref _active);
                if (p == null) { return false; }
                return p.IsActive;
            }
        }

        private void Awake()
        {
            BuildActiveProvider();
        }

        private void OnValidate()
        {
            // En editor, que no rompa por nulls, pero no reconstruimos en cada cambio para evitar allocs.
            // Podés tocar este botón a mano para aplicar cambios en Play:
            // "Apply Provider (Rebuild)" de abajo.
        }

        public override void Read(float[] dst, int frames, int channels)
        {
            var p = Volatile.Read(ref _active);
            if (p == null || !p.IsActive)
            {
                System.Array.Clear(dst, 0, dst.Length);
                return;
            }

            p.Read(dst, frames, channels);
        }

        private void BuildActiveProvider()
        {
            var created = AudioInputFactory.Create(_providerKind, _capture);
            Volatile.Write(ref _active, created);
        }

        [MethodButton("Apply Provider (Rebuild)", showInEditMode: true, showInPlayMode: true)]
        private void ApplyProviderNow()
        {
            BuildActiveProvider();
            Debug.Log($"[AudioInputRouter] Provider built: {_providerKind}");
        }
    }
}