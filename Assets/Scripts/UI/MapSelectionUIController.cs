using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Bridges map tile selection events to the info overlay UI.
/// Supports both object-per-tile selection (HexTileSelector) and Tilemap-based selection (TilemapInteractionManager).
/// Attach this to a coordinator GameObject in the Explore Map scene.
/// </summary>
public class MapSelectionUIController : MonoBehaviour
{
    [Header("Optional References")]
    [SerializeField] private TilemapInteractionManager tilemapInteractionManager;
    [SerializeField] private MapTileInfoUI tileInfoUI;

    private void Awake()
    {
        if (tileInfoUI == null)
            tileInfoUI = FindFirstObjectByType<MapTileInfoUI>(FindObjectsInactive.Include);

        if (tilemapInteractionManager == null)
            tilemapInteractionManager = FindFirstObjectByType<TilemapInteractionManager>();

        if (tileInfoUI != null)
        {
            tileInfoUI.OnOpened += () => Debug.Log("[MapSelectionUIController] Tile info panel opened");
            tileInfoUI.OnClosed += () => Debug.Log("[MapSelectionUIController] Tile info panel closed");
        }
        
        // Ensure we don't have duplicate event subscriptions
        Debug.Log("[MapSelectionUIController] Awake - checking for duplicate subscriptions");
    }

    private void OnEnable()
    {
        // Subscribe to TilemapInteractionManager events if present
        if (tilemapInteractionManager != null)
        {
            // Unsubscribe first to prevent duplicate subscriptions
            tilemapInteractionManager.OnTileSelected -= HandleTilemapTileSelected;
            tilemapInteractionManager.OnTileSelected += HandleTilemapTileSelected;
            Debug.Log("[MapSelectionUIController] Subscribed to TilemapInteractionManager tile selection events");
        }

        // Subscribe to any existing HexTileSelectors in scene
        SubscribeToAllHexTileSelectors();
    }

    private void OnDisable()
    {
        if (tilemapInteractionManager != null)
        {
            tilemapInteractionManager.OnTileSelected -= HandleTilemapTileSelected;
        }

        UnsubscribeFromAllHexTileSelectors();
    }

    private void SubscribeToAllHexTileSelectors()
    {
        var selectors = FindObjectsByType<HexTileSelector>(FindObjectsSortMode.None);
        foreach (var selector in selectors)
        {
            selector.OnTileSelected += HandleHexTileSelected;
        }
    }

    private void UnsubscribeFromAllHexTileSelectors()
    {
        var selectors = FindObjectsByType<HexTileSelector>(FindObjectsSortMode.None);
        foreach (var selector in selectors)
        {
            selector.OnTileSelected -= HandleHexTileSelected;
        }
    }

    private void HandleHexTileSelected(HexTileSelector selector)
    {
        if (tileInfoUI == null) return;
        tileInfoUI.ShowForHexTile(selector);
    }

    private void HandleTilemapTileSelected(Vector3Int gridPos, TileBase tile)
    {
        if (tileInfoUI == null) return;
        tileInfoUI.ShowForGridPosition(gridPos, tile);
    }
}

