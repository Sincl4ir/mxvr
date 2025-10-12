using UnityEngine;

namespace Pampero.SpectralAudio
{
    /// <summary>Effect kind used by the factory.</summary>
    public enum EffectKind
    {
        Delay,
        RingMod,
        SampleHoldFilter,
        PitchDelay
    }

    /// <summary>
    /// ScriptableObject that defines the effect kind and its default parameters asset.
    /// </summary>
    [CreateAssetMenu(menuName = "SpectralAudio/Effects/Effect Definition", fileName = "EffectDefinition")]
    public sealed class EffectDefinitionSO : ScriptableObject
    {
        [SerializeField] private string _displayName = "Effect";
        [SerializeField] private EffectKind _kind = EffectKind.Delay;
        [SerializeField] private EffectParamsSO _defaultParams;
        [SerializeField, TextArea] private string _notes;
        [SerializeField] private Sprite _icon;

        public string DisplayName => _displayName;
        public EffectKind Kind => _kind;
        public EffectParamsSO DefaultParams => _defaultParams;
        public string Notes => _notes;
        public Sprite Icon => _icon;
    }
}