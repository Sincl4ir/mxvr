using UnityEngine;

namespace Pampero.SpectralAudio.Capture
{
    [CreateAssetMenu(menuName = "SpectralAudio/Capture/Analyzer Config", fileName = "AnalyzerConfig")]
    public sealed class AnalyzerConfigSO : ScriptableObject
    {
        [SerializeField, Range(5f, 200f)] private float _rmsWindowMs = 50f;
        [SerializeField, Range(-80f, 0f)] private float _thresholdOnDb = -30f;
        [SerializeField, Range(-80f, 0f)] private float _thresholdOffDb = -36f;

        public float RmsWindowMs => _rmsWindowMs;
        public float ThresholdOnDb => _thresholdOnDb;
        public float ThresholdOffDb => _thresholdOffDb;
    }
}