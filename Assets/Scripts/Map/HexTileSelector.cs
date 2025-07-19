using UnityEngine;
using UnityEngine.EventSystems;
using System;

/// <summary>
/// Handles hex tile selection and highlighting
/// </summary>
public class HexTileSelector : MonoBehaviour, IPointerClickHandler
{
    [Header("Selection Settings")]
    [SerializeField] private Color selectedColor = Color.yellow;
    [SerializeField] private Color hoverColor = Color.cyan;
    [SerializeField] private float highlightIntensity = 0.3f;
    [SerializeField] private GameObject selectionIndicator;
    
    [Header("Tile Information")]
    [SerializeField] private SpriteRenderer tileRenderer;
    [SerializeField] private Tile tileData;
    
    private Color originalColor;
    private bool isSelected = false;
    private bool isHovered = false;
    
    public event Action<HexTileSelector> OnTileSelected;
    public event Action<HexTileSelector> OnTileHovered;
    public event Action<HexTileSelector> OnTileUnhovered;
    
    public Tile TileData => tileData;
    public bool IsSelected => isSelected;
    public Vector3Int GridPosition { get; private set; }
    
    private void Awake()
    {
        if (tileRenderer == null)
            tileRenderer = GetComponent<SpriteRenderer>();
            
        if (tileData == null)
            tileData = GetComponent<Tile>();
            
        if (tileRenderer != null)
            originalColor = tileRenderer.color;
            
        // Create selection indicator if not assigned
        if (selectionIndicator == null)
        {
            CreateSelectionIndicator();
        }
        
        // Get grid position
        Grid grid = GetComponentInParent<Grid>();
        if (grid != null)
        {
            GridPosition = grid.WorldToCell(transform.position);
        }
    }
    
    private void CreateSelectionIndicator()
    {
        GameObject indicator = new GameObject("SelectionIndicator");
        indicator.transform.SetParent(transform);
        indicator.transform.localPosition = Vector3.zero;
        indicator.transform.localScale = Vector3.one * 1.1f; // Slightly larger than tile
        
        SpriteRenderer indicatorRenderer = indicator.AddComponent<SpriteRenderer>();
        indicatorRenderer.sprite = tileRenderer?.sprite;
        indicatorRenderer.color = new Color(selectedColor.r, selectedColor.g, selectedColor.b, highlightIntensity);
        indicatorRenderer.sortingOrder = tileRenderer != null ? tileRenderer.sortingOrder + 1 : 1;
        
        selectionIndicator = indicator;
        selectionIndicator.SetActive(false);
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log($"[HexTileSelector] Tile clicked at grid position: {GridPosition}");
        SelectTile();
    }
    
    private void OnMouseEnter()
    {
        if (!isSelected)
        {
            SetHovered(true);
        }
    }
    
    private void OnMouseExit()
    {
        if (!isSelected)
        {
            SetHovered(false);
        }
    }
    
    public void SelectTile()
    {
        // Deselect all other tiles first
        HexTileSelector[] allTiles = FindObjectsByType<HexTileSelector>(FindObjectsSortMode.None);
        foreach (var tile in allTiles)
        {
            if (tile != this)
            {
                tile.DeselectTile();
            }
        }
        
        isSelected = true;
        UpdateVisuals();
        OnTileSelected?.Invoke(this);
        
        Debug.Log($"[HexTileSelector] Tile selected at {GridPosition}");
    }
    
    public void DeselectTile()
    {
        isSelected = false;
        isHovered = false;
        UpdateVisuals();
    }
    
    private void SetHovered(bool hovered)
    {
        if (isSelected) return; // Don't show hover effect on selected tiles
        
        isHovered = hovered;
        UpdateVisuals();
        
        if (hovered)
            OnTileHovered?.Invoke(this);
        else
            OnTileUnhovered?.Invoke(this);
    }
    
    private void UpdateVisuals()
    {
        if (tileRenderer == null) return;
        
        if (isSelected)
        {
            tileRenderer.color = Color.Lerp(originalColor, selectedColor, highlightIntensity);
            if (selectionIndicator != null)
                selectionIndicator.SetActive(true);
        }
        else if (isHovered)
        {
            tileRenderer.color = Color.Lerp(originalColor, hoverColor, highlightIntensity);
            if (selectionIndicator != null)
                selectionIndicator.SetActive(false);
        }
        else
        {
            tileRenderer.color = originalColor;
            if (selectionIndicator != null)
                selectionIndicator.SetActive(false);
        }
    }
    
    /// <summary>
    /// Get tile information for display
    /// </summary>
    public string GetTileInfo()
    {
        if (tileData == null) return "Unknown Tile";
        
        return $"Type: {tileData.tileType}\nEnergy Cost: {tileData.energyCost}\nHas Encounter: {tileData.hasEncounter}";
    }
    
    /// <summary>
    /// Set the tile data
    /// </summary>
    public void SetTileData(Tile data)
    {
        tileData = data;
    }
} 