using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;
using System;
using System.Collections.Generic; // Added for List
using System.Linq; // Added for Where and Take

/// <summary>
/// Handles tile selection and interaction for Unity's Tilemap system
/// </summary>
public class TilemapInteractionManager : MonoBehaviour, IPointerClickHandler
{
    // Force recompile to fix missing script issue
    [Header("Tilemap References")]
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private Grid grid;
    [SerializeField] private Camera mapCamera;
    
    [Header("Selection Settings")]
    [SerializeField] private Color selectedColor = Color.yellow;
    [SerializeField] private Color hoverColor = Color.cyan;
    [SerializeField] private GameObject selectionIndicator;
    [Tooltip("Additional Z rotation (degrees) to align the outline with your hex orientation (pointy vs flat).")]
    [SerializeField] private float selectionRotationOffsetDegrees = 30f;
    [Tooltip("Optional fine-tune offset if the indicator looks slightly shifted.")]
    [SerializeField] private Vector3 selectionPositionOffset = Vector3.zero;
    [Tooltip("Uniform scale multiplier to fine-tune fit vs the tile visuals.")]
    [SerializeField] private float selectionScaleMultiplier = 1f;
    [Tooltip("If true, automatically normalizes the selection indicator scale to prevent oversized indicators.")]
    [SerializeField] private bool autoNormalizeScale = true;
    [Tooltip("Maximum scale value allowed for the selection indicator (prevents it from being too large).")]
    [SerializeField] private float maxScaleValue = 1.5f;
    [Tooltip("If true, use the Inspector scale values as the base scale instead of calculating from grid cell size.")]
    [SerializeField] private bool useInspectorScaleAsBase = true;
    
    [Header("Tile Information")]
    [SerializeField] private TileBase[] tileTypes;
    [SerializeField] private TileType[] tileTypeMapping;
    
    private Vector3Int selectedTilePosition;
    private bool isSelected = false;
    private Color originalTileColor;
    private Vector3Int lastHoverPosition;
    
    public event Action<Vector3Int, TileBase> OnTileSelected;
    public event Action<Vector3Int, TileBase> OnTileHovered;
    public event Action OnTileUnhovered;
    
    public Vector3Int SelectedTilePosition => selectedTilePosition;
    public bool IsSelected => isSelected;
    
    private void Awake()
    {
        Debug.Log("[TilemapInteractionManager] Awake called");
        
        if (tilemap == null)
            tilemap = GetComponent<Tilemap>();
            
        if (grid == null)
            grid = GetComponentInParent<Grid>();
            
        if (mapCamera == null)
        {
            // Try to find MapCamera first, then fall back to main camera
            mapCamera = GameObject.Find("MapCamera")?.GetComponent<Camera>();
            if (mapCamera == null)
            {
                mapCamera = Camera.main;
                Debug.LogWarning("[TilemapInteractionManager] MapCamera not found, using Camera.main");
            }
            else
            {
                Debug.Log("[TilemapInteractionManager] Found MapCamera");
            }
        }
            
        // Ensure camera is enabled
        if (mapCamera != null && !mapCamera.enabled)
        {
            Debug.LogWarning("[TilemapInteractionManager] Camera was disabled, enabling it now!");
            mapCamera.enabled = true;
        }
            
        Debug.Log($"[TilemapInteractionManager] Components found - Tilemap: {tilemap != null}, Grid: {grid != null}, Camera: {mapCamera != null}");
            
        // Add BoxCollider2D for pointer events if it doesn't exist
        BoxCollider2D collider = GetComponent<BoxCollider2D>();
        if (collider == null)
        {
            collider = gameObject.AddComponent<BoxCollider2D>();
            Debug.Log($"[TilemapInteractionManager] Added BoxCollider2D");
        }
        
        // Update collider size to cover the entire tilemap bounds
        UpdateColliderBounds();
        
        // Make sure the collider is not a trigger for pointer events
        if (collider.isTrigger)
        {
            Debug.LogWarning("[TilemapInteractionManager] BoxCollider2D is set as trigger, changing to non-trigger for pointer events");
            collider.isTrigger = false;
        }
        
        // Ensure the collider is enabled
        if (!collider.enabled)
        {
            Debug.LogWarning("[TilemapInteractionManager] BoxCollider2D was disabled, enabling it");
            collider.enabled = true;
        }
        
        Debug.Log($"[TilemapInteractionManager] BoxCollider2D configured - size: {collider.size}, offset: {collider.offset}, enabled: {collider.enabled}");
        
        // Check if this GameObject has the IPointerClickHandler interface
        var pointerHandler = GetComponent<IPointerClickHandler>();
        if (pointerHandler != null)
        {
            Debug.Log("[TilemapInteractionManager] IPointerClickHandler interface found on this GameObject");
        }
        else
        {
            Debug.LogError("[TilemapInteractionManager] IPointerClickHandler interface NOT found on this GameObject!");
        }
        
        // Check for UI elements that might be blocking pointer events
        CheckForBlockingUI();
            
        // Create selection indicator
        CreateSelectionIndicator();
    }
    
    private void UpdateColliderBounds()
    {
        BoxCollider2D collider = GetComponent<BoxCollider2D>();
        if (collider == null || tilemap == null) return;
        
        // Get the actual bounds of painted tiles
        Bounds tilemapBounds = tilemap.localBounds;
        
        // If no tiles are painted, use a default size
        if (tilemapBounds.size.magnitude < 0.1f)
        {
            // Use grid cell size to estimate bounds
            if (grid != null)
            {
                Vector3 cellSize = grid.cellSize;
                collider.size = new Vector2(cellSize.x * 10, cellSize.y * 10); // 10x10 grid estimate
                collider.offset = Vector2.zero;
            }
            else
            {
                collider.size = new Vector2(10, 10); // Default size
                collider.offset = Vector2.zero;
            }
        }
        else
        {
            // Use actual tilemap bounds
            collider.size = tilemapBounds.size;
            collider.offset = tilemapBounds.center;
        }
        
        Debug.Log($"[TilemapInteractionManager] Updated collider bounds - size: {collider.size}, offset: {collider.offset}");
    }
    
    private void CheckForBlockingUI()
    {
        Debug.Log("[TilemapInteractionManager] Checking for blocking UI elements...");
        
        // Find all UI elements with RaycastTarget enabled
        var uiElements = FindObjectsByType<UnityEngine.UI.Graphic>(FindObjectsSortMode.None);
        int blockingCount = 0;
        
        foreach (var uiElement in uiElements)
        {
            if (uiElement.raycastTarget)
            {
                blockingCount++;
                if (blockingCount <= 5) // Only log first 5 to avoid spam
                {
                    Debug.Log($"[TilemapInteractionManager] Found UI element with raycast target: {uiElement.name} at {uiElement.transform.position}");
                }
            }
        }
        
        Debug.Log($"[TilemapInteractionManager] Total UI elements with raycast target: {blockingCount}");
        
        if (blockingCount > 0)
        {
            Debug.LogWarning("[TilemapInteractionManager] UI elements with raycast target may be blocking pointer events!");
        }
    }
    
