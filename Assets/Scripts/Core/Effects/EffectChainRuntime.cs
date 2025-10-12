using System;
using System.Collections.Generic;

namespace Pampero.SpectralAudio
{
    public sealed class EffectChainRuntime
    {
        private readonly List<EffectNode> _nodes = new List<EffectNode>();
        private readonly List<EffectDefinitionSO> _definitions;
        private float[] _tempA;
        private float[] _tempB;

        public IReadOnlyList<EffectNode> Nodes => _nodes;

        public void Build(EffectChainAsset chainAsset, SessionProfileSO sessionProfile, int sampleRate, int channels)
        {
            _nodes.Clear();

            if (chainAsset == null) { return; }

            int seed = (sessionProfile != null && sessionProfile.SeedMode == SeedMode.Fixed)
                ? sessionProfile.FixedSeed
                : unchecked((int)DateTime.UtcNow.Ticks);

            var ordered = EffectChainOrderUtility.GetOrderedList(
                chainAsset.Definitions,
                seed,
                sessionProfile.RandomizeOrder
            );

            for (int i = 0; i < ordered.Count; i++)
            {
                var def = ordered[i];
                if (def == null) { continue; }
                if (def.DefaultParams == null) { continue; }

                EffectFactory.ValidateParams(def.Kind, def.DefaultParams);
                var dsp = EffectFactory.CreateDsp(def.Kind);
                var runtimeParams = def.DefaultParams.CreateRuntimeParams();

                dsp.Init(sampleRate, channels, runtimeParams);
                _nodes.Add(new EffectNode(dsp, runtimeParams, def));
            }
        }

        public void EnsureBuffers(int sampleCount)
        {
            if (_tempA == null || _tempA.Length != sampleCount)
            {
                _tempA = new float[sampleCount];
                _tempB = new float[sampleCount];
            }
        }

        public void Process(float[] inBuffer, float[] outBuffer, int frames, int channels)
        {
            if (_nodes.Count == 0)
            {
                Array.Copy(inBuffer, outBuffer, frames * channels);
                return;
            }

            _nodes[0].Dsp.ProcessBlock(inBuffer, _tempA, frames, channels);

            float[] curIn = _tempA;
            float[] curOut = _tempB;

            for (int i = 1; i < _nodes.Count; i++)
            {
                _nodes[i].Dsp.ProcessBlock(curIn, curOut, frames, channels);
                var swap = curIn;
                curIn = curOut;
                curOut = swap;
            }

            Array.Copy(curIn, outBuffer, frames * channels);
        }

        /// <summary>
        /// Re-applies parameters by re-reading the Definition SOs (no buffer re-build, no re-init).
        /// The chain length and order must match the last Build() result.
        /// </summary>
        public void ReApplyParamsFromAssets()
        {
            for (int i = 0; i < _nodes.Count; i++)
            {
                var node = _nodes[i];
                var def = node.Definition;
                if (def == null)
                {
                    continue;
                }
                if (def.DefaultParams == null)
                {
                    continue;
                }

                var rp = def.DefaultParams.CreateRuntimeParams();
                node.SetRuntimeParams(rp);
            }
        }

        /// <summary>Call ResetState() on every DSP in the chain.</summary>
        public void ResetState()
        {
            for (int i = 0; i < _nodes.Count; i++)
            {
                _nodes[i].Dsp.ResetState();
            }
        }
    }
}