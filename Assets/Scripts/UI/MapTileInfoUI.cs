using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Linq;

/// <summary>
/// Controls the map tile info overlay shown when selecting a tile in the Explore Map.
/// Displays basic tile info, a randomized reward preview, and a button to enter battle.
/// </summary>
public class MapTileInfoUI : MonoBehaviour
{
    // Static constructor to verify the script is loaded
    static MapTileInfoUI()
    {
        Debug.Log("[MapTileInfoUI] Static constructor called - script is loaded");
    }
    
    [Header("Panel References")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI detailsText;
    [SerializeField] private TextMeshProUGUI rewardText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private Button goToBattleButton;
    [SerializeField] private Button closeButton;

    [Header("Battle Settings")]
    [SerializeField] private string battleSceneName = "09_CardBattle";

    private string selectedRewardDescription = string.Empty;
    private bool selectedRewardIsCard = true;
    private bool isPanelOpen = false;
    private CanvasGroup canvasGroup; // Add CanvasGroup reference

    public System.Action OnOpened;
    public System.Action OnClosed;
    
    public bool IsPanelOpen => isPanelOpen;

    private static readonly string[] PossibleCardRewards = new[]
    {
        "Basic Attack", "Basic Defend", "Basic Heal", "Basic Energy",
        "Double Attack", "Shield Block", "Energy Burst", "Mass Heal"
    };

    private static readonly string[] PossibleFungusRewards = new[]
    {
        "Power Boost", "Spore Shield", "Toxic Burst", "Regrowth"
    };

    private void Awake()
    {
        Debug.Log("[MapTileInfoUI] Awake called");
        
        // Force enable this script component if it's disabled
        if (!enabled)
        {
            enabled = true;
            Debug.Log("[MapTileInfoUI] Forced enabled script component in Awake");
        }
        
        // Ensure panel starts hidden initially
        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
            Debug.Log("[MapTileInfoUI] Panel hidden in Awake");
        }
        else
        {
            Debug.LogWarning("[MapTileInfoUI] panelRoot is null in Awake!");
        }
        
        // Ensure CanvasGroup is set up
        SetupCanvasGroup();
    }
    
    private void OnEnable()
    {
        Debug.Log("[MapTileInfoUI] OnEnable called");
        
        // Force enable this script component if it's disabled
        if (!enabled)
        {
            enabled = true;
            Debug.Log("[MapTileInfoUI] Forced enabled script component in OnEnable");
        }
        
        // Auto-wire common children if fields were not assigned in the Inspector
        AutoWireChildrenIfMissing();
        
        // Don't hide the panel here - let the calling code control when to show/hide
        // isPanelOpen = false;
        
        // Fix EventSystem issues that prevent button clicks
        FixEventSystem();
        
        // Fix the MapCanvas GraphicRaycaster issue that's preventing tilemap rendering
        FixMapCanvasRaycaster();
    }
    
    private void Start()
    {
        Debug.Log("[MapTileInfoUI] Start called");
        
        // Force enable this script component if it's disabled
        if (!enabled)
        {
            enabled = true;
            Debug.Log("[MapTileInfoUI] Forced enabled script component in Start");
        }
        
        // Auto-wire common children if fields were not assigned in the Inspector (backup)
        AutoWireChildrenIfMissing();
        
        // Ensure panel starts hidden initially
        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
            Debug.Log("[MapTileInfoUI] Panel hidden in Start");
        }
        else
        {
            Debug.LogWarning("[MapTileInfoUI] panelRoot is null in Start!");
        }
        