    private void CreateSelectionIndicator()
    {
        Debug.Log("[TilemapInteractionManager] Creating hexagonal selection indicator...");
        
        if (selectionIndicator == null)
        {
            selectionIndicator = new GameObject("SelectionIndicator");
            selectionIndicator.transform.SetParent(transform);
            
            // Add SpriteRenderer
            SpriteRenderer renderer = selectionIndicator.AddComponent<SpriteRenderer>();
            renderer.sprite = CreateHexagonalSprite();
            renderer.color = selectedColor;
            renderer.sortingOrder = 10; // Ensure it's above the tilemap
            renderer.sortingLayerName = "Default";
            
            Debug.Log($"[TilemapInteractionManager] Created hexagonal selection indicator with sprite: {renderer.sprite}, color: {renderer.color}, sorting order: {renderer.sortingOrder}");
        }
        
        // Scale the selection indicator based on settings
        if (grid != null)
        {
            var sr = selectionIndicator.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
                Vector3 finalScale;
                
                if (useInspectorScaleAsBase)
                {
                    // Use the Inspector scale values as the base
                    finalScale = transform.localScale * selectionScaleMultiplier;
                    Debug.Log($"[TilemapInteractionManager] Using Inspector scale as base: {transform.localScale} -> {finalScale}");
                }
                else
                {
                    // Calculate scale from grid cell size (original behavior)
                    Vector2 spriteSizeWorld = sr.sprite.bounds.size; // size in world units when scale = 1
                    Vector3 cellSize = grid.cellSize;
                    Vector3 gridScale = grid.transform.localScale;
                    // Compensate for grid scale
                    float targetWidth = cellSize.x * gridScale.x;
                    float targetHeight = cellSize.y * gridScale.y;
                    float scaleX = (spriteSizeWorld.x > 0f) ? targetWidth / spriteSizeWorld.x : 1f;
                    float scaleY = (spriteSizeWorld.y > 0f) ? targetHeight / spriteSizeWorld.y : 1f;
                    
                    finalScale = new Vector3(scaleX, scaleY, 1f) * selectionScaleMultiplier;
                    Debug.Log($"[TilemapInteractionManager] Calculated scale from grid: Sprite:{spriteSizeWorld} -> Target:{targetWidth:F3},{targetHeight:F3} Scale:{scaleX:F3},{scaleY:F3}");
                }
                
                // Apply scale normalization if enabled
                if (autoNormalizeScale)
                {
                    finalScale = NormalizeScale(finalScale);
                }
                
                selectionIndicator.transform.localScale = finalScale;

                // Align by setting local rotation (so inspector offset is honored)
                selectionIndicator.transform.localRotation = Quaternion.Euler(0f, 0f, selectionRotationOffsetDegrees);

                Debug.Log($"[TilemapInteractionManager] Final scale: {finalScale}");
            }
        }
        
