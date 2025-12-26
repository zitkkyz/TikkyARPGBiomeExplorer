using UnityEngine;
using System.Collections.Generic;

namespace Overworld
{
    public class WorldGenerator : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private int _viewDistance = 10;
        [SerializeField] private GameObject _tilePrefab; // Temporary placeholder
        [SerializeField] private Transform _playerTransform;

        [Header("Biomes")]
        [SerializeField] private BiomeProfile _villageBiome;
        [SerializeField] private BiomeProfile _defaultBiome;
        [SerializeField] private List<BiomeProfile> _availableBiomes;

        [Header("Generation Settings")]
        [Tooltip("Frequency of the noise for biome shape distortion. Lower = larger blobs.")]
        [SerializeField] private float _warpFrequency = 0.05f;
        [Tooltip("Strength of the distortion. Higher = more organic/messy edges.")]
        [SerializeField] private float _warpAmplitude = 10f;

        // Track generated tiles to avoid duplicates
        private Dictionary<Vector2Int, GameObject> _spawnedTiles = new Dictionary<Vector2Int, GameObject>();
        private Vector2Int _currentCenterChunk;

        private void Start()
        {
            if (_playerTransform == null)
            {
                Debug.LogWarning("WorldGenerator: Player Transform not assigned. Defaulting to (0,0,0).");
            }
            
            // Initial generation
            UpdateWorld();
        }

        private void Update()
        {
            if (_playerTransform != null)
            {
                Vector2Int playerGridPos = OverworldMath.WorldToGrid(_playerTransform.position);
                
                if (playerGridPos != _currentCenterChunk)
                {
                    _currentCenterChunk = playerGridPos;
                    UpdateWorld();
                }
            }
        }

        private void UpdateWorld()
        {
            // Prune tiles that are too far
            List<Vector2Int> tilesToRemove = new List<Vector2Int>();
            foreach (var kvp in _spawnedTiles)
            {
                if (Vector2Int.Distance(kvp.Key, _currentCenterChunk) > _viewDistance + 5) // +5 buffer
                {
                    tilesToRemove.Add(kvp.Key);
                }
            }

            foreach (var coord in tilesToRemove)
            {
                Destroy(_spawnedTiles[coord]);
                _spawnedTiles.Remove(coord);
            }

            // Generate tiles around the center
            for (int x = -_viewDistance; x <= _viewDistance; x++)
            {
                for (int z = -_viewDistance; z <= _viewDistance; z++)
                {
                    Vector2Int targetCoord = _currentCenterChunk + new Vector2Int(x, z);
                    
                    if (!_spawnedTiles.ContainsKey(targetCoord))
                    {
                        SpawnTile(targetCoord);
                    }
                }
            }
        }

        private void SpawnTile(Vector2Int coord)
        {
            // 0. Village Override (Strict 1x1 Tile)
            if (coord == Vector2Int.zero && _villageBiome != null)
            {
                InstantiateTile(coord, 1, _villageBiome);
                return;
            }

            int tier = OverworldMath.CalculateTier(coord.y);
            
            // 1. Determine Block with Domain Warping
            Vector2Int blockCoord = OverworldMath.GetWarpedBlockCoordinate(coord, _warpFrequency, _warpAmplitude);
            
            // 2. Select Biome based on Logic
            BiomeProfile selectedBiome = GetFinalBiomeForBlock(blockCoord);

            if (selectedBiome != null)
            {
                InstantiateTile(coord, tier, selectedBiome);
            }
        }

        private void InstantiateTile(Vector2Int coord, int tier, BiomeProfile biome)
        {
            if (_tilePrefab == null) return;

            Vector3 worldPos = OverworldMath.GridToWorld(coord);
            GameObject tileObj = Instantiate(_tilePrefab, worldPos, Quaternion.identity, transform);
            tileObj.name = $"Tile_{coord.x}_{coord.y}";

            // Setup visual properties (Material)
            Renderer rend = tileObj.GetComponent<Renderer>();
            if (rend != null && biome.TileMaterial != null)
            {
                rend.material = biome.TileMaterial;
            }

            // Add Interaction Component
            TileInteraction interaction = tileObj.AddComponent<TileInteraction>();
            interaction.Initialize(new TileData(coord, tier, biome));

            _spawnedTiles.Add(coord, tileObj);
        }

        /// <summary>
        /// Determines the final biome, accounting for overrides and adjacency.
        /// </summary>
        private BiomeProfile GetFinalBiomeForBlock(Vector2Int blockCoord)
        {
            // Removed Village Override here, as it's now handled per-tile in SpawnTile

            // 1. Get the "Native" biome choice for this spot
            BiomeProfile candidate = GetRawBiomePrediction(blockCoord);
            if (candidate == null) return _defaultBiome;

            // 2. Check Adjacency Constraints
            if (candidate.AllowedNeighbors != null && candidate.AllowedNeighbors.Count > 0)
            {
                bool hasValidNeighbor = false;
                Vector2Int[] neighbors = new Vector2Int[]
                {
                    blockCoord + Vector2Int.up,
                    blockCoord + Vector2Int.down,
                    blockCoord + Vector2Int.left,
                    blockCoord + Vector2Int.right
                };

                foreach (var n in neighbors)
                {
                    BiomeProfile neighborBiome = GetRawBiomePrediction(n);
                    
                    if (neighborBiome != null && candidate.AllowedNeighbors.Contains(neighborBiome))
                    {
                        hasValidNeighbor = true;
                        break;
                    }
                }

                if (!hasValidNeighbor)
                {
                    return _defaultBiome;
                }
            }

            return candidate;
        }

        /// <summary>
        /// Purely deterministic biome selection based on hash/noise.
        /// Does NOT check constraints.
        /// </summary>
        private BiomeProfile GetRawBiomePrediction(Vector2Int blockCoord)
        {
            if (_availableBiomes == null || _availableBiomes.Count == 0) return null;

            // Tier calculation from block Z (each block is TILE_SIZE * TILES_PER_TIER world units)
            // But we can just use the block Y since Tier is derived from Z axis index.
            // Be careful: blockCoord.y is the index of blocks. 
            // The Tier math expects raw tile index. 
            // So block Y=0 covers Tile Z=0-4.
            // block Y=1 covers Tile Z=5-9.
            int approximateTileZ = blockCoord.y * OverworldMath.TILES_PER_TIER;
            int tier = OverworldMath.CalculateTier(approximateTileZ);

            // Filter valid biomes for this tier
            List<BiomeProfile> validBiomes = new List<BiomeProfile>();
            foreach(var b in _availableBiomes)
            {
                if (b.IsValidForTier(tier)) validBiomes.Add(b);
            }

            if (validBiomes.Count == 0) return null;

            // Deterministic Hash
            int hash = blockCoord.GetHashCode();
            System.Random prng = new System.Random(hash);
            
            int index = prng.Next(validBiomes.Count);
            return validBiomes[index];
        }
    }
}
