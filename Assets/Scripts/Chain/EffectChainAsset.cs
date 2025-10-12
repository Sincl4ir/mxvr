using System.Collections.Generic;
using UnityEngine;

namespace Pampero.SpectralAudio
{
    /// <summary>
    /// Ordered list of effect definitions that compose the processing chain.
    /// </summary>
    [CreateAssetMenu(menuName = "SpectralAudio/Chain/Effect Chain", fileName = "EffectChain")]
    public sealed class EffectChainAsset : ScriptableObject
    {
        [SerializeField]
        private List<EffectDefinitionSO> _definitions = new List<EffectDefinitionSO>();

        public IReadOnlyList<EffectDefinitionSO> Definitions => _definitions;
    }
}