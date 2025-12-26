using UnityEngine;

namespace Overworld
{
    [CreateAssetMenu(fileName = "NewBiome", menuName = "Overworld/Biome Profile")]
    public class BiomeProfile : ScriptableObject
    {
        [Header("Biome Identity")]
        public string BiomeName;
        [TextArea] public string Description;

        [Header("Generation Constraints")]
        [Tooltip("Minimum Difficulty Tier (Inclusive) this biome can appear in.")]
        public int MinTier = 1;
        [Tooltip("Maximum Difficulty Tier (Inclusive) this biome can appear in.")]
        public int MaxTier = 5;

        [Header("Adjacency Rules")]
        [Tooltip("If populated, this biome will ONLY spawn if one of its neighbors is in this list. Example: Beach needs Water.")]
        public System.Collections.Generic.List<BiomeProfile> AllowedNeighbors;

        [Header("Visual Assets")]
        [Tooltip("The material applied to the ground tile for this biome.")]
        public Material TileMaterial;

        /// <summary>
        /// Checks if this biome is valid for the given difficulty tier.
        /// </summary>
        public bool IsValidForTier(int tier)
        {
            return tier >= MinTier && tier <= MaxTier;
        }
    }
}
