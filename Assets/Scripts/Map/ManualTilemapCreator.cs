using UnityEngine;

/// <summary>
/// Simple script to manually create tilemaps from the scene
/// </summary>
public class ManualTilemapCreator : MonoBehaviour
{
    [SerializeField] private TileMapManager tileMapManager;
    
    [Header("Manual Creation")]
    [SerializeField] private bool createOnStart = false;
    
    private void Start()
    {
        if (createOnStart && tileMapManager != null)
        {
            tileMapManager.CreateManualTilemap();
        }
    }
    
    [ContextMenu("Create Manual Tilemap")]
    public void CreateTilemap()
    {
        if (tileMapManager != null)
        {
            tileMapManager.CreateManualTilemap();
        }
        else
        {
            Debug.LogError("TileMapManager not assigned!");
        }
    }
    
    [ContextMenu("Create Border Pattern")]
    public void CreateBorderPattern()
    {
        if (tileMapManager == null) return;
        
        for (int x = 0; x < 10; x++)
        {
            for (int y = 0; y < 10; y++)
            {
                TileType tileType = TileType.Forest; // Default
                
                if (x == 0 || y == 0 || x == 9 || y == 9)
                {
                    tileType = TileType.Mountain; // Border
                }
                
                tileMapManager.CreateTileAt(x, y, tileType);
            }
        }
    }
    
    [ContextMenu("Create Cross Roads")]
    public void CreateCrossRoads()
    {
        if (tileMapManager == null) return;
        
        for (int x = 0; x < 10; x++)
        {
            for (int y = 0; y < 10; y++)
            {
                TileType tileType = TileType.Forest; // Default
                
                if (x == 5 || y == 5) // Center cross
                {
                    tileType = TileType.Road;
                }
                else if (x == 0 || y == 0 || x == 9 || y == 9)
                {
                    tileType = TileType.Mountain; // Border
                }
                
                tileMapManager.CreateTileAt(x, y, tileType);
            }
        }
    }
} 