        // Fix the MapCanvas GraphicRaycaster issue that's preventing tilemap rendering
        FixMapCanvasRaycaster();
    }

    /// <summary>
    /// Ensures the CanvasGroup component is properly set up to block raycasts
    /// </summary>
    private void SetupCanvasGroup()
    {
        Debug.Log("[MapTileInfoUI] SetupCanvasGroup called");
        
        // Get or add CanvasGroup component
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
            Debug.Log("[MapTileInfoUI] Added CanvasGroup component");
        }
        else
        {
            Debug.Log("[MapTileInfoUI] Found existing CanvasGroup component");
        }
        
        // Ensure it blocks raycasts so clicks don't pass through
        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = true;
        canvasGroup.alpha = 1f;
        canvasGroup.ignoreParentGroups = false;
        
        // Also ensure the Image component blocks raycasts
        var image = GetComponent<Image>();
        if (image != null)
        {
            image.raycastTarget = true;
            Debug.Log("[MapTileInfoUI] Set Image raycastTarget to true");
        }
        else
        {
            Debug.LogWarning("[MapTileInfoUI] No Image component found on TileInfoPanel!");
        }
        
        // Check if we're on a Canvas and ensure proper sorting
        var canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            Debug.Log($"[MapTileInfoUI] Found parent Canvas: {canvas.name}, Sort Order: {canvas.sortingOrder}");
            
            // Ensure the Canvas has a GraphicRaycaster
            var raycaster = canvas.GetComponent<GraphicRaycaster>();
            if (raycaster != null)
            {
                Debug.Log($"[MapTileInfoUI] Canvas has GraphicRaycaster: {raycaster.enabled}");
            }
            else
            {
                Debug.LogWarning("[MapTileInfoUI] Canvas missing GraphicRaycaster!");
            }
        }
        else
        {
            Debug.LogWarning("[MapTileInfoUI] TileInfoPanel is not under a Canvas!");
        }
        
        Debug.Log($"[MapTileInfoUI] CanvasGroup setup complete - blocksRaycasts: {canvasGroup.blocksRaycasts}, interactable: {canvasGroup.interactable}, alpha: {canvasGroup.alpha}");
        
        // Force Unity to update the raycast system
        Canvas.ForceUpdateCanvases();
    }
    
    /// <summary>
    /// Force refresh the CanvasGroup settings and ensure proper raycast blocking
    /// </summary>
    public void ForceRefreshCanvasGroup()
    {
        Debug.Log("[MapTileInfoUI] ForceRefreshCanvasGroup called");
        
        // Re-setup CanvasGroup
        SetupCanvasGroup();
        
        // Force the GameObject to be active to ensure proper initialization
        if (gameObject.activeInHierarchy)
        {
            gameObject.SetActive(false);
            gameObject.SetActive(true);
            Debug.Log("[MapTileInfoUI] Forced GameObject refresh");
        }
        
        // Ensure the panel is visible if it should be
        if (isPanelOpen && panelRoot != null)
        {
            panelRoot.SetActive(false);
            panelRoot.SetActive(true);
            Debug.Log("[MapTileInfoUI] Forced panel refresh");
        }
        
        // Force Unity to update the raycast system
        Canvas.ForceUpdateCanvases();
        
        Debug.Log("[MapTileInfoUI] CanvasGroup refresh complete");
    }

    private void AutoWireChildrenIfMissing()
    {
        Debug.Log("[MapTileInfoUI] AutoWireChildrenIfMissing called");
        
        // If panelRoot is not set, use this GameObject (TileInfoPanel)
        if (panelRoot == null)
        {
            panelRoot = gameObject;
            Debug.Log($"[MapTileInfoUI] Set panelRoot to: {gameObject.name}");
        }
        else
        {
            Debug.Log($"[MapTileInfoUI] panelRoot already set to: {panelRoot.name}");
        }

        // Helper local function to find a child by exact name and component type
        T FindChildByName<T>(string childName) where T : Component
        {
            var transforms = GetComponentsInChildren<Transform>(includeInactive: true);
            Debug.Log($"[MapTileInfoUI] Searching for {childName} among {transforms.Length} children");
            
            foreach (var t in transforms)
            {
                Debug.Log($"[MapTileInfoUI] Checking child: {t.name}");
                if (t.name == childName)
                {
                    var comp = t.GetComponent<T>();
                    if (comp != null) 
                    {
                        Debug.Log($"[MapTileInfoUI] Found {childName}: {comp.name}");
                        return comp;
                    }
                }
            }
            Debug.LogWarning($"[MapTileInfoUI] Could not find {childName}");
            return null;
        }

        if (titleText == null) 
        {
            titleText = FindChildByName<TextMeshProUGUI>("TitleText");
            Debug.Log($"[MapTileInfoUI] titleText assigned: {titleText != null}");
        }
        
        if (detailsText == null) 
        {
            detailsText = FindChildByName<TextMeshProUGUI>("DetailsText");
            Debug.Log($"[MapTileInfoUI] detailsText assigned: {detailsText != null}");
        }
        
        if (rewardText == null) 
        {
            rewardText = FindChildByName<TextMeshProUGUI>("RewardText");
            Debug.Log($"[MapTileInfoUI] rewardText assigned: {rewardText != null}");
        }
        
        if (costText == null) 
        {
            costText = FindChildByName<TextMeshProUGUI>("CostText");
            Debug.Log($"[MapTileInfoUI] costText assigned: {costText != null}");
        }

        if (goToBattleButton == null) 
        {
            goToBattleButton = FindChildByName<Button>("GoToBattleButton");
            Debug.Log($"[MapTileInfoUI] goToBattleButton assigned: {goToBattleButton != null}");
        }
        
        if (closeButton == null) 
        {
            closeButton = FindChildByName<Button>("CloseButton");
            Debug.Log($"[MapTileInfoUI] closeButton assigned: {closeButton != null}");
        }
        
        // Wire up button click events
        WireUpButtonEvents();
        
        Debug.Log("[MapTileInfoUI] AutoWireChildrenIfMissing complete");
    }
    
    /// <summary>
    /// Connects button onClick events to their respective functions
    /// </summary>
    private void WireUpButtonEvents()
    {
        // Wire up GoToBattle button
        if (goToBattleButton != null)
        {
            // Clear existing listeners to avoid duplicates
            goToBattleButton.onClick.RemoveAllListeners();
            goToBattleButton.onClick.AddListener(OnGoToBattle);
            Debug.Log("[MapTileInfoUI] Wired up GoToBattle button onClick event");
        }
        else
        {
            Debug.LogWarning("[MapTileInfoUI] GoToBattle button is null, cannot wire up events");
        }
        
        // Wire up Close button
        if (closeButton != null)
        {
            // Clear existing listeners to avoid duplicates
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(Hide);
            Debug.Log("[MapTileInfoUI] Wired up Close button onClick event");
        }
        else
        {
            Debug.LogWarning("[MapTileInfoUI] Close button is null, cannot wire up events");
        }
    }
    
    private void DebugListAllChildren()
    {
        Debug.Log("[MapTileInfoUI] === DEBUG: Listing all children ===");
        var transforms = GetComponentsInChildren<Transform>(includeInactive: true);
        Debug.Log($"[MapTileInfoUI] Found {transforms.Length} children:");
        
        foreach (var t in transforms)
        {
            var textComponent = t.GetComponent<TextMeshProUGUI>();
            var buttonComponent = t.GetComponent<Button>();
            
            Debug.Log($"[MapTileInfoUI] Child: {t.name} - TextMeshProUGUI: {textComponent != null}, Button: {buttonComponent != null}");
        }
        Debug.Log("[MapTileInfoUI] === END DEBUG ===");
    }
    
    /// <summary>
    /// Fix the MapCanvas GraphicRaycaster and other issues that prevent tilemap rendering
    /// </summary>
    private void FixMapCanvasRaycaster()
    {
        Debug.Log("[MapTileInfoUI] Fixing tilemap rendering issues...");
        
        // Fix 1: Enable the MapCanvas GraphicRaycaster
        var mapCanvas = FindObjectsByType<Canvas>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c.name == "MapCanvas");
        
        if (mapCanvas != null)
        {
            // Enable the GraphicRaycaster component
            var raycaster = mapCanvas.GetComponent<GraphicRaycaster>();
            if (raycaster != null && !raycaster.enabled)
            {
                raycaster.enabled = true;
                Debug.Log("[MapTileInfoUI] Fixed: Enabled MapCanvas GraphicRaycaster");
            }
            
            // Ensure the Canvas itself is enabled
            if (!mapCanvas.enabled)
            {
                mapCanvas.enabled = true;
                Debug.Log("[MapTileInfoUI] Fixed: Enabled MapCanvas");
            }
        }
        
        // Fix 2: Ensure cameras can see the tilemap
        var allCameras = FindObjectsByType<Camera>(FindObjectsSortMode.None);
        foreach (var camera in allCameras)
        {
            if (camera != null && camera.enabled)
            {
                // Check if camera can see layer 0 (Default layer where tilemap is)
                if ((camera.cullingMask & 1) == 0)
                {
                    camera.cullingMask |= 1; // Add layer 0 to culling mask
                    Debug.Log($"[MapTileInfoUI] Fixed: Added layer 0 to {camera.name} culling mask");
                }
            }
        }
        
        // Fix 3: Ensure Grid and Tilemap are active and enabled
        var grid = FindFirstObjectByType<UnityEngine.Grid>();
        if (grid != null)
        {
            if (!grid.enabled)
            {
                grid.enabled = true;
                Debug.Log("[MapTileInfoUI] Fixed: Enabled Grid component");
            }
            if (!grid.gameObject.activeInHierarchy)
            {
                grid.gameObject.SetActive(true);
                Debug.Log("[MapTileInfoUI] Fixed: Activated Grid GameObject");
            }
        }
        
        var tilemap = FindFirstObjectByType<UnityEngine.Tilemaps.Tilemap>();
        if (tilemap != null)
        {
            if (!tilemap.enabled)
            {
                tilemap.enabled = true;
                Debug.Log("[MapTileInfoUI] Fixed: Enabled Tilemap component");
            }
            if (!tilemap.gameObject.activeInHierarchy)
            {
                tilemap.gameObject.SetActive(true);
                Debug.Log("[MapTileInfoUI] Fixed: Activated Tilemap GameObject");
            }
            
            // Check TilemapRenderer
            var renderer = tilemap.GetComponent<UnityEngine.Tilemaps.TilemapRenderer>();
            if (renderer != null && !renderer.enabled)
            {
                renderer.enabled = true;
                Debug.Log("[MapTileInfoUI] Fixed: Enabled TilemapRenderer");
            }
        }
        
        // Fix 4: Force camera rendering update
        foreach (var camera in allCameras)
        {
            if (camera != null && camera.enabled)
            {
                camera.Render();
                Debug.Log($"[MapTileInfoUI] Forced render on {camera.name}");
            }
        }
        
        Debug.Log("[MapTileInfoUI] Tilemap rendering fixes complete");
    }
    
    /// <summary>
    /// Automatically fix EventSystem issues by ensuring it has a StandaloneInputModule
    /// </summary>
    private void FixEventSystem()
    {
        Debug.Log("[MapTileInfoUI] Fixing EventSystem issues...");
        
        var eventSystem = FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>();
        if (eventSystem != null)
        {
            // Check if EventSystem has a StandaloneInputModule
            var inputModule = eventSystem.GetComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            if (inputModule == null)
            {
                // Add StandaloneInputModule if missing
                inputModule = eventSystem.gameObject.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
                Debug.Log("[MapTileInfoUI] Fixed: Added missing StandaloneInputModule to EventSystem");
                
                // Configure the input module with default settings
                inputModule.horizontalAxis = "Horizontal";
                inputModule.verticalAxis = "Vertical";
                inputModule.submitButton = "Submit";
                inputModule.cancelButton = "Cancel";
                inputModule.inputActionsPerSecond = 10;
                inputModule.repeatDelay = 0.5f;
            }
            else
            {
                Debug.Log("[MapTileInfoUI] EventSystem already has StandaloneInputModule");
            }
            
            // Ensure the EventSystem is enabled
            if (!eventSystem.enabled)
            {
                eventSystem.enabled = true;
                Debug.Log("[MapTileInfoUI] Fixed: Enabled EventSystem");
            }
        }
        else
        {
            Debug.LogWarning("[MapTileInfoUI] No EventSystem found in scene - UI buttons won't work!");
        }
        
        Debug.Log("[MapTileInfoUI] EventSystem fixes complete");
    }

    public void Hide()
    {
        Debug.Log("[MapTileInfoUI] Hide() called");
        Debug.Log($"[MapTileInfoUI] Hide() - panelRoot is null: {panelRoot == null}");
        if (panelRoot != null)
        {
            Debug.Log($"[MapTileInfoUI] Hide() - Before hiding, panelRoot.activeInHierarchy: {panelRoot.activeInHierarchy}");
            panelRoot.SetActive(false);
            Debug.Log($"[MapTileInfoUI] Hide() - After hiding, panelRoot.activeInHierarchy: {panelRoot.activeInHierarchy}");
        }
        
        isPanelOpen = false;
        OnClosed?.Invoke();
    }

    public void ShowForHexTile(HexTileSelector hexTile)
    {
        if (hexTile == null)
        {
            ShowFallback("Unknown Tile");
            return;
        }

        string header = $"Tile ({hexTile.TileData?.tileType.ToString() ?? "Unknown"})";
        string details = hexTile.GetTileInfo();
        int cost = hexTile.TileData != null ? hexTile.TileData.energyCost : 0;

        ApplyAndShow(header, details, cost);
    }

    public void ShowForGridPosition(Vector3Int gridPos, UnityEngine.Tilemaps.TileBase tileBase)
    {
        string tileName = tileBase != null ? tileBase.name : "Unknown";
        string header = $"Tile {gridPos.x},{gridPos.y}";
        string details = $"Tile Asset: {tileName}\nHas Encounter: Likely";
        int cost = Mathf.Clamp(Random.Range(0, 4), 0, 9);

        ApplyAndShow(header, details, cost);
    }

    /// <summary>
    /// Force this instance to initialize
    /// </summary>
    public void ForceInitialize()
    {
        Debug.Log($"[MapTileInfoUI] ForceInitialize called on {name}");
        
        // Run initialization
        AutoWireChildrenIfMissing();
    }

    private void ApplyAndShow(string header, string details, int energyCost)
    {
        Debug.Log($"[MapTileInfoUI] ApplyAndShow called with header: '{header}', details: '{details}', cost: {energyCost}");
        
        // Check if we have valid content to show
        if (string.IsNullOrEmpty(header) && string.IsNullOrEmpty(details))
        {
            Debug.Log("[MapTileInfoUI] Header and details are empty, hiding panel");
            Hide();
            return;
        }
        
        // Only proceed if we have the required components
        if (titleText == null || detailsText == null || rewardText == null || costText == null)
        {
            Debug.LogError("[MapTileInfoUI] Required text components are missing, cannot show panel");
            return;
        }
        
        // Ensure CanvasGroup is properly set up before showing
        SetupCanvasGroup();
        
        // Set the text content
        titleText.text = header;
        detailsText.text = details;
        costText.text = $"Energy Cost: {energyCost}";

        // Pick a random reward to preview
        bool showCard = Random.value > 0.5f;
        selectedRewardIsCard = showCard;
        if (showCard)
        {
            string card = PossibleCardRewards[Random.Range(0, PossibleCardRewards.Length)];
            selectedRewardDescription = $"Card: {card}";
        }
        else
        {
            string fungus = PossibleFungusRewards[Random.Range(0, PossibleFungusRewards.Length)];
            selectedRewardDescription = $"Fungus: {fungus}";
        }

        rewardText.text = $"Potential Reward: {selectedRewardDescription}";

        // Show the panel
        if (panelRoot != null)
        {
            panelRoot.SetActive(true);
            isPanelOpen = true;
            Debug.Log($"[MapTileInfoUI] Panel activated: {panelRoot.name}");
        }
        else
        {
            Debug.LogError("[MapTileInfoUI] panelRoot is null!");
        }
        
        OnOpened?.Invoke();
    }

    private void ShowFallback(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            Hide();
            return;
        }
        
        if (titleText != null) titleText.text = "Tile";
        if (detailsText != null) detailsText.text = message;
        if (rewardText != null) rewardText.text = "Potential Reward: Unknown";
        if (costText != null) costText.text = string.Empty;
        
        if (panelRoot != null)
        {
            panelRoot.SetActive(true);
            isPanelOpen = true;
        }
    }

    public void OnGoToBattle()
    {
        // Persist selected reward to the battle context
        if (!string.IsNullOrEmpty(selectedRewardDescription))
        {
            if (selectedRewardIsCard)
            {
                string name = selectedRewardDescription.Replace("Card: ", "");
                BattleContext.SetCardReward(name);
            }
            else
            {
                string name = selectedRewardDescription.Replace("Fungus: ", "");
                BattleContext.SetFungusReward(name);
            }
        }
        
        if (!string.IsNullOrEmpty(battleSceneName))
        {
            SceneManager.LoadScene(battleSceneName);
        }
    }

    private void Update()
    {
        // Handle escape key to close panel
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (panelRoot != null && panelRoot.activeInHierarchy)
            {
                Hide();
            }
        }
    }

    /// <summary>
    /// Show the tile info panel with the given tile data
    /// </summary>
    public void ShowTileInfo(Tile tileData)
    {
        if (tileData == null)
        {
            Debug.LogWarning("[MapTileInfoUI] Cannot show tile info: tileData is null");
            return;
        }

        // Create header and details from tile data
        string header = $"Tile ({tileData.tileType})";
        string details = $"Type: {tileData.tileType}\nEnergy Cost: {tileData.energyCost}\nHas Encounter: {tileData.hasEncounter}";
        int cost = tileData.energyCost;
        
        // Show the panel with tile information
        ApplyAndShow(header, details, cost);
    }
    
    /// <summary>
    /// Context menu option to debug tilemap rendering issues
    /// </summary>
    [ContextMenu("Debug Tilemap Rendering")]
    public void DebugTilemapRendering()
    {
        Debug.Log("=== TILEMAP RENDERING DEBUG ===");
        
        // Check cameras
        var allCameras = FindObjectsByType<Camera>(FindObjectsSortMode.None);
        Debug.Log($"Found {allCameras.Length} cameras:");
        foreach (var camera in allCameras)
        {
            if (camera != null)
            {
                Debug.Log($"  {camera.name}: Enabled={camera.enabled}, CullingMask={camera.cullingMask}, Depth={camera.depth}");
            }
        }
        
        // Check Grid
        var grid = FindFirstObjectByType<UnityEngine.Grid>();
        if (grid != null)
        {
            Debug.Log($"Grid: Enabled={grid.enabled}, Active={grid.gameObject.activeInHierarchy}, Layer={grid.gameObject.layer}");
        }
        else
        {
            Debug.LogError("No Grid found in scene!");
        }
        
        // Check Tilemap
        var tilemap = FindFirstObjectByType<UnityEngine.Tilemaps.Tilemap>();
        if (tilemap != null)
        {
            Debug.Log($"Tilemap: Enabled={tilemap.enabled}, Active={tilemap.gameObject.activeInHierarchy}, Layer={tilemap.gameObject.layer}");
            
            var renderer = tilemap.GetComponent<UnityEngine.Tilemaps.TilemapRenderer>();
            if (renderer != null)
            {
                Debug.Log($"TilemapRenderer: Enabled={renderer.enabled}");
            }
        }
        else
        {
            Debug.LogError("No Tilemap found in scene!");
        }
        
        // Check MapCanvas
        var mapCanvas = FindObjectsByType<Canvas>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c.name == "MapCanvas");
        if (mapCanvas != null)
        {
            Debug.Log($"MapCanvas: Enabled={mapCanvas.enabled}, Active={mapCanvas.gameObject.activeInHierarchy}");
            
            var raycaster = mapCanvas.GetComponent<GraphicRaycaster>();
            if (raycaster != null)
            {
                Debug.Log($"MapCanvas GraphicRaycaster: Enabled={raycaster.enabled}");
            }
        }
        else
        {
            Debug.LogError("No MapCanvas found in scene!");
        }
        
        Debug.Log("=== END DEBUG ===");
    }
    
    /// <summary>
    /// Context menu option to force initialization
    /// </summary>
    [ContextMenu("Force Initialize")]
    public void ForceInitializeFromContext()
    {
        Debug.Log("[MapTileInfoUI] Force Initialize called from context menu");
        ForceInitialize();
    }
    
    /// <summary>
    /// Context menu option to manually test button functionality
    /// </summary>
    [ContextMenu("Test Buttons")]
    public void TestButtons()
    {
        Debug.Log("[MapTileInfoUI] Testing buttons...");
        
        if (goToBattleButton != null)
        {
            Debug.Log($"[MapTileInfoUI] GoToBattle button found: {goToBattleButton.name}");
            Debug.Log($"[MapTileInfoUI] GoToBattle button has {goToBattleButton.onClick.GetPersistentEventCount()} listeners");
        }
        else
        {
            Debug.LogError("[MapTileInfoUI] GoToBattle button is null!");
        }
        
        if (closeButton != null)
        {
            Debug.Log($"[MapTileInfoUI] Close button found: {closeButton.name}");
            Debug.Log($"[MapTileInfoUI] Close button has {closeButton.onClick.GetPersistentEventCount()} listeners");
        }
        else
        {
            Debug.LogError("[MapTileInfoUI] Close button is null!");
        }
    }
    
    /// <summary>
    /// Context menu option to test CanvasGroup setup
    /// </summary>
    [ContextMenu("Test CanvasGroup")]
    public void TestCanvasGroup()
    {
        Debug.Log("[MapTileInfoUI] === TESTING CANVASGROUP ===");
        
        // Force setup CanvasGroup
        SetupCanvasGroup();
        
        if (canvasGroup != null)
        {
            Debug.Log($"[MapTileInfoUI] CanvasGroup status:");
            Debug.Log($"[MapTileInfoUI]   - blocksRaycasts: {canvasGroup.blocksRaycasts}");
            Debug.Log($"[MapTileInfoUI]   - interactable: {canvasGroup.interactable}");
            Debug.Log($"[MapTileInfoUI]   - alpha: {canvasGroup.alpha}");
            Debug.Log($"[MapTileInfoUI]   - ignoreParentGroups: {canvasGroup.ignoreParentGroups}");
        }
        else
        {
            Debug.LogError("[MapTileInfoUI] CanvasGroup is still null after setup!");
        }
        
        // Also check the Image component's raycast target
        var image = GetComponent<Image>();
        if (image != null)
        {
            Debug.Log($"[MapTileInfoUI] Image raycastTarget: {image.raycastTarget}");
        }
        
        // Check Canvas hierarchy
        var canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            Debug.Log($"[MapTileInfoUI] Parent Canvas: {canvas.name}");
            Debug.Log($"[MapTileInfoUI] Canvas enabled: {canvas.enabled}");
            Debug.Log($"[MapTileInfoUI] Canvas sort order: {canvas.sortingOrder}");
            Debug.Log($"[MapTileInfoUI] Canvas render mode: {canvas.renderMode}");
            
            var raycaster = canvas.GetComponent<GraphicRaycaster>();
            if (raycaster != null)
            {
                Debug.Log($"[MapTileInfoUI] GraphicRaycaster enabled: {raycaster.enabled}");
            }
        }
        
        // Check if GameObject is active
        Debug.Log($"[MapTileInfoUI] GameObject active: {gameObject.activeInHierarchy}");
        Debug.Log($"[MapTileInfoUI] GameObject layer: {gameObject.layer}");
        
        Debug.Log("[MapTileInfoUI] === END CANVASGROUP TEST ===");
    }
    
    /// <summary>
    /// Context menu option to force refresh CanvasGroup
    /// </summary>
    [ContextMenu("Force Refresh CanvasGroup")]
    public void ForceRefreshCanvasGroupFromContext()
    {
        Debug.Log("[MapTileInfoUI] Force Refresh CanvasGroup called from context menu");
        ForceRefreshCanvasGroup();
    }
    
    /// <summary>
    /// Context menu option to debug UI layer and raycast issues
    /// </summary>
    [ContextMenu("Debug UI Layers")]
    public void DebugUILayers()
    {
        Debug.Log("[MapTileInfoUI] === DEBUGGING UI LAYERS ===");
        
        // Check all Canvases in the scene
        var allCanvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        Debug.Log($"[MapTileInfoUI] Found {allCanvases.Length} Canvases in scene:");
        
        foreach (var canvas in allCanvases)
        {
            if (canvas != null)
            {
                Debug.Log($"[MapTileInfoUI] Canvas: {canvas.name}");
                Debug.Log($"[MapTileInfoUI]   - Enabled: {canvas.enabled}");
                Debug.Log($"[MapTileInfoUI]   - Sort Order: {canvas.sortingOrder}");
                Debug.Log($"[MapTileInfoUI]   - Render Mode: {canvas.renderMode}");
                Debug.Log($"[MapTileInfoUI]   - Layer: {canvas.gameObject.layer}");
                
                var raycaster = canvas.GetComponent<GraphicRaycaster>();
                if (raycaster != null)
                {
                    Debug.Log($"[MapTileInfoUI]   - GraphicRaycaster: {raycaster.enabled}");
                }
                
                // Check if this Canvas contains our panel
                if (canvas.transform.IsChildOf(transform) || transform.IsChildOf(canvas.transform))
                {
                    Debug.Log($"[MapTileInfoUI]   - *** CONTAINS OR IS CONTAINED BY OUR PANEL ***");
                }
            }
        }
        
        // Check our panel's position in the hierarchy
        Debug.Log($"[MapTileInfoUI] Panel hierarchy:");
        var current = transform;
        int depth = 0;
        while (current != null && depth < 10)
        {
            Debug.Log($"[MapTileInfoUI]   Level {depth}: {current.name} (Layer: {current.gameObject.layer})");
            current = current.parent;
            depth++;
        }
        
        // Check for any UI elements that might be blocking raycasts
        var allUIElements = FindObjectsByType<Graphic>(FindObjectsSortMode.None);
        var blockingElements = allUIElements.Where(g => g != null && g.raycastTarget && g.gameObject.activeInHierarchy).Take(20);
        
        Debug.Log($"[MapTileInfoUI] Found {blockingElements.Count()} active UI elements with raycastTarget=true:");
        foreach (var element in blockingElements)
        {
            if (element != null)
            {
                var canvas = element.GetComponentInParent<Canvas>();
                var canvasName = canvas != null ? canvas.name : "No Canvas";
                Debug.Log($"[MapTileInfoUI]   - {element.name} on Canvas: {canvasName}, Layer: {element.gameObject.layer}");
            }
        }
        
        Debug.Log("[MapTileInfoUI] === END UI LAYERS DEBUG ===");
    }
    
    /// <summary>
    /// Context menu option to fix panel positioning and rendering issues
    /// </summary>
    [ContextMenu("Fix Panel Positioning")]
    public void FixPanelPositioning()
    {
        Debug.Log("[MapTileInfoUI] === FIXING PANEL POSITIONING ===");
        
        // Ensure the panel is properly positioned
        var rectTransform = GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            // Set to center of screen
            rectTransform.anchoredPosition = Vector2.zero;
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            
            Debug.Log("[MapTileInfoUI] Fixed RectTransform positioning");
        }
        
        // Ensure the panel is on top by setting a very high sort order
        var canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            // Set a very high sort order to ensure it renders on top of everything
            canvas.sortingOrder = 999;
            Debug.Log($"[MapTileInfoUI] Set Canvas sort order to: {canvas.sortingOrder}");
            
            // Also ensure the Canvas renders in the correct order
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        }
        
        // Force refresh the CanvasGroup
        ForceRefreshCanvasGroup();
        
        // Ensure the panel is active and visible
        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
            panelRoot.SetActive(true);
            Debug.Log("[MapTileInfoUI] Forced panel refresh");
        }
        
        Debug.Log("[MapTileInfoUI] === END PANEL POSITIONING FIX ===");
    }
    
    /// <summary>
    /// Context menu option to fix Canvas rendering order conflicts
    /// </summary>
    [ContextMenu("Fix Canvas Rendering Order")]
    public void FixCanvasRenderingOrder()
    {
        Debug.Log("[MapTileInfoUI] === FIXING CANVAS RENDERING ORDER ===");
        
        // Get all Canvases and fix their sort orders
        var allCanvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        
        foreach (var canvas in allCanvases)
        {
            if (canvas != null)
            {
                string canvasName = canvas.name;
                
                if (canvasName == "MapCanvas")
                {
                    // MapCanvas should be behind everything
                    canvas.sortingOrder = 0;
                    Debug.Log($"[MapTileInfoUI] Set {canvasName} sort order to: {canvas.sortingOrder}");
                }
                else if (canvasName == "Main")
                {
                    // Main Canvas (containing our panel) should be on top
                    canvas.sortingOrder = 1000;
                    Debug.Log($"[MapTileInfoUI] Set {canvasName} sort order to: {canvas.sortingOrder}");
                }
                else
                {
                    // Other Canvases should be in between
                    canvas.sortingOrder = 500;
                    Debug.Log($"[MapTileInfoUI] Set {canvasName} sort order to: {canvas.sortingOrder}");
                }
                
                // Ensure all Canvases use ScreenSpaceOverlay for consistent rendering
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            }
        }
        
        // Force Unity to update the rendering system
        Canvas.ForceUpdateCanvases();
        
        // Force refresh our panel
        ForceRefreshCanvasGroup();
        
        Debug.Log("[MapTileInfoUI] === END CANVAS RENDERING ORDER FIX ===");
    }
    
    /// <summary>
    /// Context menu option to check and fix EventSystem issues
    /// </summary>
    [ContextMenu("Check EventSystem")]
    public void CheckEventSystem()
    {
        Debug.Log("[MapTileInfoUI] === CHECKING EVENT SYSTEM ===");
        
        // Check for EventSystem
        var eventSystem = FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>();
        if (eventSystem != null)
        {
            Debug.Log($"[MapTileInfoUI] Found EventSystem: {eventSystem.name}");
            Debug.Log($"[MapTileInfoUI] EventSystem enabled: {eventSystem.enabled}");
            Debug.Log($"[MapTileInfoUI] EventSystem active: {eventSystem.gameObject.activeInHierarchy}");
            
            // Check if it has a StandaloneInputModule
            var inputModule = eventSystem.GetComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            if (inputModule != null)
            {
                Debug.Log($"[MapTileInfoUI] StandaloneInputModule enabled: {inputModule.enabled}");
            }
            else
            {
                Debug.LogWarning("[MapTileInfoUI] EventSystem missing StandaloneInputModule!");
            }
        }
        else
        {
            Debug.LogError("[MapTileInfoUI] No EventSystem found in scene!");
        }
        
        // Check if our buttons have proper navigation
        if (goToBattleButton != null)
        {
            var navigation = goToBattleButton.navigation;
            Debug.Log($"[MapTileInfoUI] GoToBattle button navigation mode: {navigation.mode}");
        }
        
        if (closeButton != null)
        {
            var navigation = closeButton.navigation;
            Debug.Log($"[MapTileInfoUI] Close button navigation mode: {navigation.mode}");
        }
        
        // Check if there are any other input modules that might conflict
        var allInputModules = FindObjectsByType<UnityEngine.EventSystems.BaseInputModule>(FindObjectsSortMode.None);
        Debug.Log($"[MapTileInfoUI] Found {allInputModules.Length} input modules:");
        foreach (var module in allInputModules)
        {
            if (module != null)
            {
                Debug.Log($"[MapTileInfoUI]   - {module.GetType().Name} on {module.name}, enabled: {module.enabled}");
            }
        }
        
        Debug.Log("[MapTileInfoUI] === END EVENT SYSTEM CHECK ===");
    }
    
    /// <summary>
    /// Context menu option to manually show the panel for testing
    /// </summary>
    [ContextMenu("Show Panel Test")]
    public void ShowPanelTest()
    {
        Debug.Log("[MapTileInfoUI] Manually showing panel for testing...");
        
        // Force initialization first
        if (titleText == null || goToBattleButton == null)
        {
            Debug.Log("[MapTileInfoUI] Components not initialized, forcing initialization...");
            AutoWireChildrenIfMissing();
        }
        
        // Show the panel with test data
        ApplyAndShow("Test Tile", "This is a test tile for debugging", 3);
    }
    
    /// <summary>
    /// Context menu option to manually hide the panel for testing
    /// </summary>
    [ContextMenu("Hide Panel Test")]
    public void HidePanelTest()
    {
        Debug.Log("[MapTileInfoUI] Manually hiding panel for testing...");
        Hide();
    }
    
    /// <summary>
    /// Context menu option to check for conflicting scripts
    /// </summary>
    [ContextMenu("Check for Conflicts")]
    public void CheckForConflicts()
    {
        Debug.Log("[MapTileInfoUI] === CHECKING FOR CONFLICTS ===");
        
        // Check if there are other scripts on the same GameObject
        var allComponents = GetComponents<MonoBehaviour>();
        Debug.Log($"[MapTileInfoUI] Found {allComponents.Length} MonoBehaviour components on {name}:");
        foreach (var comp in allComponents)
        {
            if (comp != null)
            {
                Debug.Log($"[MapTileInfoUI]   - {comp.GetType().Name} (enabled: {comp.enabled})");
            }
        }
        
        // Check CanvasGroup status
        if (canvasGroup != null)
        {
            Debug.Log($"[MapTileInfoUI] CanvasGroup: blocksRaycasts={canvasGroup.blocksRaycasts}, interactable={canvasGroup.interactable}, alpha={canvasGroup.alpha}");
        }
        else
        {
            Debug.LogWarning("[MapTileInfoUI] CanvasGroup is null!");
        }
        
        // Check if there are other scripts on the buttons
        if (goToBattleButton != null)
        {
            var buttonComponents = goToBattleButton.GetComponents<MonoBehaviour>();
            Debug.Log($"[MapTileInfoUI] GoToBattle button has {buttonComponents.Length} MonoBehaviour components:");
            foreach (var comp in buttonComponents)
            {
                if (comp != null)
                {
                    Debug.Log($"[MapTileInfoUI]   - {comp.GetType().Name} (enabled: {comp.enabled})");
                }
            }
        }
        
        if (closeButton != null)
        {
            var buttonComponents = closeButton.GetComponents<MonoBehaviour>();
            Debug.Log($"[MapTileInfoUI] Close button has {buttonComponents.Length} MonoBehaviour components:");
            foreach (var comp in buttonComponents)
            {
                if (comp != null)
                {
                    Debug.Log($"[MapTileInfoUI]   - {comp.GetType().Name} (enabled: {comp.enabled})");
                }
            }
        }
        
        // Check for any scripts that might be managing UI
        var allUIScripts = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
            .Where(mb => mb != null && mb.GetType().Name.Contains("UI"))
            .Take(10); // Limit to first 10 to avoid spam
            
        Debug.Log("[MapTileInfoUI] Found UI-related scripts in scene:");
        foreach (var script in allUIScripts)
        {
            Debug.Log($"[MapTileInfoUI]   - {script.GetType().Name} on {script.name}");
        }
        
        Debug.Log("[MapTileInfoUI] === END CONFLICT CHECK ===");
    }
    
    /// <summary>
    /// Context menu option to manually test button functionality
    /// </summary>
    [ContextMenu("Test Button Clicks")]
    public void TestButtonClicks()
    {
        Debug.Log("[MapTileInfoUI] === TESTING BUTTON CLICKS ===");
        
        // Test GoToBattle button
        if (goToBattleButton != null)
        {
            Debug.Log("[MapTileInfoUI] Testing GoToBattle button click...");
            try
            {
                goToBattleButton.onClick.Invoke();
                Debug.Log("[MapTileInfoUI] GoToBattle button click successful");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[MapTileInfoUI] GoToBattle button click failed: {e.Message}");
            }
        }
        else
        {
            Debug.LogError("[MapTileInfoUI] GoToBattle button is null!");
        }
        
        // Test Close button
        if (closeButton != null)
        {
            Debug.Log("[MapTileInfoUI] Testing Close button click...");
            try
            {
                closeButton.onClick.Invoke();
                Debug.Log("[MapTileInfoUI] Close button click successful");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[MapTileInfoUI] Close button click failed: {e.Message}");
            }
        }
        else
        {
            Debug.LogError("[MapTileInfoUI] Close button is null!");
        }
        
        Debug.Log("[MapTileInfoUI] === END BUTTON CLICK TEST ===");
    }
}

