using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Pampero.SpectralAudio.InputRouting
{
    /// <summary>
    /// Router that itself is an audio input provider.
    /// AudioEngine sees only this component; it delegates to the active provider.
    /// </summary>
    public sealed class AudioInputRouter : AudioInputBehaviour
    {
        [Serializable]
        private sealed class ProviderBinding
        {
            [SerializeField] private string _key;
            [SerializeField] private AudioInputBehaviour _component; // must inherit AudioInputBehaviour

            public string Key => _key;
            public AudioInputBehaviour Component => _component;
        }

        [Header("Providers")]
        [SerializeField] private List<ProviderBinding> _providers = new List<ProviderBinding>();

        [Header("Default")]
        [SerializeField] private string _defaultKey = string.Empty;

        private readonly Dictionary<string, AudioInputBehaviour> _map = new Dictionary<string, AudioInputBehaviour>(StringComparer.Ordinal);
        private AudioInputBehaviour _active; // atomic swap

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
            _map.Clear();
            for (int i = 0; i < _providers.Count; i++)
            {
                var b = _providers[i];
                if (b == null) { continue; }
                if (string.IsNullOrWhiteSpace(b.Key)) { continue; }
                if (b.Component == null) { continue; }

                if (_map.ContainsKey(b.Key))
                {
                    Debug.LogWarning($"[AudioInputRouter] Duplicate key '{b.Key}' ignored.");
                    continue;
                }

                _map.Add(b.Key, b.Component);
            }

            if (!string.IsNullOrEmpty(_defaultKey)) { SetActiveByKey(_defaultKey); }
        }

        public bool SetActiveByKey(string key)
        {
            if (string.IsNullOrEmpty(key)) { return SetActive(null); }
            if (!_map.TryGetValue(key, out var provider)) { Debug.LogWarning($"[AudioInputRouter] Key '{key}' not found."); return false; }
            return SetActive(provider);
        }

        public bool SetActive(AudioInputBehaviour provider)
        {
            Volatile.Write(ref _active, provider);
            return true;
        }

        public string GetActiveKey()
        {
            var p = Volatile.Read(ref _active);
            foreach (var kv in _map)
            {
                if (ReferenceEquals(kv.Value, p)) { return kv.Key; }
            }
            return string.Empty;
        }

        public override void Read(float[] dst, int frames, int channels)
        {
            var p = Volatile.Read(ref _active);
            if (p == null || !p.IsActive)
            {
                Array.Clear(dst, 0, dst.Length);
                return;
            }

            p.Read(dst, frames, channels);
        }
    }
}