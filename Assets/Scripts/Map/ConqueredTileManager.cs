using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Tilemaps;

[System.Serializable]
public class TilePositionData
{
    public Vector3Int[] positions;
}

/// <summary>
/// Manages conquered tiles to prevent re-battling and maintain visual state
/// </summary>
public class ConqueredTileManager : MonoBehaviour
{
    private static ConqueredTileManager instance;
    public static ConqueredTileManager Instance => instance;
    
    [Header("Visual Settings")]
    [SerializeField] private Color conqueredColor = new Color(0.5f, 0.5f, 0.5f, 0.7f); // Grayed out
    [SerializeField] private Color conqueredHighlightColor = new Color(0.7f, 0.7f, 0.7f, 0.8f); // Light gray for conquered tiles
    [SerializeField] private Sprite conqueredIndicatorSprite; // Sprite to show on conquered tiles
    
    private HashSet<Vector3Int> conqueredTiles = new HashSet<Vector3Int>();
    private Tilemap tilemap;
    private Grid grid;
    private Tilemap conqueredOverlayTilemap; // Separate tilemap for conquered indicators
    
    // Persistence key for saving conquered tiles
    private const string CONQUERED_TILES_SAVE_KEY = "ConqueredTiles";
    
    public bool IsTileConquered(Vector3Int gridPosition)
    {
        return conqueredTiles.Contains(gridPosition);
    }
    
    public void MarkTileAsConquered(Vector3Int gridPosition)
    {
        if (!conqueredTiles.Contains(gridPosition))
        {
            conqueredTiles.Add(gridPosition);
            UpdateTileVisual(gridPosition);
            Debug.Log($"[ConqueredTileManager] Marked tile at {gridPosition} as conquered");
            
            // Save to persistence immediately
            SaveConqueredTiles();
        }
    }
    
    public void ClearConqueredTiles()
    {
        conqueredTiles.Clear();
        
        // Clear the overlay tilemap
        if (conqueredOverlayTilemap != null)
        {
            conqueredOverlayTilemap.ClearAllTiles();
        }
        
        Debug.Log("[ConqueredTileManager] Cleared all conquered tiles and indicators");
    }
    
    /// <summary>
    /// Public method to refresh conquered tile visuals
    /// Call this when returning to the explore map scene
    /// </summary>
    public void RefreshVisuals()
    {
        RefreshConqueredTileVisuals();
    }
    
    /// <summary>
    /// Force refresh conquered tiles when returning to scene
    /// This ensures visuals are properly restored
    /// </summary>
    public void ForceRefreshOnSceneReturn()
    {
        Debug.Log("[ConqueredTileManager] Force refreshing on scene return...");
        
        // Re-initialize scene-specific components
        ReinitializeForNewScene();
        
        // Reload conquered tiles from persistence
        LoadConqueredTiles();
        
        // Force refresh the overlay
        if (conqueredOverlayTilemap != null)
        {
            conqueredOverlayTilemap.ClearAllTiles();
            RefreshConqueredTileVisuals();
        }
        
        Debug.Log($"[ConqueredTileManager] Force refresh complete. Conquered tiles: {conqueredTiles.Count}");
    }
    
    /// <summary>
    /// Re-initialize scene-specific components when returning to a scene
    /// This is needed because the manager persists across scenes but scene objects change
    /// </summary>
    public void ReinitializeForNewScene()
    {
        Debug.Log("[ConqueredTileManager] Reinitializing for new scene...");
        
        // Find new scene's tilemap and grid
        tilemap = FindFirstObjectByType<Tilemap>();
        grid = FindFirstObjectByType<Grid>();
        
        if (tilemap == null)
        {
            Debug.LogError("[ConqueredTileManager] No Tilemap found in new scene!");
            return;
        }
        
        if (grid == null)
        {
            Debug.LogError("[ConqueredTileManager] No Grid found in new scene!");
            return;
        }
        
        Debug.Log($"[ConqueredTileManager] Found new scene components - Tilemap: {tilemap.name}, Grid: {grid.name}");
        
        // Create new overlay tilemap for this scene
        CreateConqueredOverlayTilemap();
    }
    
    /// <summary>
    /// Save conquered tiles to PlayerPrefs for persistence
    /// </summary>
    public void SaveConqueredTiles()
    {
        if (conqueredTiles.Count == 0) return;
        
        // Convert HashSet to array for serialization
        var tileArray = new Vector3Int[conqueredTiles.Count];
        conqueredTiles.CopyTo(tileArray);
        
        // Convert to JSON string
        var tileData = new TilePositionData { positions = tileArray };
        string jsonData = JsonUtility.ToJson(tileData);
        
        PlayerPrefs.SetString(CONQUERED_TILES_SAVE_KEY, jsonData);
        PlayerPrefs.Save();
        
        Debug.Log($"[ConqueredTileManager] Saved {conqueredTiles.Count} conquered tiles to persistence");
    }
    
