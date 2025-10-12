using UnityEngine;

namespace Pampero.SpectralAudio
{
    public enum SeedMode
    {
        RandomPerPlay,
        Fixed
    }
    /// <summary>
    /// Session profile controls seeding and optional order randomization.
    /// Keep it minimal to start; you can extend to per-parameter jitters later.
    /// </summary>
    [CreateAssetMenu(menuName = "SpectralAudio/Chain/Session Profile", fileName = "SessionProfile")]
    public sealed class SessionProfileSO : ScriptableObject
    {
        [SerializeField] private SeedMode _seedMode = SeedMode.RandomPerPlay;
        [SerializeField] private int _fixedSeed = 12345;
        [SerializeField] private bool _randomizeOrder = false;

        public SeedMode SeedMode => _seedMode;
        public int FixedSeed => _fixedSeed;
        public bool RandomizeOrder => _randomizeOrder;
    }
}