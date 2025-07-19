using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;
using System;

/// <summary>
/// Handles tile selection and interaction for Unity's Tilemap system
/// </summary>
public class TilemapInteractionManager : MonoBehaviour, IPointerClickHandler
{
    [Header("Tilemap References")]
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private Grid grid;
    [SerializeField] private Camera mapCamera;
    
    [Header("Selection Settings")]
    [SerializeField] private Color selectedColor = Color.yellow;
    [SerializeField] private Color hoverColor = Color.cyan;
    [SerializeField] private float highlightIntensity = 0.3f;
    [SerializeField] private GameObject selectionIndicator;
    
    [Header("Tile Information")]
    [SerializeField] private TileBase[] tileTypes;
    [SerializeField] private TileType[] tileTypeMapping;
    
    private Vector3Int selectedTilePosition;
    private bool isSelected = false;
    private Color originalTileColor;
    
    public event Action<Vector3Int, TileBase> OnTileSelected;
    public event Action<Vector3Int, TileBase> OnTileHovered;
    public event Action OnTileUnhovered;
    
    public Vector3Int SelectedTilePosition => selectedTilePosition;
    public bool IsSelected => isSelected;
    
    private void Awake()
    {
        if (tilemap == null)
            tilemap = GetComponent<Tilemap>();
            
        if (grid == null)
            grid = GetComponentInParent<Grid>();
            
        if (mapCamera == null)
            mapCamera = Camera.main;
            
        // Create selection indicator
        CreateSelectionIndicator();
    }
    
    private void CreateSelectionIndicator()
    {
        if (selectionIndicator != null) return;
        
        GameObject indicator = new GameObject("SelectionIndicator");
        indicator.transform.SetParent(transform);
        indicator.transform.localPosition = Vector3.zero;
        indicator.transform.localScale = Vector3.one * 1.1f;
        
        SpriteRenderer indicatorRenderer = indicator.AddComponent<SpriteRenderer>();
        indicatorRenderer.color = new Color(selectedColor.r, selectedColor.g, selectedColor.b, highlightIntensity);
        indicatorRenderer.sortingOrder = 10; // Above tiles
        
        selectionIndicator = indicator;
        selectionIndicator.SetActive(false);
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        Vector3 worldPosition = mapCamera.ScreenToWorldPoint(eventData.position);
        Vector3Int gridPosition = grid.WorldToCell(worldPosition);
        
        if (tilemap.HasTile(gridPosition))
        {
            SelectTile(gridPosition);
        }
    }
    
    private void Update()
    {
        // Handle hover effects
        Vector3 mouseWorldPosition = mapCamera.ScreenToWorldPoint(Input.mousePosition);
        Vector3Int hoverGridPosition = grid.WorldToCell(mouseWorldPosition);
        
        if (tilemap.HasTile(hoverGridPosition))
        {
            if (hoverGridPosition != selectedTilePosition)
            {
                OnTileHovered?.Invoke(hoverGridPosition, tilemap.GetTile(hoverGridPosition));
            }
        }
        else
        {
            OnTileUnhovered?.Invoke();
        }
    }
    
    public void SelectTile(Vector3Int gridPosition)
    {
        if (!tilemap.HasTile(gridPosition)) return;
        
        // Deselect previous tile
        if (isSelected)
        {
            DeselectTile();
        }
        
        selectedTilePosition = gridPosition;
        isSelected = true;
        
        // Update selection indicator
        Vector3 worldPosition = grid.CellToWorld(gridPosition);
        selectionIndicator.transform.position = worldPosition;
        selectionIndicator.SetActive(true);
        
        // Get tile data
        TileBase tile = tilemap.GetTile(gridPosition);
        
        Debug.Log($"[TilemapInteractionManager] Tile selected at {gridPosition}: {tile?.name}");
        OnTileSelected?.Invoke(gridPosition, tile);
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
} 