    /// <summary>
    /// Load conquered tiles from PlayerPrefs
    /// </summary>
    public void LoadConqueredTiles()
    {
        if (!PlayerPrefs.HasKey(CONQUERED_TILES_SAVE_KEY)) return;
        
        string jsonData = PlayerPrefs.GetString(CONQUERED_TILES_SAVE_KEY);
        if (string.IsNullOrEmpty(jsonData)) return;
        
        try
        {
            var tileData = JsonUtility.FromJson<TilePositionData>(jsonData);
            if (tileData != null && tileData.positions != null)
            {
                conqueredTiles.Clear();
                foreach (var pos in tileData.positions)
                {
                    conqueredTiles.Add(pos);
                }
                
                Debug.Log($"[ConqueredTileManager] Loaded {conqueredTiles.Count} conquered tiles from persistence");
                
                // Refresh visuals after loading
                if (conqueredOverlayTilemap != null)
                {
                    RefreshConqueredTileVisuals();
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[ConqueredTileManager] Error loading conquered tiles: {e.Message}");
        }
    }
    
    /// <summary>
    /// Test method to add a conquered tile for debugging
    /// </summary>
    [ContextMenu("Test Add Conquered Tile")]
    public void TestAddConqueredTile()
    {
        MarkTileAsConquered(new Vector3Int(4, 5, 0));
        Debug.Log("[ConqueredTileManager] Test conquered tile added at (4, 5, 0)");
    }
    
    /// <summary>
    /// Test method to add conquered tiles at multiple positions for alignment testing
    /// </summary>
    [ContextMenu("Test Multiple Conquered Tiles")]
    public void TestMultipleConqueredTiles()
    {
        MarkTileAsConquered(new Vector3Int(4, 5, 0));
        MarkTileAsConquered(new Vector3Int(5, 5, 0));
        MarkTileAsConquered(new Vector3Int(4, 4, 0));
        Debug.Log("[ConqueredTileManager] Test conquered tiles added at multiple positions");
    }
    
    /// <summary>
    /// Test persistence system
    /// </summary>
    [ContextMenu("Test Persistence")]
    public void TestPersistence()
    {
        Debug.Log($"[ConqueredTileManager] Current conquered tiles: {conqueredTiles.Count}");
        SaveConqueredTiles();
        Debug.Log("[ConqueredTileManager] Saved conquered tiles");
        
        // Clear current tiles
        conqueredTiles.Clear();
        Debug.Log("[ConqueredTileManager] Cleared current tiles");
        
        // Load them back
        LoadConqueredTiles();
        Debug.Log($"[ConqueredTileManager] Loaded conquered tiles: {conqueredTiles.Count}");
        
        // Refresh visuals
        RefreshConqueredTileVisuals();
    }
    
    /// <summary>
    /// Coroutine to load conquered tiles after a frame delay
    /// This ensures the overlay tilemap is fully ready
    /// </summary>
    private System.Collections.IEnumerator LoadConqueredTilesDelayed()
    {
        // Wait for the end of frame to ensure everything is initialized
        yield return new WaitForEndOfFrame();
        
        // Wait one more frame for good measure
        yield return null;
        
        Debug.Log("[ConqueredTileManager] Loading conquered tiles with delay...");
        
        // Load conquered tiles from persistence
        LoadConqueredTiles();
        
        // Refresh conquered tile visuals
        RefreshConqueredTileVisuals();
        
        Debug.Log($"[ConqueredTileManager] Delayed loading complete. Conquered tiles: {conqueredTiles.Count}");
    }
    
    /// <summary>
    /// Debug method to check system status
    /// </summary>
    [ContextMenu("Debug System Status")]
    public void DebugSystemStatus()
    {
        Debug.Log($"[ConqueredTileManager] System Status:");
        Debug.Log($"[ConqueredTileManager] - Conquered tiles count: {conqueredTiles.Count}");
        Debug.Log($"[ConqueredTileManager] - Main tilemap: {(tilemap != null ? "Found" : "Missing")}");
        Debug.Log($"[ConqueredTileManager] - Overlay tilemap: {(conqueredOverlayTilemap != null ? "Found" : "Missing")}");
        Debug.Log($"[ConqueredTileManager] - Grid: {(grid != null ? "Found" : "Missing")}");
        
        if (conqueredOverlayTilemap != null)
        {
            Debug.Log($"[ConqueredTileManager] - Overlay tiles count: {conqueredOverlayTilemap.GetUsedTilesCount()}");
            Debug.Log($"[ConqueredTileManager] - Overlay position: {conqueredOverlayTilemap.transform.position}");
            var renderer = conqueredOverlayTilemap.GetComponent<TilemapRenderer>();
            if (renderer != null)
            {
                Debug.Log($"[ConqueredTileManager] - Renderer sorting order: {renderer.sortingOrder}");
                Debug.Log($"[ConqueredTileManager] - Renderer material: {renderer.material.name}");
            }
        }
    }
    
    /// <summary>
    /// Force refresh the overlay tilemap
    /// </summary>
    [ContextMenu("Force Refresh Overlay")]
    public void ForceRefreshOverlay()
    {
        if (conqueredOverlayTilemap != null)
        {
            conqueredOverlayTilemap.ClearAllTiles();
            RefreshConqueredTileVisuals();
            Debug.Log("[ConqueredTileManager] Forced overlay refresh");
        }
    }
    
    /// <summary>
    /// Force refresh on scene return (for testing)
    /// </summary>
    [ContextMenu("Force Refresh On Scene Return")]
    public void TestForceRefreshOnSceneReturn()
    {
        ForceRefreshOnSceneReturn();
    }
    
    /// <summary>
    /// Test re-initialization for new scene (for testing)
    /// </summary>
    [ContextMenu("Test Reinitialize For New Scene")]
    public void TestReinitializeForNewScene()
    {
        ReinitializeForNewScene();
    }
    
    /// <summary>
    /// Fine-tune the overlay position for perfect alignment
    /// </summary>
    [ContextMenu("Fine-tune Overlay Position")]
    public void FineTuneOverlayPosition()
    {
        if (conqueredOverlayTilemap != null)
        {
            // Try different offset values to find perfect alignment
            Vector3 currentPos = conqueredOverlayTilemap.transform.position;
            Vector3 newPos = new Vector3(currentPos.x, currentPos.y, 0.05f);
            conqueredOverlayTilemap.transform.position = newPos;
            
            Debug.Log($"[ConqueredTileManager] Fine-tuned overlay position to: {newPos}");
            Debug.Log("[ConqueredTileManager] If still misaligned, try different Z values manually");
        }
    }
    
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        // Find tilemap and grid
        tilemap = FindFirstObjectByType<Tilemap>();
        grid = FindFirstObjectByType<Grid>();
        
        if (tilemap == null)
        {
            Debug.LogError("[ConqueredTileManager] No Tilemap found in scene!");
        }
        
        if (grid == null)
        {
            Debug.LogError("[ConqueredTileManager] No Grid found in scene!");
        }
        
        // Create overlay tilemap for conquered indicators
        CreateConqueredOverlayTilemap();
    }
    
    private void CreateConqueredOverlayTilemap()
    {
        if (grid == null) return;
        
        // Create a new GameObject for the overlay tilemap
        GameObject overlayObj = new GameObject("ConqueredOverlayTilemap");
        overlayObj.transform.SetParent(grid.transform);
        overlayObj.transform.localPosition = Vector3.zero;
        overlayObj.transform.localScale = Vector3.one;
        
        // Ensure it's positioned in front of the main tiles but at the same X,Y coordinates
        overlayObj.transform.position = new Vector3(overlayObj.transform.position.x, overlayObj.transform.position.y, 0.1f);
        
        // Add Tilemap component
        conqueredOverlayTilemap = overlayObj.AddComponent<Tilemap>();
        conqueredOverlayTilemap.tileAnchor = new Vector3(0.5f, 0.5f, 0);
        
        // Copy the grid settings from the main tilemap to ensure perfect alignment
        if (tilemap != null)
        {
            conqueredOverlayTilemap.orientation = tilemap.orientation;
            conqueredOverlayTilemap.tileAnchor = tilemap.tileAnchor;
            // Note: cellSize, cellGap, and cellSwizzle are read-only properties
            // The orientation and tileAnchor should be sufficient for alignment
        }
        
        // Note: Grid component properties are read-only, so we can't copy them
        // The tilemap settings above should be sufficient for alignment
        
        // Add TilemapRenderer component
        var renderer = overlayObj.AddComponent<TilemapRenderer>();
        renderer.sortingOrder = 100; // Render well above everything
        renderer.sortingLayerName = "Default"; // Use default sorting layer
        
        // Create a proper material for the overlay
        var material = new Material(Shader.Find("Sprites/Default"));
        material.color = new Color(1f, 1f, 1f, 1f);
        renderer.material = material;
        
        Debug.Log("[ConqueredTileManager] Created conquered overlay tilemap");
        Debug.Log($"[ConqueredTileManager] Overlay position: {overlayObj.transform.position}");
        Debug.Log($"[ConqueredTileManager] Overlay sorting order: {renderer.sortingOrder}");
        Debug.Log($"[ConqueredTileManager] Overlay material: {renderer.material.name}");
        
        // Debug grid alignment
        if (tilemap != null)
        {
            Debug.Log($"[ConqueredTileManager] Main tilemap cell size: {tilemap.cellSize}");
            Debug.Log($"[ConqueredTileManager] Main tilemap tile anchor: {tilemap.tileAnchor}");
            Debug.Log($"[ConqueredTileManager] Overlay tilemap cell size: {conqueredOverlayTilemap.cellSize}");
            Debug.Log($"[ConqueredTileManager] Overlay tilemap tile anchor: {conqueredOverlayTilemap.tileAnchor}");
        }
        
        // Start a coroutine to load conquered tiles after a frame delay
        // This ensures the overlay tilemap is fully ready
        StartCoroutine(LoadConqueredTilesDelayed());
        
        // For testing: Add a sample conquered tile if none exist (only if no tiles were loaded)
        if (conqueredTiles.Count == 0)
        {
            // Uncomment this line to test the visual system
            // MarkTileAsConquered(new Vector3Int(4, 5, 0)); // Test with the tile from your screenshot
        }
    }
    
    private void RefreshConqueredTileVisuals()
    {
        if (conqueredOverlayTilemap == null) return;
        
        // Clear existing indicators
        conqueredOverlayTilemap.ClearAllTiles();
        
        // Re-add indicators for all conquered tiles
        foreach (var tilePos in conqueredTiles)
        {
            UpdateTileVisual(tilePos);
        }
        
        Debug.Log($"[ConqueredTileManager] Refreshed visuals for {conqueredTiles.Count} conquered tiles");
    }
    
    private void UpdateTileVisual(Vector3Int gridPosition)
    {
        if (tilemap == null || conqueredOverlayTilemap == null) return;
        
        // Get the tile at this position
        TileBase tile = tilemap.GetTile(gridPosition);
        if (tile == null) return;
        
        // Create a simple conquered indicator tile
        var conqueredTile = ScriptableObject.CreateInstance<UnityEngine.Tilemaps.Tile>();
        
        // Use assigned sprite or create a simple colored tile
        if (conqueredIndicatorSprite != null)
        {
            conqueredTile.sprite = conqueredIndicatorSprite;
        }
        else
        {
            // Create a simple colored tile as fallback
            // This will show a colored square on conquered tiles
            conqueredTile.color = conqueredColor;
            
            // Create a simple white sprite as fallback
            // Use the actual tile size from the main tilemap for perfect alignment
            int textureSize = 64; // Larger texture for better quality
            if (tilemap != null)
            {
                textureSize = Mathf.RoundToInt(Mathf.Max(tilemap.cellSize.x, tilemap.cellSize.y) * 64);
            }
            
            var texture = new Texture2D(textureSize, textureSize);
            Color[] pixels = new Color[textureSize * textureSize];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.white;
            }
            texture.SetPixels(pixels);
            texture.Apply();
            
            var sprite = Sprite.Create(texture, new Rect(0, 0, textureSize, textureSize), new Vector2(0.5f, 0.5f));
            conqueredTile.sprite = sprite;
        }
        
        // Make the conquered tile more visible - use full opacity
        conqueredTile.color = new Color(1f, 0f, 0f, 1f); // Bright red with full opacity
        
        // Place the conquered indicator on the overlay tilemap
        conqueredOverlayTilemap.SetTile(gridPosition, conqueredTile);
        
        Debug.Log($"[ConqueredTileManager] Added conquered indicator at {gridPosition}");
        Debug.Log($"[ConqueredTileManager] Overlay tilemap has {conqueredOverlayTilemap.GetUsedTilesCount()} tiles");
        Debug.Log($"[ConqueredTileManager] Conquered tile color: {conqueredTile.color}");
    }
    
    /// <summary>
    /// Check if a tile can be battled (not conquered)
    /// </summary>
    public bool CanBattleTile(Vector3Int gridPosition)
    {
        return !IsTileConquered(gridPosition);
    }
    
    /// <summary>
    /// Get the appropriate color for a tile based on its conquered state
    /// </summary>
    public Color GetTileColor(Vector3Int gridPosition, Color originalColor)
    {
        if (IsTileConquered(gridPosition))
        {
            return conqueredColor;
        }
        return originalColor;
    }
    
    /// <summary>
    /// Get the appropriate highlight color for a tile based on its conquered state
    /// </summary>
    public Color GetTileHighlightColor(Vector3Int gridPosition, Color originalHighlightColor)
    {
        if (IsTileConquered(gridPosition))
        {
            return conqueredHighlightColor;
        }
        return originalHighlightColor;
    }
}
