using System;
using System.Collections.Generic;

namespace Pampero.SpectralAudio
{
    /// <summary>
    /// Utility class responsible for providing the final order of effect definitions
    /// before the runtime chain is built. For now, it simply returns a shallow copy
    /// of the input list ("fake shuffle").
    /// In the future, you can replace this with a proper shuffle strategy without
    /// modifying EffectChainRuntime.
    /// </summary>
    public static class EffectChainOrderUtility
    {
        /// <summary>
        /// Returns an ordered list of effect definitions to be used by the runtime.
        /// </summary>
        public static List<EffectDefinitionSO> GetOrderedList(
            IReadOnlyList<EffectDefinitionSO> input,
            int seed,
            bool shuffle = false)
        {
            var list = new List<EffectDefinitionSO>(input.Count);

            for (int i = 0; i < input.Count; i++)
            {
                if (input[i] != null)
                {
                    list.Add(input[i]);
                }
            }

            if (shuffle)
            {
                Shuffle(list, seed);
            }

            return list;
        }

        private static void Shuffle<T>(IList<T> list, int seed)
        {
            var rng = new Random(seed);
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                var tmp = list[i];
                list[i] = list[j];
                list[j] = tmp;
            }
        }
    }
}