using System.Collections.Generic;
using System;
using UnityEngine;

namespace Pampero.SpectralAudio
{
    /// <summary>
    /// Maps EffectKind + ParamsSO to a concrete IEffectDsp.
    /// Extend with new kinds as you add effects.
    /// </summary>
    public static class EffectFactory
    {
        private sealed class Entry
        {
            public Func<IEffectDsp> Creator { get; }
            public Type ParamsType { get; }

            public Entry(Func<IEffectDsp> creator, Type paramsType)
            {
                Creator = creator;
                ParamsType = paramsType;
            }
        }

        // Single source of truth: kind → (creator, expected params type)
        private static readonly Dictionary<EffectKind, Entry> _registry = new()
        {
            { EffectKind.Delay,   new Entry(() => new DelayDsp(),   typeof(DelayParamsSO)) },
            { EffectKind.RingMod, new Entry(() => new RingModDsp(), typeof(RingModParamsSO)) },
            { EffectKind.SampleHoldFilter, new Entry(() => new SampleHoldFilterDsp(), typeof(SampleHoldFilterParamsSO)) },
            { EffectKind.PitchDelay,       new Entry(() => new PitchDelayDsp(),       typeof(PitchDelayParamsSO)) },
        };

        public static IEffectDsp CreateDsp(EffectKind kind)
        {
            if (_registry.TryGetValue(kind, out var entry) && entry.Creator != null)
            {
                return entry.Creator();
            }

            Debug.LogError($"[EffectFactory] Unsupported EffectKind: {kind}");
            return new NoOpDsp();
        }

        /// <summary>
        /// Checks that the provided EffectParamsSO matches the expected type for the given kind.
        /// Logs errors instead of throwing, and never allocates on the audio path.
        /// </summary>
        public static void ValidateParams(EffectKind kind, EffectParamsSO so)
        {
            if (!_registry.TryGetValue(kind, out var entry))
            {
                Debug.LogError($"[EffectFactory] Unsupported EffectKind for validation: {kind}");
                return;
            }

            if (so == null)
            {
                Debug.LogError($"[EffectFactory] Null params for kind: {kind}");
                return;
            }

            if (!entry.ParamsType.IsInstanceOfType(so))
            {
                Debug.LogError($"[EffectFactory] Params type mismatch for {kind}. " +
                               $"Expected: {entry.ParamsType.Name}, Received: {so.GetType().Name}");
            }
        }
    }
}