using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Ensures the Tile Info panel has a MapTileInfoUI component at runtime so
/// its Battle and Close buttons get listeners even if not wired in the scene.
/// </summary>
public class TileInfoPanelAutoBinder : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsurePanelBound()
    {
        // NEW: Check if we already have MapTileInfoUI components in the scene
        var existingComponents = Object.FindObjectsByType<MapTileInfoUI>(FindObjectsSortMode.None);
        if (existingComponents.Length > 0)
        {
            Debug.Log($"[TileInfoPanelAutoBinder] Found {existingComponents.Length} existing MapTileInfoUI components. Skipping auto-bind to prevent duplicates.");
            return;
        }
        
        var panel = GameObject.Find("TileInfoPanel");
        if (panel == null)
        {
            Debug.Log("[TileInfoPanelAutoBinder] No GameObject named 'TileInfoPanel' found. Skipping auto-bind.");
            return;
        }

        var existing = panel.GetComponent<MapTileInfoUI>();
        bool wasActive = panel.activeSelf;

        if (existing == null)
        {
            // NEW: Only add if the panel is active and we don't have any other MapTileInfoUI components
            if (panel.activeInHierarchy)
            {
                existing = panel.AddComponent<MapTileInfoUI>();
                Debug.Log("[TileInfoPanelAutoBinder] Added MapTileInfoUI to TileInfoPanel.");
            }
            else
            {
                Debug.Log("[TileInfoPanelAutoBinder] TileInfoPanel is inactive. Skipping auto-bind.");
                return;
            }
        }
        else
        {
            Debug.Log("[TileInfoPanelAutoBinder] MapTileInfoUI already present on TileInfoPanel.");
        }

        // If the panel was visible before adding, restore visibility at end of frame
        if (wasActive && existing != null && panel.activeInHierarchy)
        {
            // NEW: Check if the GameObject is still active before starting coroutine
            if (panel != null && panel.activeInHierarchy)
            {
                existing.StartCoroutine(RestoreVisibilityNextFrame(panel));
            }
        }
    }

    private static IEnumerator RestoreVisibilityNextFrame(GameObject panel)
    {
        // Wait a frame so Awake() on MapTileInfoUI can run
        yield return null;
        if (panel != null && panel.activeInHierarchy)
        {
            panel.SetActive(true);
            Debug.Log("[TileInfoPanelAutoBinder] Restored TileInfoPanel visibility.");
        }
    }
}