        // Ensure it's initially disabled
        selectionIndicator.SetActive(false);
        Debug.Log("[TilemapInteractionManager] Hexagonal selection indicator created and disabled");
    }
    
    private Sprite CreateHexagonalSprite()
    {
        Debug.Log("[TilemapInteractionManager] Creating hexagonal outline sprite for selection indicator...");
        
        // Create a hexagonal texture with outline
        int size = 128; // Increased size for better quality
        Texture2D texture = new Texture2D(size, size);
        
        // Calculate hexagon points
        Vector2 center = new Vector2(size / 2f, size / 2f);
        float radius = size / 2f - 8f; // Leave 8 pixel border
        float outlineWidth = 8f; // Much thicker outline for better visibility
        
        // Create hexagon outline shape
        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 point = new Vector2(x, y);
                Vector2 delta = point - center;
                
                // Check if point is inside hexagon
                bool inside = IsPointInHexagon(delta, radius);
                bool insideOutline = IsPointInHexagon(delta, radius - outlineWidth);
                
                // Create outline effect: white for outline, transparent for fill
                if (inside && !insideOutline)
                {
                    pixels[y * size + x] = Color.white; // Outline
                }
                else
                {
                    pixels[y * size + x] = Color.clear; // Transparent
                }
            }
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        
        // Create sprite from texture
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        sprite.name = "HexagonalOutlineSelectionIndicatorSprite";
        
        Debug.Log($"[TilemapInteractionManager] Created hexagonal outline sprite: {sprite.name}, size: {sprite.rect.size}, pivot: {sprite.pivot}");
        
        return sprite;
    }
    
    private bool IsPointInHexagon(Vector2 point, float radius)
    {
        // Convert to hex coordinates
        float q = (Mathf.Sqrt(3) * point.x - point.y) / (2 * radius);
        float r = point.y / radius;
        
        // Check if point is inside hexagon
        return Mathf.Abs(q) <= 1 && Mathf.Abs(r) <= 1 && Mathf.Abs(q + r) <= 1;
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log($"[TilemapInteractionManager] OnPointerClick called! Event received.");
        
        // Note: We do not early-return here on UI; UI will consume its own clicks.
        
        // Check if UI is blocking the event
        if (EventSystem.current != null)
        {
            Debug.Log($"[TilemapInteractionManager] EventSystem found: {EventSystem.current.name}");
        }
        else
        {
            Debug.LogWarning("[TilemapInteractionManager] No EventSystem found!");
        }
        
        if (mapCamera == null)
        {
            Debug.LogError("[TilemapInteractionManager] mapCamera is null!");
            return;
        }
        
        if (grid == null)
        {
            Debug.LogError("[TilemapInteractionManager] grid is null!");
            return;
        }
        
        if (tilemap == null)
        {
            Debug.LogError("[TilemapInteractionManager] tilemap is null!");
            return;
        }
        
        Vector3 worldPosition = mapCamera.ScreenToWorldPoint(eventData.position);
        // Fix Z coordinate - tiles are at Z=0, but camera is at Z=-10
        worldPosition.z = 0;
        Vector3Int gridPosition = grid.WorldToCell(worldPosition);
        
        Debug.Log($"[TilemapInteractionManager] Click detected at screen pos: {eventData.position}, world pos: {worldPosition}, grid pos: {gridPosition}");
        
        // Check if the click is within the tilemap bounds
        Bounds tilemapBounds = tilemap.localBounds;
        Debug.Log($"[TilemapInteractionManager] Tilemap bounds: {tilemapBounds}");
        Debug.Log($"[TilemapInteractionManager] World position within bounds: {tilemapBounds.Contains(worldPosition)}");
        
        if (tilemap.HasTile(gridPosition))
        {
            Debug.Log($"[TilemapInteractionManager] Tile found at {gridPosition}, selecting...");
            SelectTile(gridPosition);
        }
        else
        {
            Debug.Log($"[TilemapInteractionManager] No tile found at {gridPosition}");
            // Let's check what tiles are actually in the tilemap
            Debug.Log($"[TilemapInteractionManager] Checking tilemap contents...");
            int tileCount = 0;
            foreach (var tilePos in tilemap.cellBounds.allPositionsWithin)
            {
                if (tilemap.HasTile(tilePos))
                {
                    tileCount++;
                    if (tileCount <= 5) // Only log first 5 tiles to avoid spam
                    {
                        Debug.Log($"[TilemapInteractionManager] Found tile at: {tilePos}");
                    }
                }
            }
            Debug.Log($"[TilemapInteractionManager] Total tiles in tilemap: {tileCount}");
        }
    }
    
    void Update()
    {
        // Avoid stealing clicks from clickable UI only (allow info panel background overlay to exist)
        bool isPointerOverClickableUI = IsPointerOverClickableUI(Input.mousePosition);

        // Fallback: Check for mouse clicks if pointer events aren't working
        if (!isPointerOverClickableUI && Input.GetMouseButtonDown(0))
        {
            Debug.Log("[TilemapInteractionManager] Mouse button down detected!");
            
            if (mapCamera == null)
            {
                Debug.LogError("[TilemapInteractionManager] mapCamera is null in Update!");
                return;
            }
            
            Vector3 mouseWorldPos = mapCamera.ScreenToWorldPoint(Input.mousePosition);
            // Fix Z coordinate - tiles are at Z=0, but camera is at Z=-10
            mouseWorldPos.z = 0;
            Vector3Int gridPos = grid.WorldToCell(mouseWorldPos);
            
            Debug.Log($"[TilemapInteractionManager] Mouse click at screen: {Input.mousePosition}, world: {mouseWorldPos}, grid: {gridPos}");
            
            // Test if we can hit the tilemap with a raycast
            RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero);
            if (hit.collider != null)
            {
                Debug.Log($"[TilemapInteractionManager] Raycast hit: {hit.collider.name}");
                if (hit.collider.gameObject == gameObject)
                {
                    Debug.Log("[TilemapInteractionManager] Raycast hit this tilemap!");
                    
                    // Check if there's a tile at this position
                    if (tilemap.HasTile(gridPos))
                    {
                        Debug.Log($"[TilemapInteractionManager] Tile found at {gridPos}, selecting...");
                        SelectTile(gridPos);
                    }
                    else
                    {
                        Debug.Log($"[TilemapInteractionManager] No tile at {gridPos}");
                        
                        // Let's check what tiles are actually in the tilemap
                        Debug.Log("[TilemapInteractionManager] Checking tilemap contents...");
                        int tileCount = 0;
                        var allTiles = new List<Vector3Int>();
                        
                        foreach (var tilePos in tilemap.cellBounds.allPositionsWithin)
                        {
                            if (tilemap.HasTile(tilePos))
                            {
                                tileCount++;
                                allTiles.Add(tilePos);
                                if (tileCount <= 10) // Show first 10 tiles
                                {
                                    Debug.Log($"[TilemapInteractionManager] Found tile at: {tilePos}");
                                }
                            }
                        }
                        
                        Debug.Log($"[TilemapInteractionManager] Total tiles in tilemap: {tileCount}");
                        
                        // Find the closest tile to the clicked position
                        if (allTiles.Count > 0)
                        {
                            Vector3Int closestTile = allTiles[0];
                            float closestDistance = Vector3Int.Distance(gridPos, closestTile);
                            
                            foreach (var tile in allTiles)
                            {
                                float distance = Vector3Int.Distance(gridPos, tile);
                                if (distance < closestDistance)
                                {
                                    closestDistance = distance;
                                    closestTile = tile;
                                }
                            }
                            
                            Debug.Log($"[TilemapInteractionManager] Closest tile to {gridPos} is {closestTile} (distance: {closestDistance})");
                            
                            // If the closest tile is within reasonable distance, select it
                            if (closestDistance <= 5)
                            {
                                Debug.Log($"[TilemapInteractionManager] Selecting closest tile at {closestTile}");
                                SelectTile(closestTile);
                            }
                        }
                    }
                }
            }
            else
            {
                Debug.Log("[TilemapInteractionManager] No raycast hit detected");
                
                // Debug information about the collider
                var collider = GetComponent<BoxCollider2D>();
                if (collider != null)
                {
                    Debug.Log($"[TilemapInteractionManager] BoxCollider2D - enabled: {collider.enabled}, size: {collider.size}, offset: {collider.offset}");
                    Debug.Log($"[TilemapInteractionManager] Mouse world position: {mouseWorldPos}");
                    
                    // Check if mouse position is within collider bounds
                    Bounds colliderBounds = collider.bounds;
                    Debug.Log($"[TilemapInteractionManager] Collider bounds: {colliderBounds}");
                    Debug.Log($"[TilemapInteractionManager] Mouse within collider bounds: {colliderBounds.Contains(mouseWorldPos)}");
                }
                else
                {
                    Debug.LogError("[TilemapInteractionManager] No BoxCollider2D found!");
                }
            }
        }
        
        // Handle hover detection (skip when pointer is over UI)
        if (!isPointerOverClickableUI && mapCamera != null && grid != null && tilemap != null)
        {
            Vector3 mouseWorldPos = mapCamera.ScreenToWorldPoint(Input.mousePosition);
            mouseWorldPos.z = 0;
            Vector3Int currentHoverPosition = grid.WorldToCell(mouseWorldPos);
            
            // Check if mouse is over a tile
            if (tilemap.HasTile(currentHoverPosition))
            {
                // If we're hovering over a different tile than before
                if (currentHoverPosition != lastHoverPosition)
                {
                    // Trigger unhover event for previous tile
                    if (lastHoverPosition != Vector3Int.zero)
                    {
                        OnTileUnhovered?.Invoke();
                    }
                    
                    // Trigger hover event for new tile
                    TileBase tile = tilemap.GetTile(currentHoverPosition);
                    OnTileHovered?.Invoke(currentHoverPosition, tile);
                    
                    lastHoverPosition = currentHoverPosition;
                }
            }
            else
            {
                // Mouse is not over any tile
                if (lastHoverPosition != Vector3Int.zero)
                {
                    OnTileUnhovered?.Invoke();
                    lastHoverPosition = Vector3Int.zero;
                }
            }
        }
    }
    
    public void SelectTile(Vector3Int gridPosition)
    {
        Debug.Log($"[TilemapInteractionManager] Selecting tile at grid position: {gridPosition}");
        
        if (tilemap == null)
        {
            Debug.LogError("[TilemapInteractionManager] Tilemap is null!");
            return;
        }
        
        if (!tilemap.HasTile(gridPosition))
        {
            Debug.LogWarning($"[TilemapInteractionManager] No tile found at grid position: {gridPosition}");
            return;
        }
        
        // Deselect previous tile
        if (isSelected)
        {
            DeselectTile();
        }
        
        // Update selection state
        selectedTilePosition = gridPosition;
        isSelected = true;
        
        // Get the world position of the selected cell center
        Vector3 worldPosition = grid.GetCellCenterWorld(gridPosition);
        
        Debug.Log($"[TilemapInteractionManager] Grid position {gridPosition} -> World position {worldPosition}");
        
        // Update selection indicator position and make it visible
        if (selectionIndicator != null)
        {
            // Use the exact cell center position, plus a small optional offset
            selectionIndicator.transform.position = worldPosition + selectionPositionOffset;
            
            // Apply local rotation only (avoid double-rotation with grid)
            selectionIndicator.transform.localRotation = Quaternion.Euler(0f, 0f, selectionRotationOffsetDegrees);
            selectionIndicator.SetActive(true);
            
            // Update scale based on settings
            if (grid != null)
            {
                var sr = selectionIndicator.GetComponent<SpriteRenderer>();
                if (sr != null && sr.sprite != null)
                {
                    Vector3 finalScale;
                    
                    if (useInspectorScaleAsBase)
                    {
                        // Use the Inspector scale values as the base
                        finalScale = transform.localScale * selectionScaleMultiplier;
                    }
                    else
                    {
                        // Calculate scale from grid cell size (original behavior)
                        Vector2 spriteSizeWorld = sr.sprite.bounds.size;
                        Vector3 cellSize = grid.cellSize;
                        Vector3 gridScale = grid.transform.localScale;
                        float targetWidth = cellSize.x * gridScale.x;
                        float targetHeight = cellSize.y * gridScale.y;
                        float scaleX = (spriteSizeWorld.x > 0f) ? targetWidth / spriteSizeWorld.x : 1f;
                        float scaleY = (spriteSizeWorld.y > 0f) ? targetHeight / spriteSizeWorld.y : 1f;
                        
                        finalScale = new Vector3(scaleX, scaleY, 1f) * selectionScaleMultiplier;
                    }
                    
                    // Apply scale normalization if enabled
                    if (autoNormalizeScale)
                    {
                        finalScale = NormalizeScale(finalScale);
                    }
                    
                    selectionIndicator.transform.localScale = finalScale;
                    Debug.Log($"[TilemapInteractionManager] Updated indicator scale to {finalScale} at position {worldPosition}");
                }
            }
        }
        else
        {
            Debug.LogError("[TilemapInteractionManager] Selection indicator is null!");
        }
        
        // Get tile information
        TileBase tile = tilemap.GetTile(gridPosition);
        string tileInfo = GetTileInfo(gridPosition);
        
        Debug.Log($"[TilemapInteractionManager] Selected tile: {tileInfo}");
        
        // Trigger selection event
        Debug.Log($"[TilemapInteractionManager] Firing OnTileSelected event. Subscriber count: {(OnTileSelected?.GetInvocationList()?.Length ?? 0)}");
        OnTileSelected?.Invoke(gridPosition, tile);
        Debug.Log($"[TilemapInteractionManager] OnTileSelected event fired");
    }
    
    public void DeselectTile()
    {
        isSelected = false;
        selectionIndicator.SetActive(false);
    }
    
    /// <summary>
    /// Get tile information for display
    /// </summary>
    public string GetTileInfo(Vector3Int gridPosition)
    {
        if (!tilemap.HasTile(gridPosition)) return "No Tile";
        
        TileBase tile = tilemap.GetTile(gridPosition);
        if (tile == null) return "Unknown Tile";
        
        // Try to determine tile type based on sprite or name
        string tileType = DetermineTileType(tile);
        
        return $"Type: {tileType}\nPosition: {gridPosition}\nTile: {tile.name}";
    }
    
    private string DetermineTileType(TileBase tile)
    {
        if (tile == null) return "Unknown";
        
        string tileName = tile.name.ToLower();
        
        if (tileName.Contains("water") || tileName.Contains("blue"))
            return "Water";
        else if (tileName.Contains("grass") || tileName.Contains("green"))
            return "Grass";
        else if (tileName.Contains("sand") || tileName.Contains("yellow"))
            return "Sand";
        else if (tileName.Contains("mountain") || tileName.Contains("rock"))
            return "Mountain";
        else if (tileName.Contains("forest") || tileName.Contains("tree"))
            return "Forest";
        else
            return "Unknown";
    }
    
    /// <summary>
    /// Get the world position of a grid position
    /// </summary>
    public Vector3 GetWorldPosition(Vector3Int gridPosition)
    {
        return grid.CellToWorld(gridPosition);
    }
    
    /// <summary>
    /// Check if a position has a tile
    /// </summary>
    public bool HasTile(Vector3Int gridPosition)
    {
        return tilemap.HasTile(gridPosition);
    }

    private bool IsPointerOverUI(Vector2 screenPosition)
    {
        if (EventSystem.current == null) return false;
        // Quick check
        if (EventSystem.current.IsPointerOverGameObject()) return true;
        // Robust raycast check at position
        var eventData = new PointerEventData(EventSystem.current) { position = screenPosition };
        var results = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);
        return results.Count > 0;
    }

    private bool IsPointerOverClickableUI(Vector2 screenPosition)
    {
        if (EventSystem.current == null) return false;
        var eventData = new PointerEventData(EventSystem.current) { position = screenPosition };
        var results = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);
        for (int i = 0; i < results.Count; i++)
        {
            var go = results[i].gameObject;
            if (go == null) continue;
            // Treat any Selectable (Button/Slider/Toggle etc.) as clickable
            if (go.GetComponent<UnityEngine.UI.Selectable>() != null)
                return true;
            // Also treat TMP buttons
            if (go.GetComponent<UnityEngine.UI.Button>() != null)
                return true;
        }
        return false;
    }

    // Fallback mouse handler disabled to prevent stealing UI clicks
    private void OnMouseDown()
    {
        // Intentionally left blank. Use Update()+EventSystem for interactions.
    }
    
    // Add a test method that can be called from the inspector
    [ContextMenu("Test Tile Selection")]
    public void TestTileSelection()
    {
        Debug.Log("[TilemapInteractionManager] Testing tile selection...");
        
        if (tilemap == null)
        {
            Debug.LogError("[TilemapInteractionManager] Tilemap is null!");
            return;
        }
        
        // Find the first tile and select it
        foreach (var tilePos in tilemap.cellBounds.allPositionsWithin)
        {
            if (tilemap.HasTile(tilePos))
            {
                Debug.Log($"[TilemapInteractionManager] Testing selection of tile at {tilePos}");
                SelectTile(tilePos);
                return;
            }
        }
        
        Debug.LogWarning("[TilemapInteractionManager] No tiles found to test selection!");
    }
    
    [ContextMenu("Update Collider Bounds")]
    public void ForceUpdateColliderBounds()
    {
        Debug.Log("[TilemapInteractionManager] Force updating collider bounds...");
        UpdateColliderBounds();
        
        // Also update the selection indicator position if there's a selected tile
        if (isSelected)
        {
            Vector3 worldPos = GetWorldPosition(selectedTilePosition);
            if (selectionIndicator != null)
            {
                selectionIndicator.transform.position = worldPos;
                Debug.Log($"[TilemapInteractionManager] Updated selection indicator position to {worldPos}");
            }
        }
    }
    
    [ContextMenu("Update Selection Indicator")]
    public void ForceUpdateSelectionIndicator()
    {
        Debug.Log("[TilemapInteractionManager] Force updating selection indicator...");
        
        if (selectionIndicator != null && grid != null)
        {
            // Update scale to match current cell size precisely
            var sr = selectionIndicator.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
                Vector2 spriteSizeWorld = sr.sprite.bounds.size;
                Vector3 cellSize = grid.cellSize;
                Vector3 gridScale = grid.transform.localScale;
                float targetWidth = cellSize.x * gridScale.x;
                float targetHeight = cellSize.y * gridScale.y;
                float scaleX = (spriteSizeWorld.x > 0f) ? targetWidth / spriteSizeWorld.x : 1f;
                float scaleY = (spriteSizeWorld.y > 0f) ? targetHeight / spriteSizeWorld.y : 1f;
                selectionIndicator.transform.localScale = new Vector3(scaleX, scaleY, 1f) * selectionScaleMultiplier;
                Debug.Log($"[TilemapInteractionManager] Updated indicator scale to {scaleX:F3},{scaleY:F3} (cell size: {cellSize}, grid scale: {gridScale})");
            }
            
            // Update position if there's a selected tile
            if (isSelected)
            {
                Vector3 worldPos = GetWorldPosition(selectedTilePosition);
                selectionIndicator.transform.position = worldPos + selectionPositionOffset;
                selectionIndicator.transform.localRotation = Quaternion.Euler(0f, 0f, selectionRotationOffsetDegrees);
                Debug.Log($"[TilemapInteractionManager] Updated selection indicator position to {worldPos + selectionPositionOffset}");
            }
        }
    }

    [ContextMenu("Identify Blocking UI Elements")]
    public void IdentifyBlockingUIElements()
    {
        Debug.Log("[TilemapInteractionManager] ===== IDENTIFYING BLOCKING UI ELEMENTS =====");
        
        // Find all UI elements with RaycastTarget enabled
        var uiElements = FindObjectsByType<UnityEngine.UI.Graphic>(FindObjectsSortMode.None);
        int blockingCount = 0;
        
        Debug.Log($"[TilemapInteractionManager] Found {uiElements.Length} total UI elements");
        
        foreach (var uiElement in uiElements)
        {
            if (uiElement.raycastTarget)
            {
                blockingCount++;
                Debug.Log($"[TilemapInteractionManager] BLOCKING UI: {uiElement.name}");
                Debug.Log($"[TilemapInteractionManager]   - Type: {uiElement.GetType().Name}");
                Debug.Log($"[TilemapInteractionManager]   - Position: {uiElement.transform.position}");
                Debug.Log($"[TilemapInteractionManager]   - Size: {uiElement.rectTransform.sizeDelta}");
                Debug.Log($"[TilemapInteractionManager]   - Parent: {uiElement.transform.parent?.name ?? "None"}");
                
                // Check if this UI element covers the screen
                Canvas canvas = uiElement.GetComponentInParent<Canvas>();
                if (canvas != null)
                {
                    Debug.Log($"[TilemapInteractionManager]   - Canvas: {canvas.name}, Render Mode: {canvas.renderMode}");
                }
                
                // Check if this is a background or panel that might be covering the tilemap
                if (uiElement.name.ToLower().Contains("background") || 
                    uiElement.name.ToLower().Contains("panel") ||
                    uiElement.name.ToLower().Contains("overlay"))
                {
                    Debug.LogWarning($"[TilemapInteractionManager] ⚠️ POTENTIAL BLOCKER: {uiElement.name} might be covering the tilemap!");
                    Debug.Log($"[TilemapInteractionManager] MANUAL FIX: Disable raycast target on {uiElement.name}");
                }
            }
        }
        
        Debug.Log($"[TilemapInteractionManager] Total blocking UI elements: {blockingCount}");
        
        if (blockingCount > 0)
        {
            Debug.Log("[TilemapInteractionManager] ===== HOW TO FIX =====");
            Debug.Log("[TilemapInteractionManager] 1. Find the UI elements listed above in your scene hierarchy");
            Debug.Log("[TilemapInteractionManager] 2. Select each one and in the Inspector, uncheck 'Raycast Target'");
            Debug.Log("[TilemapInteractionManager] 3. Or set their Canvas Group 'Blocks Raycasts' to false");
            Debug.Log("[TilemapInteractionManager] 4. Test tile selection after making changes");
        }
        else
        {
            Debug.Log("[TilemapInteractionManager] No blocking UI elements found!");
        }
    }
    
    [ContextMenu("Test Interaction Setup")]
    public void TestInteractionSetup()
    {
        Debug.Log("[TilemapInteractionManager] ===== TESTING INTERACTION SETUP =====");
        
        // Check if we have the required components
        if (GetComponent<BoxCollider2D>() != null)
        {
            Debug.Log("[TilemapInteractionManager] ✓ BoxCollider2D found");
            BoxCollider2D collider = GetComponent<BoxCollider2D>();
            Debug.Log($"[TilemapInteractionManager] Collider enabled: {collider.enabled}");
            Debug.Log($"[TilemapInteractionManager] Collider size: {collider.size}");
            Debug.Log($"[TilemapInteractionManager] Collider offset: {collider.offset}");
        }
        else
        {
            Debug.LogError("[TilemapInteractionManager] ❌ No BoxCollider2D found!");
        }
        
        if (GetComponent<IPointerClickHandler>() != null)
        {
            Debug.Log("[TilemapInteractionManager] ✓ IPointerClickHandler interface implemented");
        }
        else
        {
            Debug.LogError("[TilemapInteractionManager] ❌ IPointerClickHandler not implemented!");
        }
        
        // Check EventSystem
        if (EventSystem.current != null)
        {
            Debug.Log($"[TilemapInteractionManager] ✓ EventSystem found: {EventSystem.current.name}");
        }
        else
        {
            Debug.LogError("[TilemapInteractionManager] ❌ No EventSystem found in scene!");
        }
        
        // Check if tilemap is on the correct layer for raycasting
        int tilemapLayer = gameObject.layer;
        Debug.Log($"[TilemapInteractionManager] Tilemap layer: {tilemapLayer} ({LayerMask.LayerToName(tilemapLayer)})");
        
        // Check if the layer is included in the default layer mask
        if (((1 << tilemapLayer) & Physics2D.DefaultRaycastLayers) != 0)
        {
            Debug.Log("[TilemapInteractionManager] ✓ Tilemap layer is included in default raycast layers");
        }
        else
        {
            Debug.LogWarning("[TilemapInteractionManager] ⚠️ Tilemap layer not in default raycast layers");
        }
        
        Debug.Log("[TilemapInteractionManager] ===== INTERACTION TEST =====");
        Debug.Log("[TilemapInteractionManager] Try clicking on the tilemap now and check console for click events");
    }

    [ContextMenu("Debug All Interaction Issues")]
    public void DebugAllInteractionIssues()
    {
        Debug.Log("[TilemapInteractionManager] ===== COMPREHENSIVE INTERACTION DEBUG =====");
        
        // Check camera
        Debug.Log($"[TilemapInteractionManager] Current mapCamera: {mapCamera?.name ?? "NULL"}");
        if (mapCamera != null)
        {
            Debug.Log($"[TilemapInteractionManager] Camera enabled: {mapCamera.enabled}");
            Debug.Log($"[TilemapInteractionManager] Camera depth: {mapCamera.depth}");
            Debug.Log($"[TilemapInteractionManager] Camera position: {mapCamera.transform.position}");
            Debug.Log($"[TilemapInteractionManager] Camera orthographic size: {mapCamera.orthographicSize}");
        }
        
        // Check collider
        BoxCollider2D collider = GetComponent<BoxCollider2D>();
        if (collider != null)
        {
            Debug.Log($"[TilemapInteractionManager] BoxCollider2D found: {collider.name}");
            Debug.Log($"[TilemapInteractionManager] Collider enabled: {collider.enabled}");
            Debug.Log($"[TilemapInteractionManager] Collider is trigger: {collider.isTrigger}");
            Debug.Log($"[TilemapInteractionManager] Collider size: {collider.size}");
            Debug.Log($"[TilemapInteractionManager] Collider offset: {collider.offset}");
            Debug.Log($"[TilemapInteractionManager] Collider bounds: {collider.bounds}");
        }
        else
        {
            Debug.LogError("[TilemapInteractionManager] ❌ No BoxCollider2D found!");
        }
        
        // Check tilemap
        if (tilemap != null)
        {
            Debug.Log($"[TilemapInteractionManager] Tilemap found: {tilemap.name}");
            Debug.Log($"[TilemapInteractionManager] Tilemap enabled: {tilemap.enabled}");
            Debug.Log($"[TilemapInteractionManager] Tilemap bounds: {tilemap.localBounds}");
            Debug.Log($"[TilemapInteractionManager] Tilemap cell bounds: {tilemap.cellBounds}");
        }
        else
        {
            Debug.LogError("[TilemapInteractionManager] ❌ No Tilemap found!");
        }
        
        // Check grid
        if (grid != null)
        {
            Debug.Log($"[TilemapInteractionManager] Grid found: {grid.name}");
            Debug.Log($"[TilemapInteractionManager] Grid enabled: {grid.enabled}");
            Debug.Log($"[TilemapInteractionManager] Grid cell size: {grid.cellSize}");
            Debug.Log($"[TilemapInteractionManager] Grid cell layout: {grid.cellLayout}");
        }
        else
        {
            Debug.LogError("[TilemapInteractionManager] ❌ No Grid found!");
        }
        
        // Check EventSystem
        if (EventSystem.current != null)
        {
            Debug.Log($"[TilemapInteractionManager] EventSystem found: {EventSystem.current.name}");
        }
        else
        {
            Debug.LogError("[TilemapInteractionManager] ❌ No EventSystem found!");
        }
        
        // Check if this object implements IPointerClickHandler
        if (this is IPointerClickHandler)
        {
            Debug.Log("[TilemapInteractionManager] ✓ This object implements IPointerClickHandler");
        }
        else
        {
            Debug.LogError("[TilemapInteractionManager] ❌ This object does NOT implement IPointerClickHandler!");
        }
        
        // Check layer settings
        int tilemapLayer = gameObject.layer;
        Debug.Log($"[TilemapInteractionManager] Tilemap layer: {tilemapLayer} ({LayerMask.LayerToName(tilemapLayer)})");
        
        // Check if layer is in default raycast layers
        if (((1 << tilemapLayer) & Physics2D.DefaultRaycastLayers) != 0)
        {
            Debug.Log("[TilemapInteractionManager] ✓ Tilemap layer is in default raycast layers");
        }
        else
        {
            Debug.LogWarning("[TilemapInteractionManager] ⚠️ Tilemap layer NOT in default raycast layers");
        }
        
        // Test raycast from camera to tilemap
        if (mapCamera != null && collider != null)
        {
            Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0);
            Vector3 worldPoint = mapCamera.ScreenToWorldPoint(screenCenter);
            worldPoint.z = 0;
            
            Debug.Log($"[TilemapInteractionManager] Testing raycast from screen center: {screenCenter}");
            Debug.Log($"[TilemapInteractionManager] World point: {worldPoint}");
            
            RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero);
            if (hit.collider != null)
            {
                Debug.Log($"[TilemapInteractionManager] ✓ Raycast hit: {hit.collider.name}");
                if (hit.collider.gameObject == gameObject)
                {
                    Debug.Log("[TilemapInteractionManager] ✓ Raycast hit this tilemap!");
                }
                else
                {
                    Debug.LogWarning($"[TilemapInteractionManager] ⚠️ Raycast hit different object: {hit.collider.name}");
                }
            }
            else
            {
                Debug.LogError("[TilemapInteractionManager] ❌ Raycast missed everything!");
            }
        }
        
        // Check for any remaining blocking UI
        var blockingUI = FindObjectsByType<UnityEngine.UI.Graphic>(FindObjectsSortMode.None).Where(g => g.raycastTarget).ToArray();
        Debug.Log($"[TilemapInteractionManager] Remaining blocking UI elements: {blockingUI.Length}");
        
        if (blockingUI.Length > 0)
        {
            Debug.LogWarning("[TilemapInteractionManager] ⚠️ Still have blocking UI elements!");
            foreach (var ui in blockingUI.Take(3)) // Show first 3
            {
                Debug.Log($"[TilemapInteractionManager] Blocking: {ui.name} ({ui.GetType().Name})");
            }
        }
        
        Debug.Log("[TilemapInteractionManager] ===== INTERACTION TEST INSTRUCTIONS =====");
        Debug.Log("[TilemapInteractionManager] 1. Click Play to test in game mode");
        Debug.Log("[TilemapInteractionManager] 2. Try clicking on tiles in the tilemap");
        Debug.Log("[TilemapInteractionManager] 3. Check console for OnPointerClick events");
        Debug.Log("[TilemapInteractionManager] 4. If no events, the issue is likely camera or collider related");
    }

    [ContextMenu("Debug EventSystem Issues")]
    public void DebugEventSystemIssues()
    {
        Debug.Log("[TilemapInteractionManager] ===== DEBUGGING EVENTSYSTEM ISSUES =====");
        
        // Check EventSystem.current
        if (EventSystem.current != null)
        {
            Debug.Log($"[TilemapInteractionManager] ✓ EventSystem.current found: {EventSystem.current.name}");
            Debug.Log($"[TilemapInteractionManager] EventSystem enabled: {EventSystem.current.enabled}");
            Debug.Log($"[TilemapInteractionManager] EventSystem GameObject active: {EventSystem.current.gameObject.activeInHierarchy}");
        }
        else
        {
            Debug.LogError("[TilemapInteractionManager] ❌ EventSystem.current is NULL!");
        }
        
        // Find all EventSystems in the scene
        EventSystem[] allEventSystems = FindObjectsByType<EventSystem>(FindObjectsSortMode.None);
        Debug.Log($"[TilemapInteractionManager] Found {allEventSystems.Length} EventSystem components in scene");
        
        foreach (EventSystem es in allEventSystems)
        {
            Debug.Log($"[TilemapInteractionManager] EventSystem: {es.name}");
            Debug.Log($"[TilemapInteractionManager]   - Enabled: {es.enabled}");
            Debug.Log($"[TilemapInteractionManager]   - GameObject active: {es.gameObject.activeInHierarchy}");
            Debug.Log($"[TilemapInteractionManager]   - Is current: {es == EventSystem.current}");
        }
        
        // Check for Standalone Input Module
        StandaloneInputModule[] inputModules = FindObjectsByType<StandaloneInputModule>(FindObjectsSortMode.None);
        Debug.Log($"[TilemapInteractionManager] Found {inputModules.Length} StandaloneInputModule components");
        
        foreach (StandaloneInputModule sim in inputModules)
        {
            Debug.Log($"[TilemapInteractionManager] Input Module: {sim.name}");
            Debug.Log($"[TilemapInteractionManager]   - Enabled: {sim.enabled}");
            Debug.Log($"[TilemapInteractionManager]   - GameObject active: {sim.gameObject.activeInHierarchy}");
        }
        
        // Check if we're in a build or editor
        Debug.Log($"[TilemapInteractionManager] Is in editor: {Application.isEditor}");
        Debug.Log($"[TilemapInteractionManager] Is playing: {Application.isPlaying}");
        
        // Check if there are any errors in the console about EventSystem
        Debug.Log("[TilemapInteractionManager] Check console for EventSystem-related errors or warnings");
        
        Debug.Log("[TilemapInteractionManager] ===== EVENTSYSTEM FIX SUGGESTIONS =====");
        Debug.Log("[TilemapInteractionManager] 1. Ensure only ONE EventSystem exists in the scene");
        Debug.Log("[TilemapInteractionManager] 2. Make sure EventSystem GameObject is active");
        Debug.Log("[TilemapInteractionManager] 3. Ensure EventSystem component is enabled");
        Debug.Log("[TilemapInteractionManager] 4. Ensure StandaloneInputModule component is enabled");
        Debug.Log("[TilemapInteractionManager] 5. Check if EventSystem is being destroyed or disabled");
    }

    [ContextMenu("Debug Tilemap Rendering & Selection")]
    public void DebugTilemapRenderingAndSelection()
    {
        Debug.Log("[TilemapInteractionManager] ===== DEBUGGING TILEMAP RENDERING & SELECTION =====");
        
        // Check tilemap rendering
        if (tilemap != null)
        {
            Debug.Log($"[TilemapInteractionManager] Tilemap rendering info:");
            Debug.Log($"[TilemapInteractionManager]   - Tilemap bounds: {tilemap.localBounds}");
            Debug.Log($"[TilemapInteractionManager]   - Cell bounds: {tilemap.cellBounds}");
            Debug.Log($"[TilemapInteractionManager]   - Tilemap position: {tilemap.transform.position}");
            Debug.Log($"[TilemapInteractionManager]   - Tilemap scale: {tilemap.transform.localScale}");
            Debug.Log($"[TilemapInteractionManager]   - Tilemap rotation: {tilemap.transform.rotation}");
            
            // Check if tiles are actually visible
            int visibleTileCount = 0;
            foreach (Vector3Int pos in tilemap.cellBounds.allPositionsWithin)
            {
                if (tilemap.HasTile(pos))
                {
                    visibleTileCount++;
                    if (visibleTileCount <= 5) // Show first 5 tiles
                    {
                        Vector3 worldPos = tilemap.GetCellCenterWorld(pos);
                        Debug.Log($"[TilemapInteractionManager] Tile at {pos}: world pos {worldPos}");
                    }
                }
            }
            Debug.Log($"[TilemapInteractionManager] Total visible tiles: {visibleTileCount}");
        }
        
        // Check grid setup
        if (grid != null)
        {
            Debug.Log($"[TilemapInteractionManager] Grid setup:");
            Debug.Log($"[TilemapInteractionManager]   - Grid position: {grid.transform.position}");
            Debug.Log($"[TilemapInteractionManager]   - Grid scale: {grid.transform.localScale}");
            Debug.Log($"[TilemapInteractionManager]   - Grid rotation: {grid.transform.rotation}");
            Debug.Log($"[TilemapInteractionManager]   - Cell size: {grid.cellSize}");
            Debug.Log($"[TilemapInteractionManager]   - Cell layout: {grid.cellLayout}");
            Debug.Log($"[TilemapInteractionManager]   - Cell gap: {grid.cellGap}");
            Debug.Log($"[TilemapInteractionManager]   - Cell swizzle: {grid.cellSwizzle}");
        }
        
        // Check camera setup
        if (mapCamera != null)
        {
            Debug.Log($"[TilemapInteractionManager] Camera setup:");
            Debug.Log($"[TilemapInteractionManager]   - Camera position: {mapCamera.transform.position}");
            Debug.Log($"[TilemapInteractionManager]   - Camera rotation: {mapCamera.transform.rotation}");
            Debug.Log($"[TilemapInteractionManager]   - Orthographic size: {mapCamera.orthographicSize}");
            Debug.Log($"[TilemapInteractionManager]   - Aspect ratio: {mapCamera.aspect}");
            
            // Calculate camera view bounds
            float cameraHeight = mapCamera.orthographicSize * 2;
            float cameraWidth = cameraHeight * mapCamera.aspect;
            Vector3 cameraCenter = mapCamera.transform.position;
            
            Debug.Log($"[TilemapInteractionManager] Camera view bounds:");
            Debug.Log($"[TilemapInteractionManager]   - Center: {cameraCenter}");
            Debug.Log($"[TilemapInteractionManager]   - Width: {cameraWidth}");
            Debug.Log($"[TilemapInteractionManager]   - Height: {cameraHeight}");
            Debug.Log($"[TilemapInteractionManager]   - Left: {cameraCenter.x - cameraWidth/2}");
            Debug.Log($"[TilemapInteractionManager]   - Right: {cameraCenter.x + cameraWidth/2}");
            Debug.Log($"[TilemapInteractionManager]   - Bottom: {cameraCenter.y - cameraHeight/2}");
            Debug.Log($"[TilemapInteractionManager]   - Top: {cameraCenter.y + cameraHeight/2}");
        }
        
        // Check selection indicator
        if (selectionIndicator != null)
        {
            Debug.Log($"[TilemapInteractionManager] Selection indicator:");
            Debug.Log($"[TilemapInteractionManager]   - Position: {selectionIndicator.transform.position}");
            Debug.Log($"[TilemapInteractionManager]   - Scale: {selectionIndicator.transform.localScale}");
            Debug.Log($"[TilemapInteractionManager]   - Active: {selectionIndicator.activeInHierarchy}");
            
            SpriteRenderer renderer = selectionIndicator.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                Debug.Log($"[TilemapInteractionManager]   - Sprite: {renderer.sprite}");
                Debug.Log($"[TilemapInteractionManager]   - Color: {renderer.color}");
                Debug.Log($"[TilemapInteractionManager]   - Sorting order: {renderer.sortingOrder}");
            }
        }
        else
        {
            Debug.LogWarning("[TilemapInteractionManager] ⚠️ Selection indicator is null!");
        }
        
        // Test selection positioning
        Debug.Log("[TilemapInteractionManager] ===== TESTING SELECTION POSITIONING =====");
        Debug.Log("[TilemapInteractionManager] Click on a tile and check if the selection indicator appears at the correct position");
        
        // Test coordinate conversion
        if (grid != null && tilemap != null)
        {
            Vector3Int testPos = new Vector3Int(0, 0, 0);
            Vector3 worldPos = grid.GetCellCenterWorld(testPos);
            Vector3Int convertedPos = grid.WorldToCell(worldPos);
            
            Debug.Log($"[TilemapInteractionManager] Coordinate conversion test:");
            Debug.Log($"[TilemapInteractionManager]   - Grid pos {testPos} -> World pos {worldPos}");
            Debug.Log($"[TilemapInteractionManager]   - World pos {worldPos} -> Grid pos {convertedPos}");
            
            if (testPos != convertedPos)
            {
                Debug.LogWarning("[TilemapInteractionManager] ⚠️ Coordinate conversion mismatch!");
            }
        }
        
        Debug.Log("[TilemapInteractionManager] ===== FIX SUGGESTIONS =====");
        Debug.Log("[TilemapInteractionManager] 1. If tiles look wrong: Check grid cell size and tilemap scale");
        Debug.Log("[TilemapInteractionManager] 2. If selection is off: Check selection indicator scale and positioning");
        Debug.Log("[TilemapInteractionManager] 3. If camera view is wrong: Adjust camera position and orthographic size");
        Debug.Log("[TilemapInteractionManager] 4. If tiles are missing: Check tilemap bounds and camera culling");
    }

    [ContextMenu("Fix Camera and Grid Positioning")]
    public void FixCameraAndGridPositioning()
    {
        Debug.Log("[TilemapInteractionManager] ===== FIXING CAMERA AND GRID POSITIONING =====");
        
        // Fix grid scale
        if (grid != null)
        {
            Vector3 currentScale = grid.transform.localScale;
            if (currentScale != Vector3.one)
            {
                Debug.Log($"[TilemapInteractionManager] Fixing grid scale from {currentScale} to (1, 1, 1)");
                grid.transform.localScale = Vector3.one;
            }
            else
            {
                Debug.Log("[TilemapInteractionManager] Grid scale is already correct");
            }
        }
        
        // Fix camera position to center on tilemap
        if (mapCamera != null && tilemap != null)
        {
            Bounds tilemapBounds = tilemap.localBounds;
            Vector3 tilemapCenter = tilemap.transform.TransformPoint(tilemapBounds.center);
            
            // Keep the camera at the same Z position but center it on the tilemap
            Vector3 newCameraPos = new Vector3(tilemapCenter.x, tilemapCenter.y, mapCamera.transform.position.z);
            
            if (mapCamera.transform.position != newCameraPos)
            {
                Debug.Log($"[TilemapInteractionManager] Moving camera from {mapCamera.transform.position} to {newCameraPos}");
                mapCamera.transform.position = newCameraPos;
            }
            else
            {
                Debug.Log("[TilemapInteractionManager] Camera position is already correct");
            }
            
            // Adjust orthographic size to fit the tilemap
            float tilemapHeight = tilemapBounds.size.y;
            float tilemapWidth = tilemapBounds.size.x;
            float aspectRatio = mapCamera.aspect;
            
            // Calculate the required orthographic size to fit the tilemap
            float heightBasedSize = tilemapHeight / 2f;
            float widthBasedSize = (tilemapWidth / aspectRatio) / 2f;
            float requiredSize = Mathf.Max(heightBasedSize, widthBasedSize) * 1.1f; // 10% margin
            
            if (Mathf.Abs(mapCamera.orthographicSize - requiredSize) > 0.1f)
            {
                Debug.Log($"[TilemapInteractionManager] Adjusting orthographic size from {mapCamera.orthographicSize} to {requiredSize}");
                mapCamera.orthographicSize = requiredSize;
            }
            else
            {
                Debug.Log("[TilemapInteractionManager] Orthographic size is already correct");
            }
        }
        
        // Update collider bounds
        UpdateColliderBounds();
        
        Debug.Log("[TilemapInteractionManager] ===== POSITIONING FIX COMPLETE =====");
        Debug.Log("[TilemapInteractionManager] 1. Grid scale has been set to (1, 1, 1)");
        Debug.Log("[TilemapInteractionManager] 2. Camera has been positioned to center on tilemap");
        Debug.Log("[TilemapInteractionManager] 3. Orthographic size has been adjusted to fit tilemap");
        Debug.Log("[TilemapInteractionManager] 4. Collider bounds have been updated");
        Debug.Log("[TilemapInteractionManager] Test the tilemap now - tiles should appear correctly and selection should be accurate");
    }

    [ContextMenu("Recreate Hexagonal Selection Indicator")]
    public void RecreateHexagonalSelectionIndicator()
    {
        Debug.Log("[TilemapInteractionManager] ===== RECREATING HEXAGONAL SELECTION INDICATOR =====");
        
        // Destroy existing selection indicator
        if (selectionIndicator != null)
        {
            Debug.Log("[TilemapInteractionManager] Destroying existing selection indicator");
            DestroyImmediate(selectionIndicator);
            selectionIndicator = null;
        }
        
        // Create new hexagonal selection indicator
        CreateSelectionIndicator();
        
        Debug.Log("[TilemapInteractionManager] ===== HEXAGONAL SELECTION INDICATOR RECREATED =====");
        Debug.Log("[TilemapInteractionManager] The selection indicator is now hexagonal and should properly align with hex tiles");
        Debug.Log("[TilemapInteractionManager] Test by clicking on tiles - the yellow hexagon should now match the tile shape");
    }

    [ContextMenu("Test Selection Positioning")]
    public void TestSelectionPositioning()
    {
        Debug.Log("[TilemapInteractionManager] ===== TESTING SELECTION POSITIONING =====");
        
        if (tilemap == null || grid == null)
        {
            Debug.LogError("[TilemapInteractionManager] Tilemap or Grid is null!");
            return;
        }
        
        // Find a tile to test with
        Vector3Int testPosition = Vector3Int.zero;
        bool foundTile = false;
        
        foreach (Vector3Int pos in tilemap.cellBounds.allPositionsWithin)
        {
            if (tilemap.HasTile(pos))
            {
                testPosition = pos;
                foundTile = true;
                break;
            }
        }
        
        if (!foundTile)
        {
            Debug.LogError("[TilemapInteractionManager] No tiles found to test with!");
            return;
        }
        
        Debug.Log($"[TilemapInteractionManager] Testing selection positioning at grid position: {testPosition}");
        
        // Test different positioning methods
        Vector3 method1 = grid.GetCellCenterWorld(testPosition);
        Vector3 method2 = grid.CellToWorld(testPosition);
        Vector3 cellSize = grid.cellSize;
        Vector3 method3 = method2 + new Vector3(cellSize.x * 0.5f, cellSize.y * 0.5f, 0f);
        
        Debug.Log($"[TilemapInteractionManager] Method 1 (GetCellCenterWorld): {method1}");
        Debug.Log($"[TilemapInteractionManager] Method 2 (CellToWorld): {method2}");
        Debug.Log($"[TilemapInteractionManager] Method 3 (CellToWorld + offset): {method3}");
        
        // Test the selection
        SelectTile(testPosition);
        
        Debug.Log("[TilemapInteractionManager] ===== POSITIONING TEST COMPLETE =====");
        Debug.Log("[TilemapInteractionManager] Check if the selection indicator is properly centered on the tile");
        Debug.Log("[TilemapInteractionManager] If not centered, we may need to adjust the positioning offset");
    }

    [ContextMenu("Fine-tune Selection Indicator")]
    public void FineTuneSelectionIndicator()
    {
        Debug.Log("[TilemapInteractionManager] ===== FINE-TUNING SELECTION INDICATOR =====");
        
        if (selectionIndicator == null)
        {
            Debug.LogError("[TilemapInteractionManager] Selection indicator is null!");
            return;
        }
        
        if (grid == null)
        {
            Debug.LogError("[TilemapInteractionManager] Grid is null!");
            return;
        }
        
        // Get current settings
        Debug.Log($"[TilemapInteractionManager] Current selection indicator settings:");
        Debug.Log($"[TilemapInteractionManager]   - Position: {selectionIndicator.transform.position}");
        Debug.Log($"[TilemapInteractionManager]   - Rotation: {selectionIndicator.transform.rotation.eulerAngles}");
        Debug.Log($"[TilemapInteractionManager]   - Scale: {selectionIndicator.transform.localScale}");
        
        // Get grid settings
        Debug.Log($"[TilemapInteractionManager] Grid settings:");
        Debug.Log($"[TilemapInteractionManager]   - Position: {grid.transform.position}");
        Debug.Log($"[TilemapInteractionManager]   - Rotation: {grid.transform.rotation.eulerAngles}");
        Debug.Log($"[TilemapInteractionManager]   - Scale: {grid.transform.localScale}");
        Debug.Log($"[TilemapInteractionManager]   - Cell size: {grid.cellSize}");
        Debug.Log($"[TilemapInteractionManager]   - Cell layout: {grid.cellLayout}");
        
        // Test positioning with a sample tile
        Vector3Int testPos = Vector3Int.zero;
        bool foundTile = false;
        
        foreach (Vector3Int pos in tilemap.cellBounds.allPositionsWithin)
        {
            if (tilemap.HasTile(pos))
            {
                testPos = pos;
                foundTile = true;
                break;
            }
        }
        
        if (foundTile)
        {
            Vector3 cellCenter = grid.GetCellCenterWorld(testPos);
            Debug.Log($"[TilemapInteractionManager] Test tile at {testPos} -> Cell center: {cellCenter}");
            
            // Position the indicator at the test position
            selectionIndicator.transform.position = cellCenter;
            selectionIndicator.transform.rotation = grid.transform.rotation;
            selectionIndicator.SetActive(true);
            
            Debug.Log($"[TilemapInteractionManager] Positioned indicator at: {cellCenter}");
            Debug.Log($"[TilemapInteractionManager] Set rotation to: {grid.transform.rotation.eulerAngles}");
        }
        
        Debug.Log("[TilemapInteractionManager] ===== FINE-TUNING COMPLETE =====");
                 Debug.Log("[TilemapInteractionManager] Check if the selection indicator is now properly aligned");
         Debug.Log("[TilemapInteractionManager] If still misaligned, we may need to adjust the hexagon orientation");
     }
     
     /// <summary>
     /// Normalizes the scale to prevent oversized selection indicators
     /// </summary>
     private Vector3 NormalizeScale(Vector3 scale)
     {
         Vector3 normalizedScale = scale;
         
         // If any component exceeds the maximum scale value, normalize it
         if (Mathf.Abs(scale.x) > maxScaleValue || Mathf.Abs(scale.y) > maxScaleValue)
         {
             float maxComponent = Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
             float scaleFactor = maxScaleValue / maxComponent;
             
             normalizedScale = new Vector3(
                 scale.x * scaleFactor,
                 scale.y * scaleFactor,
                 scale.z
             );
             
             Debug.Log($"[TilemapInteractionManager] Normalized scale from {scale} to {normalizedScale} (max: {maxScaleValue})");
         }
         
         return normalizedScale;
     }
 }  