using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

/// <summary>
/// Provides manual instructions for fixing map setup issues
/// </summary>
public class MapSetupOptimizer : MonoBehaviour
{
    [Header("Manual Fix Instructions")]
    [SerializeField] private bool showInstructions = true;
    
    [ContextMenu("Show Manual Fix Instructions")]
    public void ShowManualFixInstructions()
    {
        Debug.Log("[MapSetupOptimizer] ===== MANUAL FIX INSTRUCTIONS =====");
        Debug.Log("[MapSetupOptimizer] Follow these steps in the Unity Editor:");
        Debug.Log("");
        Debug.Log("[MapSetupOptimizer] STEP 1: Fix Grid Position");
        Debug.Log("[MapSetupOptimizer] 1. In Scene Hierarchy, select the 'Grid' GameObject");
        Debug.Log("[MapSetupOptimizer] 2. In Inspector, set Position to: X=0, Y=0, Z=0");
        Debug.Log("[MapSetupOptimizer] 3. Set Cell Size to: X=1.0, Y=1.0, Z=1");
        Debug.Log("[MapSetupOptimizer] 4. Ensure Cell Layout is 'Hexagon'");
        Debug.Log("");
        Debug.Log("[MapSetupOptimizer] STEP 2: Fix Camera");
        Debug.Log("[MapSetupOptimizer] 1. In Scene Hierarchy, select the 'MapCamera' GameObject");
        Debug.Log("[MapSetupOptimizer] 2. In Inspector, set Position to: X=0, Y=0, Z=-10");
        Debug.Log("[MapSetupOptimizer] 3. Set Orthographic Size to: 20");
        Debug.Log("[MapSetupOptimizer] 4. Ensure 'Orthographic' is checked");
        Debug.Log("[MapSetupOptimizer] 5. Ensure 'Enabled' is checked");
        Debug.Log("");
        Debug.Log("[MapSetupOptimizer] STEP 3: Disable Main Camera");
        Debug.Log("[MapSetupOptimizer] 1. In Scene Hierarchy, select the 'Main Camera' GameObject");
        Debug.Log("[MapSetupOptimizer] 2. In Inspector, uncheck 'Enabled'");
        Debug.Log("");
        Debug.Log("[MapSetupOptimizer] STEP 4: Fix Selection (if needed)");
        Debug.Log("[MapSetupOptimizer] 1. In Scene Hierarchy, select the 'Tilemap' GameObject");
        Debug.Log("[MapSetupOptimizer] 2. In Inspector, find the 'TilemapInteractionManager' component");
        Debug.Log("[MapSetupOptimizer] 3. Right-click on the component header");
        Debug.Log("[MapSetupOptimizer] 4. Select 'Update Collider Bounds'");
        Debug.Log("[MapSetupOptimizer] 5. Select 'Update Selection Indicator'");
        Debug.Log("");
        Debug.Log("[MapSetupOptimizer] STEP 5: Test");
        Debug.Log("[MapSetupOptimizer] 1. Play the scene");
        Debug.Log("[MapSetupOptimizer] 2. You should see the tilemap centered and visible");
        Debug.Log("[MapSetupOptimizer] 3. Try clicking on tiles - they should highlight");
        Debug.Log("[MapSetupOptimizer] 4. Try zooming with mouse wheel");
        Debug.Log("");
        Debug.Log("[MapSetupOptimizer] ===== END INSTRUCTIONS =====");
    }
    
