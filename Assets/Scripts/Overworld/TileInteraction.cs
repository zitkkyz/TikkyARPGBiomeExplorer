using UnityEngine;

namespace Overworld
{
    public class TileInteraction : MonoBehaviour
    {
        public TileData Data { get; private set; }

        public void Initialize(TileData data)
        {
            Data = data;
        }

        void OnMouseEnter()
        {
            // In a real implementation, this would likely send an event to a UI Manager.
            // For now, we debug log.
            if (Data != null)
            {
                string biomeName = Data.AssignedBiome != null ? Data.AssignedBiome.BiomeName : "None";
                Debug.Log($"[Tile Info] Coord: {Data.Coordinates} | Tier: {Data.Tier} | Biome: {biomeName}");
            }
        }

        void OnMouseUpAsButton() // Click
        {
            if (Data != null)
            {
                Debug.Log($"Clicked Tile at {Data.Coordinates}. Loading Arena or Action...");
                // Add "Go" logic or selection logic here
            }
        }
    }
}
