using UnityEngine;

namespace Overworld
{
    [System.Serializable]
    public class TileData
    {
        public Vector2Int Coordinates;
        public int Tier;
        public BiomeProfile AssignedBiome;
        public bool IsCleared;

        public TileData(Vector2Int coords, int tier, BiomeProfile biome)
        {
            Coordinates = coords;
            Tier = tier;
            AssignedBiome = biome;
            IsCleared = false;
        }
    }
}