    [ContextMenu("Show Current Settings")]
    public void ShowCurrentSettings()
    {
        Debug.Log("[MapSetupOptimizer] ===== CURRENT SETTINGS =====");
        
        Grid grid = GetComponentInParent<Grid>();
        Camera mapCamera = GameObject.Find("MapCamera")?.GetComponent<Camera>();
        Camera mainCamera = Camera.main;
        
        if (grid != null)
        {
            Debug.Log($"[MapSetupOptimizer] Grid Position: {grid.transform.position}");
            Debug.Log($"[MapSetupOptimizer] Grid Cell Size: {grid.cellSize}");
            Debug.Log($"[MapSetupOptimizer] Grid Layout: {grid.cellLayout}");
        }
        
        if (mapCamera != null)
        {
            Debug.Log($"[MapSetupOptimizer] MapCamera Position: {mapCamera.transform.position}");
            Debug.Log($"[MapSetupOptimizer] MapCamera Size: {mapCamera.orthographicSize}");
            Debug.Log($"[MapSetupOptimizer] MapCamera Enabled: {mapCamera.enabled}");
            Debug.Log($"[MapSetupOptimizer] MapCamera Orthographic: {mapCamera.orthographic}");
        }
        
        if (mainCamera != null)
        {
            Debug.Log($"[MapSetupOptimizer] MainCamera Enabled: {mainCamera.enabled}");
        }
        
        Debug.Log("[MapSetupOptimizer] ===== END CURRENT SETTINGS =====");
    }
    
    [ContextMenu("Troubleshoot and Fix")]
    public void TroubleshootAndFix()
    {
        Debug.Log("[MapSetupOptimizer] ===== TROUBLESHOOTING =====");
        
        Grid grid = GetComponentInParent<Grid>();
        Camera mapCamera = GameObject.Find("MapCamera")?.GetComponent<Camera>();
        Camera mainCamera = Camera.main;
        Tilemap tilemap = GetComponent<Tilemap>();
        
        // Check what's wrong
        bool hasIssues = false;
        
        if (grid == null)
        {
            Debug.LogError("[MapSetupOptimizer] ❌ No Grid found!");
            hasIssues = true;
        }
        else
        {
            Debug.Log($"[MapSetupOptimizer] ✅ Grid found at: {grid.transform.position}");
            
            // Check if grid is at origin
            if (grid.transform.position != Vector3.zero)
            {
                Debug.LogWarning($"[MapSetupOptimizer] ⚠️ Grid not at origin! Should be (0,0,0), but is {grid.transform.position}");
                Debug.Log("[MapSetupOptimizer] MANUAL FIX: Set Grid Position to X=0, Y=0, Z=0");
                hasIssues = true;
            }
            
            // Check cell size
            if (grid.cellSize.x < 0.5f || grid.cellSize.y < 0.5f)
            {
                Debug.LogWarning($"[MapSetupOptimizer] ⚠️ Cell size too small: {grid.cellSize}");
                Debug.Log("[MapSetupOptimizer] MANUAL FIX: Set Cell Size to X=1.0, Y=1.0, Z=1");
                hasIssues = true;
            }
        }
        
        if (mapCamera == null)
        {
            Debug.LogError("[MapSetupOptimizer] ❌ No MapCamera found!");
            Debug.Log("[MapSetupOptimizer] MANUAL FIX: Make sure you have a GameObject named 'MapCamera' with a Camera component");
            hasIssues = true;
        }
        else
        {
            Debug.Log($"[MapSetupOptimizer] ✅ MapCamera found at: {mapCamera.transform.position}");
            
            // Check camera position
            if (mapCamera.transform.position.z > -5f)
            {
                Debug.LogWarning($"[MapSetupOptimizer] ⚠️ Camera too close! Z should be -10, but is {mapCamera.transform.position.z}");
                Debug.Log("[MapSetupOptimizer] MANUAL FIX: Set MapCamera Position to X=0, Y=0, Z=-10");
                hasIssues = true;
            }
            
            // Check camera size
            if (mapCamera.orthographicSize < 10f)
            {
                Debug.LogWarning($"[MapSetupOptimizer] ⚠️ Camera size too small: {mapCamera.orthographicSize}");
                Debug.Log("[MapSetupOptimizer] MANUAL FIX: Set Orthographic Size to 20");
                hasIssues = true;
            }
            
            // Check if camera is enabled
            if (!mapCamera.enabled)
            {
                Debug.LogWarning("[MapSetupOptimizer] ⚠️ MapCamera is disabled!");
                Debug.Log("[MapSetupOptimizer] MANUAL FIX: Check 'Enabled' on MapCamera");
                hasIssues = true;
            }
            
            // Check if camera is orthographic
            if (!mapCamera.orthographic)
            {
                Debug.LogWarning("[MapSetupOptimizer] ⚠️ MapCamera is not orthographic!");
                Debug.Log("[MapSetupOptimizer] MANUAL FIX: Check 'Orthographic' on MapCamera");
                hasIssues = true;
            }
        }
        
        if (mainCamera != null && mainCamera.enabled)
        {
            Debug.LogWarning("[MapSetupOptimizer] ⚠️ MainCamera is enabled and might be interfering!");
            Debug.Log("[MapSetupOptimizer] MANUAL FIX: Uncheck 'Enabled' on MainCamera");
            hasIssues = true;
        }
        
        if (tilemap != null)
        {
            Bounds bounds = tilemap.localBounds;
            Debug.Log($"[MapSetupOptimizer] ✅ Tilemap bounds: {bounds}");
            Debug.Log($"[MapSetupOptimizer] ✅ Tilemap size: {bounds.size}");
            
            // Check if tilemap has tiles
            int tileCount = 0;
            foreach (var pos in tilemap.cellBounds.allPositionsWithin)
            {
                if (tilemap.HasTile(pos)) tileCount++;
            }
            Debug.Log($"[MapSetupOptimizer] ✅ Painted tiles: {tileCount}");
            
            if (tileCount == 0)
            {
                Debug.LogError("[MapSetupOptimizer] ❌ No tiles painted in tilemap!");
                Debug.Log("[MapSetupOptimizer] MANUAL FIX: Paint some tiles in the tilemap");
                hasIssues = true;
            }
        }
        
        if (!hasIssues)
        {
            Debug.Log("[MapSetupOptimizer] ✅ All settings look correct!");
            Debug.Log("[MapSetupOptimizer] If you still can't see the tilemap, try:");
            Debug.Log("[MapSetupOptimizer] 1. In Scene view, press 'F' to focus on selected object");
            Debug.Log("[MapSetupOptimizer] 2. In Scene view, use mouse wheel to zoom out");
            Debug.Log("[MapSetupOptimizer] 3. In Scene view, hold right mouse and drag to pan around");
        }
        else
        {
            Debug.Log("[MapSetupOptimizer] ===== MANUAL FIXES NEEDED =====");
            Debug.Log("[MapSetupOptimizer] Apply the fixes mentioned above, then run this again");
        }
    }

