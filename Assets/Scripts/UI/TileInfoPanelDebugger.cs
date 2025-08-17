using UnityEngine;
using System.Linq;

/// <summary>
/// Debug script to help identify and fix tile info panel issues in the ExploreMap scene.
/// Attach this to any GameObject in the scene and use the context menu options.
/// </summary>
public class TileInfoPanelDebugger : MonoBehaviour
{
    [Header("Debug Info")]
    [SerializeField] private bool showDebugInfo = true;
    
    private void Start()
    {
        if (showDebugInfo)
        {
            Debug.Log("[TileInfoPanelDebugger] Started - use context menu to debug tile info panel issues");
            CheckForIssues();
        }
    }
    
    [ContextMenu("Check for Issues")]
    public void CheckForIssues()
    {
        Debug.Log("[TileInfoPanelDebugger] ===== CHECKING FOR TILE INFO PANEL ISSUES =====");
        
        // Check for duplicate MapTileInfoUI components
        var allTileInfoUIs = FindObjectsByType<MapTileInfoUI>(FindObjectsSortMode.None);
        Debug.Log($"[TileInfoPanelDebugger] Found {allTileInfoUIs.Length} MapTileInfoUI components");
        
        if (allTileInfoUIs.Length > 1)
        {
            Debug.LogWarning($"[TileInfoPanelDebugger] ISSUE: Found {allTileInfoUIs.Length} MapTileInfoUI components!");
            for (int i = 0; i < allTileInfoUIs.Length; i++)
            {
                var component = allTileInfoUIs[i];
                Debug.LogWarning($"[TileInfoPanelDebugger] Component {i}: {component.name} on {component.gameObject.name} (Active: {component.gameObject.activeInHierarchy})");
            }
        }
        
        // Check for duplicate TileInfoPanel GameObjects
        var allTileInfoPanels = FindObjectsByType<GameObject>(FindObjectsSortMode.None)
            .Where(go => go.name.Contains("TileInfoPanel") || go.name.Contains("Tile Info"))
            .ToArray();
        Debug.Log($"[TileInfoPanelDebugger] Found {allTileInfoPanels.Length} TileInfoPanel GameObjects");
        
        if (allTileInfoPanels.Length > 1)
        {
            Debug.LogWarning($"[TileInfoPanelDebugger] ISSUE: Found {allTileInfoPanels.Length} TileInfoPanel GameObjects!");
            for (int i = 0; i < allTileInfoPanels.Length; i++)
            {
                var panel = allTileInfoPanels[i];
                Debug.LogWarning($"[TileInfoPanelDebugger] Panel {i}: {panel.name} (Active: {panel.activeInHierarchy})");
            }
        }
        
        // Check for visible panels
        var visiblePanels = allTileInfoPanels.Where(go => go.activeInHierarchy).ToArray();
        Debug.Log($"[TileInfoPanelDebugger] Found {visiblePanels.Length} visible TileInfoPanel GameObjects");
        
        if (visiblePanels.Length > 1)
        {
            Debug.LogWarning($"[TileInfoPanelDebugger] ISSUE: Found {visiblePanels.Length} visible TileInfoPanel GameObjects!");
        }
        
        // Check for TileInfoPanelAutoBinder
        var autoBinder = FindFirstObjectByType<TileInfoPanelAutoBinder>();
        if (autoBinder != null)
        {
            Debug.Log($"[TileInfoPanelDebugger] Found TileInfoPanelAutoBinder on: {autoBinder.gameObject.name}");
        }
        else
        {
            Debug.Log("[TileInfoPanelDebugger] No TileInfoPanelAutoBinder found");
        }
        
        Debug.Log("[TileInfoPanelDebugger] ===== ISSUE CHECK COMPLETE =====");
    }
    
    [ContextMenu("Fix All Issues")]
    public void FixAllIssues()
    {
        Debug.Log("[TileInfoPanelDebugger] ===== FIXING ALL TILE INFO PANEL ISSUES =====");
        
        // First, check for issues
        CheckForIssues();
        
        // Find all MapTileInfoUI components
        var allTileInfoUIs = FindObjectsByType<MapTileInfoUI>(FindObjectsSortMode.None);
        
        if (allTileInfoUIs.Length > 1)
        {
            Debug.LogWarning($"[TileInfoPanelDebugger] Fixing {allTileInfoUIs.Length} MapTileInfoUI components...");
            
            // Keep only the first one, remove all others
            for (int i = 1; i < allTileInfoUIs.Length; i++)
            {
                Debug.LogWarning($"[TileInfoPanelDebugger] Removing duplicate MapTileInfoUI component on {allTileInfoUIs[i].gameObject.name}");
                DestroyImmediate(allTileInfoUIs[i]);
            }
        }
        
        // Find all TileInfoPanel GameObjects
        var allTileInfoPanels = FindObjectsByType<GameObject>(FindObjectsSortMode.None)
            .Where(go => go.name.Contains("TileInfoPanel") || go.name.Contains("Tile Info"))
            .ToArray();
            
        if (allTileInfoPanels.Length > 1)
        {
            Debug.LogWarning($"[TileInfoPanelDebugger] Fixing {allTileInfoPanels.Length} TileInfoPanel GameObjects...");
            
            // Keep only the first one, disable the rest
            for (int i = 1; i < allTileInfoPanels.Length; i++)
            {
                Debug.LogWarning($"[TileInfoPanelDebugger] Disabling duplicate TileInfoPanel GameObject: {allTileInfoPanels[i].name}");
                allTileInfoPanels[i].SetActive(false);
            }
        }
        
        // Hide all visible panels
        var visiblePanels = allTileInfoPanels.Where(go => go.activeInHierarchy).ToArray();
        foreach (var panel in visiblePanels)
        {
            Debug.Log($"[TileInfoPanelDebugger] Hiding panel: {panel.name}");
            panel.SetActive(false);
        }
        
        // Ensure the remaining MapTileInfoUI is properly initialized
        var remainingTileInfoUI = FindFirstObjectByType<MapTileInfoUI>();
        if (remainingTileInfoUI != null)
        {
            Debug.Log("[TileInfoPanelDebugger] Ensuring remaining MapTileInfoUI is properly initialized");
            remainingTileInfoUI.SendMessage("ForceHidePanel", SendMessageOptions.DontRequireReceiver);
        }
        
        Debug.Log("[TileInfoPanelDebugger] ===== ALL ISSUES FIXED =====");
        
        // Check again to confirm fixes
        CheckForIssues();
    }
    
    [ContextMenu("Hide All Panels")]
    public void HideAllPanels()
    {
        Debug.Log("[TileInfoPanelDebugger] Hiding all tile info panels...");
        
        var allTileInfoPanels = FindObjectsByType<GameObject>(FindObjectsSortMode.None)
            .Where(go => go.name.Contains("TileInfoPanel") || go.name.Contains("Tile Info"))
            .ToArray();
            
        foreach (var panel in allTileInfoPanels)
        {
            if (panel.activeInHierarchy)
            {
                Debug.Log($"[TileInfoPanelDebugger] Hiding panel: {panel.name}");
                panel.SetActive(false);
            }
        }
        
        Debug.Log("[TileInfoPanelDebugger] All panels hidden");
    }
}
