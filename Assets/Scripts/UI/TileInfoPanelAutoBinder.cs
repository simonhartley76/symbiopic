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
            existing = panel.AddComponent<MapTileInfoUI>();
            Debug.Log("[TileInfoPanelAutoBinder] Added MapTileInfoUI to TileInfoPanel.");
        }
        else
        {
            Debug.Log("[TileInfoPanelAutoBinder] MapTileInfoUI already present on TileInfoPanel.");
        }

        // If the panel was visible before adding, restore visibility at end of frame
        if (wasActive && existing != null)
        {
            existing.StartCoroutine(RestoreVisibilityNextFrame(panel));
        }
    }

    private static IEnumerator RestoreVisibilityNextFrame(GameObject panel)
    {
        // Wait a frame so Awake() on MapTileInfoUI can run
        yield return null;
        if (panel != null)
        {
            panel.SetActive(true);
            Debug.Log("[TileInfoPanelAutoBinder] Restored TileInfoPanel visibility.");
        }
    }
}


