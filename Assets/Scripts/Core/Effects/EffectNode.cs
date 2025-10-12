namespace Pampero.SpectralAudio
{
    /// <summary>
    /// Runtime node: pairs a DSP instance with its mutable runtime params.
    /// </summary>
    public sealed class EffectNode
    {
        public IEffectDsp Dsp { get; }
        public IRuntimeParams RuntimeParams { get; private set; }
        public EffectDefinitionSO Definition { get; }  // ← NEW: who created this node

        public EffectNode(IEffectDsp dsp, IRuntimeParams runtimeParams, EffectDefinitionSO definition)
        {
            Dsp = dsp;
            RuntimeParams = runtimeParams;
            Definition = definition;
        }

        public void SetRuntimeParams(IRuntimeParams newParams)
        {
            RuntimeParams = newParams;
            Dsp.ApplyParams(RuntimeParams);
        }

        public void ApplyParams()
        {
            Dsp.ApplyParams(RuntimeParams);
        }
    }
}