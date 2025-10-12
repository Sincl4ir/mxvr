using System;
using UnityEngine;

namespace Pampero.SpectralAudio
{
    /// <summary>
    /// Base ScriptableObject for effect parameters. Holds Editor-facing data.
    /// Runtime should clone values into a mutable snapshot (IRuntimeParams).
    /// </summary>
    public abstract class EffectParamsSO : ScriptableObject
    {
        [SerializeField, Range(0f, 1f)]
        [Tooltip("Internal wet mix for this effect (in addition to engine global dry/wet).")]
        private float _internalWet = 1f;

        /// <summary>Internal wet mix (0..1). Read-only at runtime.</summary>
        public float InternalWet => _internalWet;

        /// <summary>Create a mutable runtime snapshot (detached from the asset).</summary>
        public abstract IRuntimeParams CreateRuntimeParams();
    }

    /// <summary>
    /// Marker interface for runtime parameter snapshots (mutable copies of SO data).
    /// </summary>
    public interface IRuntimeParams { }
}