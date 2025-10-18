using Pampero.Editor;
using Pampero.SpectralAudio.InputRouting;
using System;
using UnityEngine;

namespace Pampero.SpectralAudio
{
    /// <summary>
    /// Central audio engine that pulls input blocks and runs them through the effect chain.
    /// Attach this to a GameObject along with a provider (e.g., ClipInputProvider).
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class AudioEngine : MonoBehaviour
    {
        [Header("Assets")]
        [SerializeField] private EffectChainAsset _effectChain;
        [SerializeField] private SessionProfileSO _sessionProfile;

        [Header("Input")]
        [SerializeField] private AudioInputBehaviour _inputProvider;

        [Header("Mix")]
        [SerializeField, Range(0f, 1f)]
        private float _globalDryWet = 1f;

        private AudioSource _audioSource;
        private EffectChainRuntime _runtime;
        private int _sampleRate;
        private int _channels;

        private float[] _inputBuffer;
        private float[] _fxBuffer;

        public float GlobalDryWet
        {
            get { return _globalDryWet; }
            set { _globalDryWet = Mathf.Clamp01(value); }
        }

        private void Awake()
        {
            if (!TryGetComponent<AudioSource>(out _audioSource))
            {
                Debug.Log("Could not get Audio Source component");
                return;
            }

            Initialize();
        }

        private void Initialize()
        {
            _runtime = new EffectChainRuntime();
            _sampleRate = AudioSettings.outputSampleRate;
            _channels = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2;

            if (_effectChain != null)
            {
                _runtime.Build(_effectChain, _sessionProfile, _sampleRate, _channels);
            }
        }

        private void OnAudioFilterRead(float[] data, int channels)
        {
            int frames = data.Length / channels;
            EnsureBuffers(data.Length);

            if (_inputProvider != null && _inputProvider.IsActive)
            {
                _inputProvider.Read(_inputBuffer, frames, channels);
            }
            else
            {
                System.Array.Clear(_inputBuffer, 0, _inputBuffer.Length);
            }

            _runtime.EnsureBuffers(data.Length);
            _runtime.Process(_inputBuffer, _fxBuffer, frames, channels);

            for (int i = 0; i < data.Length; i++)
            {
                data[i] = _inputBuffer[i] * (1f - _globalDryWet) + _fxBuffer[i] * _globalDryWet;
            }
        }

        private void EnsureBuffers(int sampleCount)
        {
            if (_inputBuffer == null || _inputBuffer.Length != sampleCount)
            {
                _inputBuffer = new float[sampleCount];
                _fxBuffer = new float[sampleCount];
            }
        }

        private void BuildChain()
        {
            if (_runtime == null) { return; }
            _runtime.Build(_effectChain, _sessionProfile, _sampleRate, _channels);
        }

        private void ApplyParamsFromAssets()
        {
            if (_effectChain == null || _runtime == null)
            {
                return;
            }

            _runtime.ReApplyParamsFromAssets();
        }

        #region Buttons

        //[MethodButton("Play Clip", showInEditMode: false, showInPlayMode: true)]
        //private void PlayClip()
        //{
        //    ApplyParamsFromAssets();

        //    if (_clipInputProvider != null)
        //    {
        //        _clipInputProvider.Play();

        //        if (!_audioSource.isPlaying)
        //        {
        //            _audioSource.Play();
        //        }
        //    }
        //}

        //[MethodButton("Stop", showInEditMode: false, showInPlayMode: true)]
        //private void Stop()
        //{
        //    // Detener salida (evita que Unity siga pidiendo bloques)
        //    if (_audioSource != null && _audioSource.isPlaying)
        //    {
        //        _audioSource.Stop();
        //    }

        //    // Vaciar colas en todos los efectos (corta tails)
        //    if (_runtime != null)
        //    {
        //        _runtime.ResetState();
        //    }

        //    // Por prolijidad, blanquear buffers del próximo callback
        //    if (_inputBuffer != null)
        //    {
        //        System.Array.Clear(_inputBuffer, 0, _inputBuffer.Length);
        //    }
        //    if (_fxBuffer != null)
        //    {
        //        System.Array.Clear(_fxBuffer, 0, _fxBuffer.Length);
        //    }
        //}

        [MethodButton("Rebuild Chain", showInEditMode: false, showInPlayMode: true)]
        private void RebuildChain()
        {
            BuildChain();
        }
        #endregion
    }
}