    [ContextMenu("Check Why Tilemap Not Visible")]
    public void CheckWhyTilemapNotVisible()
    {
        Debug.Log("[MapSetupOptimizer] ===== CHECKING WHY TILEMAP NOT VISIBLE =====");
        
        Grid grid = GetComponentInParent<Grid>();
        Tilemap tilemap = GetComponent<Tilemap>();
        Camera mapCamera = GameObject.Find("MapCamera")?.GetComponent<Camera>();
        Camera mainCamera = Camera.main;
        
        // Check if tilemap exists and has tiles
        if (tilemap != null)
        {
            Debug.Log($"[MapSetupOptimizer] Tilemap found: {tilemap.name}");
            Debug.Log($"[MapSetupOptimizer] Tilemap enabled: {tilemap.enabled}");
            Debug.Log($"[MapSetupOptimizer] Tilemap visible: {tilemap.isActiveAndEnabled}");
            
            // Check if tilemap has any tiles
            BoundsInt bounds = tilemap.cellBounds;
            Debug.Log($"[MapSetupOptimizer] Tilemap bounds: {bounds}");
            Debug.Log($"[MapSetupOptimizer] Tilemap has tiles: {bounds.size.x > 0 && bounds.size.y > 0}");
            
            // Count tiles
            int tileCount = 0;
            foreach (Vector3Int pos in bounds.allPositionsWithin)
            {
                if (tilemap.HasTile(pos))
                    tileCount++;
            }
            Debug.Log($"[MapSetupOptimizer] Total tiles in tilemap: {tileCount}");
        }
        else
        {
            Debug.LogError("[MapSetupOptimizer] ❌ No Tilemap component found!");
        }
        
        // Check grid
        if (grid != null)
        {
            Debug.Log($"[MapSetupOptimizer] Grid found: {grid.name}");
            Debug.Log($"[MapSetupOptimizer] Grid enabled: {grid.enabled}");
            Debug.Log($"[MapSetupOptimizer] Grid cell size: {grid.cellSize}");
            Debug.Log($"[MapSetupOptimizer] Grid cell layout: {grid.cellLayout}");
            Debug.Log($"[MapSetupOptimizer] Grid cell gap: {grid.cellGap}");
        }
        else
        {
            Debug.LogError("[MapSetupOptimizer] ❌ No Grid component found!");
        }
        
        // Check cameras
        if (mapCamera != null)
        {
            Debug.Log($"[MapSetupOptimizer] MapCamera found: {mapCamera.name}");
            Debug.Log($"[MapSetupOptimizer] MapCamera enabled: {mapCamera.enabled}");
            Debug.Log($"[MapSetupOptimizer] MapCamera depth: {mapCamera.depth}");
            Debug.Log($"[MapSetupOptimizer] MapCamera orthographic size: {mapCamera.orthographicSize}");
            Debug.Log($"[MapSetupOptimizer] MapCamera position: {mapCamera.transform.position}");
            Debug.Log($"[MapSetupOptimizer] MapCamera culling mask: {mapCamera.cullingMask}");
            
            // Check if camera can see the tilemap layer
            int tilemapLayer = tilemap?.gameObject.layer ?? 0;
            bool canSeeTilemap = (mapCamera.cullingMask & (1 << tilemapLayer)) != 0;
            Debug.Log($"[MapSetupOptimizer] Tilemap layer: {tilemapLayer}");
            Debug.Log($"[MapSetupOptimizer] MapCamera can see tilemap layer: {canSeeTilemap}");
        }
        else
        {
            Debug.LogError("[MapSetupOptimizer] ❌ No MapCamera found!");
        }
        
        if (mainCamera != null)
        {
            Debug.Log($"[MapSetupOptimizer] MainCamera found: {mainCamera.name}");
            Debug.Log($"[MapSetupOptimizer] MainCamera enabled: {mainCamera.enabled}");
            Debug.Log($"[MapSetupOptimizer] MainCamera depth: {mainCamera.depth}");
        }
        
        // Check if tilemap is in camera view
        if (tilemap != null && mapCamera != null)
        {
            Bounds tilemapBounds = tilemap.localBounds;
            Vector3 tilemapCenter = tilemap.transform.TransformPoint(tilemapBounds.center);
            Vector3 tilemapSize = tilemap.transform.TransformVector(tilemapBounds.size);
            
            Debug.Log($"[MapSetupOptimizer] Tilemap world center: {tilemapCenter}");
            Debug.Log($"[MapSetupOptimizer] Tilemap world size: {tilemapSize}");
            Debug.Log($"[MapSetupOptimizer] MapCamera position: {mapCamera.transform.position}");
            
            // Check if tilemap is within camera view
            float cameraHeight = mapCamera.orthographicSize * 2;
            float cameraWidth = cameraHeight * mapCamera.aspect;
            
            Debug.Log($"[MapSetupOptimizer] Camera view height: {cameraHeight}");
            Debug.Log($"[MapSetupOptimizer] Camera view width: {cameraWidth}");
            
            bool inView = Mathf.Abs(tilemapCenter.x - mapCamera.transform.position.x) < cameraWidth/2 &&
                         Mathf.Abs(tilemapCenter.y - mapCamera.transform.position.y) < cameraHeight/2;
            
            Debug.Log($"[MapSetupOptimizer] Tilemap in camera view: {inView}");
        }
        
        Debug.Log("[MapSetupOptimizer] ===== QUICK FIXES TO TRY =====");
        Debug.Log("[MapSetupOptimizer] 1. If tilemap has no tiles: Add tiles to the tilemap");
        Debug.Log("[MapSetupOptimizer] 2. If camera can't see tilemap: Check layer settings");
        Debug.Log("[MapSetupOptimizer] 3. If tilemap not in view: Move camera or tilemap");
        Debug.Log("[MapSetupOptimizer] 4. If MainCamera interfering: Disable MainCamera");
    }
} 