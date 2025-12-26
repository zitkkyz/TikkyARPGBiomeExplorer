using UnityEngine;

namespace Overworld
{
    public static class OverworldMath
    {
        // Assuming 1 unit cubes for now, can be adjusted or passed in.
        public const float TILE_SIZE = 1.0f;
        
        // How many tiles on the Z axis constitute 1 Tier level.
        public const int TILES_PER_TIER = 5;

        /// <summary>
        /// Converts a world position to grid coordinates (X, Z).
        /// </summary>
        public static Vector2Int WorldToGrid(Vector3 position)
        {
            int x = Mathf.RoundToInt(position.x / TILE_SIZE);
            int z = Mathf.RoundToInt(position.z / TILE_SIZE);
            return new Vector2Int(x, z);
        }

        /// <summary>
        /// Converts grid coordinates to a world position (centered on tile).
        /// </summary>
        public static Vector3 GridToWorld(Vector2Int gridCoords)
        {
            return new Vector3(gridCoords.x * TILE_SIZE, 0, gridCoords.y * TILE_SIZE);
        }

        /// <summary>
        /// Calculates the difficulty tier based on the Z coordinate.
        /// Tier 1 is roughly at Z=0 (Village).
        /// Difficulty increases as you move away from 0 in either direction (North/South).
        /// Returns 1 at minimum.
        /// </summary>
        public static int CalculateTier(int zCoord)
        {
            // Village is at 0.
            // Distance from 0 determines tier.
            // Example: z=0 to 4 -> Tier 1
            // z=5 to 9 -> Tier 2
            
            int distance = Mathf.Abs(zCoord);
            int tierIndex = distance / TILES_PER_TIER;
            return tierIndex + 1; // 1-based Tier system
        }

        public static Vector2Int GetBlockCoordinate(Vector2Int gridPos)
        {
            // Use FloorToInt to ensure consistent negative coordinate handling
            int x = Mathf.FloorToInt((float)gridPos.x / TILES_PER_TIER);
            // y in gridPos is Z in world.
            int z = Mathf.FloorToInt((float)gridPos.y / TILES_PER_TIER);
            return new Vector2Int(x, z);
        }

        public static Vector2Int GetWarpedBlockCoordinate(Vector2Int gridPos, float frequency, float amplitude)
        {
            // Simple Domain Warping: Offset the input coordinate by noise
            float noiseX = Mathf.PerlinNoise(gridPos.x * frequency + 0.1f, gridPos.y * frequency + 0.1f);
            float noiseY = Mathf.PerlinNoise(gridPos.x * frequency + 100.1f, gridPos.y * frequency + 100.1f); // Offset so X and Y don't warp identically

            // Map 0..1 perlin to -1..1 range for directionality
            noiseX = (noiseX * 2f) - 1f;
            noiseY = (noiseY * 2f) - 1f;

            int warpedX = gridPos.x + Mathf.RoundToInt(noiseX * amplitude);
            int warpedY = gridPos.y + Mathf.RoundToInt(noiseY * amplitude);

            return GetBlockCoordinate(new Vector2Int(warpedX, warpedY));
        }
    }
}
