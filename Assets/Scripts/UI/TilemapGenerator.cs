using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapGenerator : MonoBehaviour
{
    [Header("Tilemap References")]
    public Tilemap tilemap;
    public Grid grid;
    public Camera mainCamera;
    
    [Header("Tile Assets")]
    public TileBase[] tileOptions; // Assign your 16x16 tiles here
    
    [Header("Grid Settings")]
    public int width = 20;
    public int height = 20;
    public float tileSizeInUnits = 1f; // 1 unit = 16 pixels
    
    [Header("Camera Settings")]
    public float cameraSize = 10f;
    
    void Start()
    {
        FixTilemapSetup();
        SetupTilemap();
        SetupCamera();
        GenerateTilemap();
    }
    
    [ContextMenu("Fix Tilemap Setup")]
    public void FixTilemapSetup()
    {
        // Fix Grid position and scale
        if (grid == null)
            grid = GetComponentInParent<Grid>();
            
        if (grid != null)
        {
            // Reset grid to origin with proper scale
            grid.transform.position = Vector3.zero;
            grid.transform.localScale = Vector3.one;
            grid.transform.rotation = Quaternion.identity;
            
            Debug.Log("Grid position and scale reset to origin");
        }
        
        // Fix camera position
        if (mainCamera == null)
            mainCamera = Camera.main;
            
        if (mainCamera != null)
        {
            mainCamera.transform.position = new Vector3(0, 0, -10);
            Debug.Log("Camera position reset");
        }
    }
    
    void SetupTilemap()
    {
        if (grid == null)
            grid = GetComponentInParent<Grid>();
            
        if (tilemap == null)
            tilemap = GetComponent<Tilemap>();
            
        if (grid != null)
        {
            // Set grid cell size to match your tile size
            grid.cellSize = new Vector3(tileSizeInUnits, tileSizeInUnits, 1f);
            grid.cellLayout = GridLayout.CellLayout.Rectangle;
            grid.cellSwizzle = GridLayout.CellSwizzle.XYZ;
            grid.cellGap = Vector3.zero;
            
            Debug.Log($"Grid cell size set to: {grid.cellSize}");
        }
        
        if (tilemap != null)
        {
            // Set tilemap anchor to center of tile
            tilemap.tileAnchor = new Vector3(0.5f, 0.5f, 0f);
            Debug.Log($"Tilemap anchor set to: {tilemap.tileAnchor}");
        }
    }
    
    void SetupCamera()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
            
        if (mainCamera != null)
        {
            mainCamera.orthographic = true;
            mainCamera.orthographicSize = cameraSize;
            mainCamera.transform.position = new Vector3(0, 0, -10);
            Debug.Log($"Camera set to orthographic with size: {cameraSize}");
        }
    }
    
    void GenerateTilemap()
    {
        if (tilemap == null || tileOptions == null || tileOptions.Length == 0)
        {
            Debug.LogWarning("Tilemap or tile options not assigned!");
            return;
        }
        
        // Clear existing tiles
        tilemap.ClearAllTiles();
        
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3Int position = new Vector3Int(x, y, 0);
                TileBase randomTile = tileOptions[Random.Range(0, tileOptions.Length)];
                tilemap.SetTile(position, randomTile);
            }
        }
        
        Debug.Log($"Generated tilemap: {width}x{height} tiles");
    }
    
    [ContextMenu("Regenerate Tilemap")]
    public void RegenerateTilemap()
    {
        GenerateTilemap();
    }
    
    [ContextMenu("Setup Tilemap")]
    public void SetupTilemapManual()
    {
        FixTilemapSetup();
        SetupTilemap();
        SetupCamera();
    }
}

