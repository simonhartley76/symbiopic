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

    private bool hasSubscribed = false;

    private void Awake()
    {
        if (tileInfoUI == null)
            tileInfoUI = FindFirstObjectByType<MapTileInfoUI>(FindObjectsInactive.Include);

        if (tilemapInteractionManager == null)
            tilemapInteractionManager = FindFirstObjectByType<TilemapInteractionManager>();
    }

    private void Start()
    {
        // Wait one frame to ensure all HexTileSelectors are properly initialized
        Debug.Log("[MapSelectionUIController] Start called, beginning delayed subscription");
        StartCoroutine(DelayedSubscription());
    }

    private void OnEnable()
    {
        // Only resubscribe if we haven't already subscribed
        if (Application.isPlaying && !hasSubscribed)
        {
            Debug.Log("[MapSelectionUIController] OnEnable called, resubscribing to events");
            StartCoroutine(DelayedSubscription());
        }
    }

    private System.Collections.IEnumerator DelayedSubscription()
    {
        yield return null; // Wait one frame
        
        Debug.Log("[MapSelectionUIController] DelayedSubscription running, subscribing to events");
        
        // Unsubscribe first to prevent duplicates
        if (tilemapInteractionManager != null)
        {
            tilemapInteractionManager.OnTileSelected -= HandleTilemapTileSelected;
            tilemapInteractionManager.OnTileSelected += HandleTilemapTileSelected;
            Debug.Log("[MapSelectionUIController] Subscribed to TilemapInteractionManager.OnTileSelected");
        }
        else
        {
            Debug.LogWarning("[MapSelectionUIController] tilemapInteractionManager is null!");
        }
        
        SubscribeToAllHexTileSelectors();
        
        hasSubscribed = true;
        Debug.Log("[MapSelectionUIController] Event subscription complete, hasSubscribed set to true");
    }

    private void OnDisable()
    {
        if (tilemapInteractionManager != null)
        {
            tilemapInteractionManager.OnTileSelected -= HandleTilemapTileSelected;
        }

        UnsubscribeFromAllHexTileSelectors();
        
        hasSubscribed = false;
        Debug.Log("[MapSelectionUIController] OnDisable called, hasSubscribed reset to false");
    }

    private void SubscribeToAllHexTileSelectors()
    {
        var selectors = FindObjectsByType<HexTileSelector>(FindObjectsSortMode.None);
        foreach (var selector in selectors)
        {
            if (selector != null)
            {
                // Unsubscribe first to prevent duplicates
                selector.OnTileSelected -= HandleHexTileSelected;
                selector.OnTileSelected += HandleHexTileSelected;
            }
        }
    }

    private void UnsubscribeFromAllHexTileSelectors()
    {
        var selectors = FindObjectsByType<HexTileSelector>(FindObjectsSortMode.None);
        foreach (var selector in selectors)
        {
            if (selector != null)
            {
                selector.OnTileSelected -= HandleHexTileSelected;
            }
        }
    }

    private void HandleHexTileSelected(HexTileSelector selector)
    {
        if (tileInfoUI == null) return;
        tileInfoUI.ShowForHexTile(selector);
    }

    private void HandleTilemapTileSelected(Vector3Int gridPos, TileBase tile)
    {
        Debug.Log($"[MapSelectionUIController] HandleTilemapTileSelected called with gridPos: {gridPos}, tile: {tile?.name ?? "null"}");
        if (tileInfoUI == null) 
        {
            Debug.LogWarning("[MapSelectionUIController] tileInfoUI is null, cannot show tile info");
            return;
        }
        Debug.Log("[MapSelectionUIController] Calling tileInfoUI.ShowForGridPosition");
        tileInfoUI.ShowForGridPosition(gridPos, tile);
    }
}

