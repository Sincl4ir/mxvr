using System.Collections.Generic;
using UnityEngine;

namespace Pampero.SpectralAudio.Capture
{
    [CreateAssetMenu(menuName = "SpectralAudio/Capture/Capture Config", fileName = "CaptureConfig")]
    public sealed class CaptureConfigSO : ScriptableObject
    {
        [Header("Input")]
        [SerializeField] private string _deviceName = string.Empty;
        [SerializeField] private int _desiredSampleRate = 48000;
        [SerializeField, Range(1, 2)] private int _channels = 1;
        [SerializeField, Range(128, 2048)] private int _blockSize = 512;
        [SerializeField, Range(1f, 10f)] private float _ringBufferSeconds = 4f;

        [Header("Analysis")]
        [SerializeField] private AnalyzerConfigSO _analyzerConfig;

        [Header("Policies")]
        [SerializeField] private List<CapturePolicyEntrySO> _policies = new List<CapturePolicyEntrySO>();
        [SerializeField, Range(0, 32)] private int _initialPolicyIndex = 0;

        public string DeviceName => _deviceName;
        public int DesiredSampleRate => _desiredSampleRate;
        public int Channels => _channels;
        public int BlockSize => _blockSize;
        public float RingBufferSeconds => _ringBufferSeconds;
        public AnalyzerConfigSO AnalyzerConfig => _analyzerConfig;
        public IReadOnlyList<CapturePolicyEntrySO> Policies => _policies;
        public int InitialPolicyIndex => _initialPolicyIndex;
    }
}