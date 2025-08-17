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
        // Auto-wire common children if fields were not assigned in the Inspector
        AutoWireChildrenIfMissing();

        // Ensure panel starts completely hidden
        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
        }

        // Remove any separate TileInfoCanvas that might be interfering
        RemoveSeparateTileInfoCanvas();
        
        // Fix all UI issues comprehensively
        FixAllUIIssues();

        // Setup button listeners
        if (goToBattleButton != null)
        {
            goToBattleButton.onClick.AddListener(OnGoToBattle);
            Debug.Log("[MapTileInfoUI] Battle button listener added");
        }
        else
        {
            Debug.LogError("[MapTileInfoUI] goToBattleButton is null in Awake!");
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(Hide);
            Debug.Log("[MapTileInfoUI] Close button listener added");
        }
        else
        {
            Debug.LogError("[MapTileInfoUI] closeButton is null in Awake!");
        }
    }
    
    private void OnEnable()
    {
        // When returning from battle, ensure the panel is hidden
        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
        }
        isPanelOpen = false;
        
        // Remove any separate TileInfoCanvas that might be interfering
        RemoveSeparateTileInfoCanvas();
        
        // Fix all UI issues comprehensively
        FixAllUIIssues();
        
        // Ensure buttons are properly configured
        EnsureButtonsWork();
    }
    
    private void Start()
    {
        // Ensure panel starts hidden
        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
        }
    }

    private void AutoWireChildrenIfMissing()
    {
        // If panelRoot is not set, find the TileInfoPanel child
        if (panelRoot == null)
        {
            var tileInfoPanel = GetComponentsInChildren<Transform>(includeInactive: true)
                .FirstOrDefault(t => t.name.Contains("TileInfoPanel") || t.name.Contains("Tile Info"));
            
            if (tileInfoPanel != null)
            {
                panelRoot = tileInfoPanel.gameObject;
            }
            else
            {
                panelRoot = gameObject;
            }
        }

        // Helper local function to find a child by exact name and component type
        T FindChildByName<T>(string childName) where T : Component
        {
            var transforms = GetComponentsInChildren<Transform>(includeInactive: true);
            foreach (var t in transforms)
            {
                if (t.name == childName)
                {
                    var comp = t.GetComponent<T>();
                    if (comp != null) return comp;
                }
            }
            return null;
        }

        if (titleText == null) titleText = FindChildByName<TMP_Text>("TitleText") as TextMeshProUGUI;
        if (detailsText == null) detailsText = FindChildByName<TMP_Text>("DetailsText") as TextMeshProUGUI;
        if (rewardText == null) rewardText = FindChildByName<TMP_Text>("RewardText") as TextMeshProUGUI;
        if (costText == null) costText = FindChildByName<TMP_Text>("CostText") as TextMeshProUGUI;

        if (goToBattleButton == null) goToBattleButton = FindChildByName<Button>("GoToBattleButton");
        if (closeButton == null) closeButton = FindChildByName<Button>("CloseButton");
    }
    
    /// <summary>
    /// Ensure buttons are properly configured and clickable
    /// </summary>
    private void EnsureButtonsWork()
    {
        Debug.Log("[MapTileInfoUI] Ensuring buttons work...");
        
        if (goToBattleButton != null)
        {
            goToBattleButton.interactable = true;
            goToBattleButton.enabled = true;
            
            // Ensure button image has raycast target enabled
            var buttonImage = goToBattleButton.GetComponent<Image>();
            if (buttonImage != null)
            {
                buttonImage.raycastTarget = true;
                buttonImage.enabled = true;
            }
            
            Debug.Log($"[MapTileInfoUI] Battle button configured - Interactable: {goToBattleButton.interactable}");
        }
        else
        {
            Debug.LogWarning("[MapTileInfoUI] goToBattleButton is null!");
        }
        
        if (closeButton != null)
        {
            closeButton.interactable = true;
            closeButton.enabled = true;
            
            // Ensure button image has raycast target enabled
            var buttonImage = closeButton.GetComponent<Image>();
            if (buttonImage != null)
            {
                buttonImage.raycastTarget = true;
                buttonImage.enabled = true;
            }
            
            Debug.Log($"[MapTileInfoUI] Close button configured - Interactable: {closeButton.interactable}");
        }
        else
        {
            Debug.LogWarning("[MapTileInfoUI] closeButton is null!");
        }
        
        // Ensure the panel is properly configured
        if (panelRoot != null)
        {
            // Make sure the panel is on the UI layer
            panelRoot.layer = 5; // UI layer
            
            // Check for CanvasGroup on the panel
            var panelCanvasGroup = panelRoot.GetComponent<CanvasGroup>();
            if (panelCanvasGroup != null)
            {
                panelCanvasGroup.interactable = true;
                panelCanvasGroup.blocksRaycasts = true;
                panelCanvasGroup.alpha = 1f;
            }
        }
        else
        {
            Debug.LogWarning("[MapTileInfoUI] panelRoot is null!");
        }
        
        // Force UI layout recalculation
        Canvas.ForceUpdateCanvases();
        
        // Check EventSystem status (essential for button clicks)
        CheckEventSystemStatus();

        // Check for UI raycasting issues
        CheckUIRaycastingIssues();
        
        // Fix multiple Canvas conflicts if they exist
        FixMultipleCanvasConflicts();
        
        Debug.Log("[MapTileInfoUI] Button setup complete");
    }
    
    /// <summary>
    /// Check if EventSystem is working properly
    /// </summary>
    private void CheckEventSystemStatus()
    {
        var eventSystem = FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>();
        if (eventSystem != null)
        {
            Debug.Log($"[MapTileInfoUI] EventSystem found - Enabled: {eventSystem.enabled}");
            
            // Check for input modules
            var standaloneInput = eventSystem.GetComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            if (standaloneInput != null)
            {
                Debug.Log($"[MapTileInfoUI] StandaloneInputModule found - Enabled: {standaloneInput.enabled}");
            }
            else
            {
                Debug.LogWarning("[MapTileInfoUI] No StandaloneInputModule found on EventSystem!");
            }
        }
        else
        {
            Debug.LogError("[MapTileInfoUI] No EventSystem found in scene!");
        }
    }

    /// <summary>
    /// Check for UI elements that might be blocking button interactions
    /// </summary>
    private void CheckForBlockingUIElements()
    {
        if (goToBattleButton == null || closeButton == null) return;
        
        // Check if any UI elements are positioned over the buttons
        var allUIElements = FindObjectsByType<UnityEngine.UI.Graphic>(FindObjectsSortMode.None);
        int blockingCount = 0;
        
        foreach (var uiElement in allUIElements)
        {
            if (uiElement == null || uiElement == goToBattleButton.GetComponent<Image>() || uiElement == closeButton.GetComponent<Image>())
                continue;
                
            // Check if this element has raycast target enabled and might be blocking
            if (uiElement.raycastTarget && uiElement.gameObject.activeInHierarchy)
            {
                // Check if it's positioned over our buttons
                if (IsElementOverButton(uiElement, goToBattleButton) || IsElementOverButton(uiElement, closeButton))
                {
                    Debug.LogWarning($"[MapTileInfoUI] Potential blocking UI element: {uiElement.name} on {uiElement.gameObject.name}");
                    blockingCount++;
                }
            }
        }
        
        if (blockingCount > 0)
        {
            Debug.LogWarning($"[MapTileInfoUI] Found {blockingCount} potentially blocking UI elements");
        }
        else
        {
            Debug.Log("[MapTileInfoUI] No blocking UI elements found");
        }
    }
    
    /// <summary>
    /// Check if a UI element is positioned over a button
    /// </summary>
    private bool IsElementOverButton(UnityEngine.UI.Graphic element, Button button)
    {
        if (element == null || button == null) return false;
        
        var elementRect = element.rectTransform;
        var buttonRect = button.GetComponent<RectTransform>();
        
        if (elementRect == null || buttonRect == null) return false;
        
        // Simple overlap check - if the element's rect overlaps with the button's rect
        var elementCorners = new Vector3[4];
        var buttonCorners = new Vector3[4];
        
        elementRect.GetWorldCorners(elementCorners);
        buttonRect.GetWorldCorners(buttonCorners);
        
        // Check if any corner of the element is within the button's bounds
        foreach (var corner in elementCorners)
        {
            if (corner.x >= buttonCorners[0].x && corner.x <= buttonCorners[2].x &&
                corner.y >= buttonCorners[0].y && corner.y <= buttonCorners[2].y)
            {
                return true;
            }
        }
        
        return false;
    }

    public void Hide()
    {
        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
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
        // Remove any separate TileInfoCanvas that might be interfering
        RemoveSeparateTileInfoCanvas();
        
        // Fix all UI issues comprehensively
        FixAllUIIssues();
        
        string tileName = tileBase != null ? tileBase.name : "Unknown";
        string header = $"Tile {gridPos.x},{gridPos.y}";
        string details = $"Tile Asset: {tileName}\nHas Encounter: Likely";
        int cost = Mathf.Clamp(Random.Range(0, 4), 0, 9);

        ApplyAndShow(header, details, cost);
    }

    private void ApplyAndShow(string header, string details, int energyCost)
    {
        if (string.IsNullOrEmpty(header) && string.IsNullOrEmpty(details))
        {
            Hide();
            return;
        }
        
        if (titleText != null) titleText.text = header;
        if (detailsText != null) detailsText.text = details;
        if (costText != null) costText.text = $"Energy Cost: {energyCost}";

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

        if (rewardText != null) rewardText.text = $"Potential Reward: {selectedRewardDescription}";

        if (panelRoot != null)
        {
            // Remove any separate TileInfoCanvas that might be interfering
            RemoveSeparateTileInfoCanvas();
            
            // Fix all UI issues comprehensively
            FixAllUIIssues();
            
            panelRoot.SetActive(true);
            isPanelOpen = true;
            
            // Ensure buttons work when showing the panel
            EnsureButtonsWork();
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
            // Remove any separate TileInfoCanvas that might be interfering
            RemoveSeparateTileInfoCanvas();
            
            // Fix all UI issues comprehensively
            FixAllUIIssues();
            
            panelRoot.SetActive(true);
            isPanelOpen = true;
            
            // Ensure buttons work when showing the panel
            EnsureButtonsWork();
        }
    }

    private void OnGoToBattle()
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

        // Remove any separate TileInfoCanvas that might be interfering
        RemoveSeparateTileInfoCanvas();

        // Fix all UI issues comprehensively
        FixAllUIIssues();

        // Create header and details from tile data
        string header = $"Tile ({tileData.tileType})";
        string details = $"Type: {tileData.tileType}\nEnergy Cost: {tileData.energyCost}\nHas Encounter: {tileData.hasEncounter}";
        int cost = tileData.energyCost;
        
        // Show the panel with tile information
        ApplyAndShow(header, details, cost);
        
        Debug.Log($"[MapTileInfoUI] Showing tile info for: {tileData.tileType}");
    }
    
    /// <summary>
    /// Configure MapCanvas to prevent input conflicts
    /// </summary>
    private void ConfigureMapCanvas()
    {
        Debug.Log("[MapTileInfoUI] Configuring MapCanvas to prevent input conflicts...");
        
        // Find all canvases and look for MapCanvas specifically
        var allCanvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        var mapCanvas = allCanvases.FirstOrDefault(c => c.name == "MapCanvas");
        
        if (mapCanvas != null)
        {
            Debug.Log($"[MapTileInfoUI] Found MapCanvas: {mapCanvas.name} - configuring to prevent input conflicts...");
            
            // Configure MapCanvas for rendering only (no input)
            mapCanvas.enabled = true;
            mapCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            mapCanvas.sortingOrder = 1; // Higher than main canvas but won't block input
            mapCanvas.gameObject.layer = 5;
            
            // CRITICAL: Disable GraphicRaycaster to prevent input conflicts
            var raycaster = mapCanvas.GetComponent<GraphicRaycaster>();
            if (raycaster != null)
            {
                raycaster.enabled = false;
                Debug.Log("[MapTileInfoUI] Disabled GraphicRaycaster on MapCanvas - input conflicts should be resolved");
            }
            else
            {
                Debug.Log("[MapTileInfoUI] No GraphicRaycaster found on MapCanvas");
            }
        }
        else
        {
            Debug.Log("[MapTileInfoUI] No MapCanvas found in scene");
        }
    }

    /// <summary>
    /// Automatically fix all canvas and UI issues
    /// </summary>
    private void FixAllUIIssues()
    {
        Debug.Log("[MapTileInfoUI] Fixing all UI issues automatically...");
        
        // Remove any separate TileInfoCanvas
        RemoveSeparateTileInfoCanvas();
        
        // Configure MapCanvas to prevent input conflicts
        ConfigureMapCanvas();
        
        // Fix multiple canvas conflicts
        FixMultipleCanvasConflicts();
        
        // Force fix UI raycasting
        ForceFixUIRaycasting();
        
        // Ensure buttons work
        EnsureButtonsWork();
        
        Debug.Log("[MapTileInfoUI] All UI issues automatically fixed!");
    }

    /// <summary>
    /// Public method to force ensure buttons work - can be called from other scripts
    /// </summary>
    public void ForceEnsureButtonsWork()
    {
        Debug.Log("[MapTileInfoUI] Force ensuring buttons work...");
        EnsureButtonsWork();
    }

    /// <summary>
    /// Force fix common UI raycasting issues
    /// </summary>
    private void ForceFixUIRaycasting()
    {
        Debug.Log("[MapTileInfoUI] Force fixing UI raycasting issues...");
        
        // Remove any separate TileInfoCanvas that might be interfering
        RemoveSeparateTileInfoCanvas();
        
        // Force fix Canvas settings
        var canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            // Ensure Canvas is properly configured
            canvas.enabled = true;
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0; // Keep at base level
            
            // Force add/enable GraphicRaycaster
            var raycaster = canvas.GetComponent<GraphicRaycaster>();
            if (raycaster == null)
            {
                raycaster = canvas.gameObject.AddComponent<GraphicRaycaster>();
                Debug.Log("[MapTileInfoUI] Added GraphicRaycaster to Canvas");
            }
            raycaster.enabled = true;
            
            // Ensure Canvas is on UI layer
            canvas.gameObject.layer = 5; // UI layer
        }
        
        // Force fix panel settings
        if (panelRoot != null)
        {
            panelRoot.layer = 5; // UI layer
            
            // Remove any blocking colliders
            var colliders = panelRoot.GetComponents<Collider>();
            foreach (var collider in colliders)
            {
                Debug.LogWarning($"[MapTileInfoUI] Removing blocking collider: {collider.GetType().Name}");
                DestroyImmediate(collider);
            }
            
            // Fix CanvasGroup if present
            var panelCanvasGroup = panelRoot.GetComponent<CanvasGroup>();
            if (panelCanvasGroup != null)
            {
                panelCanvasGroup.interactable = true;
                panelCanvasGroup.blocksRaycasts = true;
                panelCanvasGroup.alpha = 1f;
            }
        }
        
        // Force fix button settings
        if (goToBattleButton != null)
        {
            goToBattleButton.interactable = true;
            goToBattleButton.enabled = true;
            
            var buttonImage = goToBattleButton.GetComponent<Image>();
            if (buttonImage != null)
            {
                buttonImage.raycastTarget = true;
                buttonImage.enabled = true;
            }
        }
        
        if (closeButton != null)
        {
            closeButton.interactable = true;
            closeButton.enabled = true;
            
            var buttonImage = closeButton.GetComponent<Image>();
            if (buttonImage != null)
            {
                buttonImage.raycastTarget = true;
                buttonImage.enabled = true;
            }
        }
        
        // Force UI update
        Canvas.ForceUpdateCanvases();
        
        Debug.Log("[MapTileInfoUI] UI raycasting fixes applied");
    }
    
    /// <summary>
    /// Fix multiple Canvas conflicts that prevent UI raycasting
    /// </summary>
    private void FixMultipleCanvasConflicts()
    {
        Debug.Log("[MapTileInfoUI] Fixing multiple Canvas conflicts...");
        
        // Remove any separate TileInfoCanvas that might be interfering
        RemoveSeparateTileInfoCanvas();
        
        // Find all Canvases
        var allCanvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        
        // Find the main UI Canvas - prioritize by name and hierarchy position
        var mainCanvas = allCanvases.FirstOrDefault(c => c.name == "Canvas");
        var mapCanvas = allCanvases.FirstOrDefault(c => c.name == "MapCanvas");
        
        if (mainCanvas != null)
        {
            Debug.Log("[MapTileInfoUI] Found main Canvas - checking configuration...");
            
            // DON'T change the main Canvas settings - just verify they're correct
            if (!mainCanvas.enabled)
            {
                mainCanvas.enabled = true;
                Debug.Log("[MapTileInfoUI] Enabled main Canvas");
            }
            
            // DON'T change renderMode or sortingOrder - preserve existing settings
            Debug.Log($"[MapTileInfoUI] Main Canvas settings preserved - RenderMode: {mainCanvas.renderMode}, SortingOrder: {mainCanvas.sortingOrder}");
            
            // Only ensure GraphicRaycaster is enabled
            var mainRaycaster = mainCanvas.GetComponent<GraphicRaycaster>();
            if (mainRaycaster != null && !mainRaycaster.enabled)
            {
                mainRaycaster.enabled = true;
                Debug.Log("[MapTileInfoUI] Enabled main Canvas GraphicRaycaster");
            }
            else if (mainRaycaster == null)
            {
                mainRaycaster = mainCanvas.gameObject.AddComponent<GraphicRaycaster>();
                Debug.Log("[MapTileInfoUI] Added GraphicRaycaster to main Canvas");
            }
            
            // Configure MapCanvas to NOT interfere with input
            if (mapCanvas != null)
            {
                Debug.Log("[MapTileInfoUI] Configuring MapCanvas to prevent input conflicts...");
                mapCanvas.enabled = true;
                mapCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                mapCanvas.sortingOrder = 1; // Slightly higher than main canvas
                mapCanvas.gameObject.layer = 5;
                
                // CRITICAL: Disable GraphicRaycaster on MapCanvas to prevent input conflicts
                var mapRaycaster = mapCanvas.GetComponent<GraphicRaycaster>();
                if (mapRaycaster != null)
                {
                    mapRaycaster.enabled = false;
                    Debug.Log("[MapTileInfoUI] Disabled GraphicRaycaster on MapCanvas to prevent input conflicts");
                }
            }
            
            // Don't move UI elements - this was causing the skewed selection highlight
            Debug.Log("[MapTileInfoUI] UI elements left in their current position to prevent layout issues");
            
            // Force UI update
            Canvas.ForceUpdateCanvases();
            
            Debug.Log("[MapTileInfoUI] Canvas conflicts fixed - UI should now work properly");
        }
        else
        {
            Debug.LogWarning("[MapTileInfoUI] Could not find main Canvas");
        }
    }
    
    /// <summary>
    /// Remove any separate TileInfoCanvas that might be interfering
    /// </summary>
    private void RemoveSeparateTileInfoCanvas()
    {
        Debug.Log("[MapTileInfoUI] Looking for separate TileInfoCanvas to remove...");
        
        var allCanvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        var tileInfoCanvas = allCanvases.FirstOrDefault(c => c.name == "TileInfoCanvas");
        
        if (tileInfoCanvas != null)
        {
            Debug.Log("[MapTileInfoUI] Found separate TileInfoCanvas - removing it to prevent conflicts...");
            
            // Don't move UI elements - this was causing layout issues
            Debug.Log("[MapTileInfoUI] UI elements left in their current position to prevent layout issues");
            
            // Destroy the separate TileInfoCanvas
            DestroyImmediate(tileInfoCanvas.gameObject);
            Debug.Log("[MapTileInfoUI] Removed separate TileInfoCanvas - conflicts should be resolved");
        }
        else
        {
            Debug.Log("[MapTileInfoUI] No separate TileInfoCanvas found");
        }
    }

    /// <summary>
    /// Check for multiple Canvases that might be interfering
    /// </summary>
    private void CheckMultipleCanvases()
    {
        Debug.Log("[MapTileInfoUI] Checking for multiple Canvases...");
        
        // Remove any separate TileInfoCanvas that might be interfering
        RemoveSeparateTileInfoCanvas();
        
        var allCanvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        Debug.Log($"[MapTileInfoUI] Found {allCanvases.Length} Canvases in scene");
        
        for (int i = 0; i < allCanvases.Length; i++)
        {
            var canvas = allCanvases[i];
            var raycaster = canvas.GetComponent<GraphicRaycaster>();
            
            Debug.Log($"[MapTileInfoUI] Canvas {i}: {canvas.name} - Enabled: {canvas.enabled}, RenderMode: {canvas.renderMode}, SortingOrder: {canvas.sortingOrder}, Layer: {canvas.gameObject.layer}");
            Debug.Log($"[MapTileInfoUI]   GraphicRaycaster: {(raycaster != null ? $"Enabled: {raycaster.enabled}" : "MISSING")}");
            
            // Check if this Canvas has our UI elements
            var hasOurUI = canvas.transform.Find("TileInfoPanel") != null || 
                           canvas.transform.Find("Tile Info") != null ||
                           canvas.GetComponentsInChildren<MapTileInfoUI>(true).Length > 0;
            
            if (hasOurUI)
            {
                Debug.Log($"[MapTileInfoUI]   *** This Canvas contains our UI elements ***");
            }
        }
        
        // Check if there are conflicting Canvas settings
        if (allCanvases.Length > 1)
        {
            Debug.LogWarning("[MapTileInfoUI] Multiple Canvases found - this might cause UI raycasting conflicts!");
            
            // Find the main UI Canvas - prioritize by name
            var mainCanvas = allCanvases.FirstOrDefault(c => c.name == "Canvas");
            if (mainCanvas != null)
            {
                Debug.Log($"[MapTileInfoUI] Main UI Canvas: {mainCanvas.name}");
            }
            else
            {
                // Fallback to first ScreenSpaceOverlay canvas
                var fallbackCanvas = allCanvases.FirstOrDefault(c => c.renderMode == RenderMode.ScreenSpaceOverlay);
                if (fallbackCanvas != null)
                {
                    Debug.Log($"[MapTileInfoUI] Fallback Main UI Canvas: {fallbackCanvas.name}");
                }
            }
        }
    }

    /// <summary>
    /// Check for UI raycasting issues that prevent button clicks
    /// </summary>
    private void CheckUIRaycastingIssues()
    {
        Debug.Log("[MapTileInfoUI] Checking UI raycasting issues...");
        
        // Check the Canvas hierarchy
        var canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            Debug.Log($"[MapTileInfoUI] Canvas: {canvas.name} - Enabled: {canvas.enabled}, RenderMode: {canvas.renderMode}, SortingOrder: {canvas.sortingOrder}");
            
            // Check if Canvas is on the correct layer
            Debug.Log($"[MapTileInfoUI] Canvas layer: {canvas.gameObject.layer} (should be 5 for UI)");
            
            // Check GraphicRaycaster
            var raycaster = canvas.GetComponent<GraphicRaycaster>();
            if (raycaster != null)
            {
                Debug.Log($"[MapTileInfoUI] GraphicRaycaster: Enabled: {raycaster.enabled}, BlockingObjects: {raycaster.blockingObjects}");
            }
            else
            {
                Debug.LogError("[MapTileInfoUI] No GraphicRaycaster found on Canvas!");
            }
            
            // Check CanvasGroup on Canvas
            var canvasGroup = canvas.GetComponent<CanvasGroup>();
            if (canvasGroup != null)
            {
                Debug.Log($"[MapTileInfoUI] Canvas CanvasGroup - Interactable: {canvasGroup.interactable}, BlocksRaycasts: {canvasGroup.blocksRaycasts}, Alpha: {canvasGroup.alpha}");
            }
        }
        else
        {
            Debug.LogError("[MapTileInfoUI] No Canvas found in parent hierarchy!");
        }
        
        // Check the panel itself
        if (panelRoot != null)
        {
            Debug.Log($"[MapTileInfoUI] Panel: {panelRoot.name} - Active: {panelRoot.activeInHierarchy}, Layer: {panelRoot.layer}");
            
            // Check if panel has any blocking components
            var panelCanvasGroup = panelRoot.GetComponent<CanvasGroup>();
            if (panelCanvasGroup != null)
            {
                Debug.Log($"[MapTileInfoUI] Panel CanvasGroup - Interactable: {panelCanvasGroup.interactable}, BlocksRaycasts: {panelCanvasGroup.blocksRaycasts}, Alpha: {panelCanvasGroup.alpha}");
            }
            
            // Check if panel has any blocking colliders
            var colliders = panelRoot.GetComponents<Collider>();
            foreach (var collider in colliders)
            {
                Debug.LogWarning($"[MapTileInfoUI] Panel has collider: {collider.GetType().Name} - Enabled: {collider.enabled}");
            }
        }
        
        // Check button raycast targets
        if (goToBattleButton != null)
        {
            var buttonImage = goToBattleButton.GetComponent<Image>();
            if (buttonImage != null)
            {
                Debug.Log($"[MapTileInfoUI] Battle button Image - RaycastTarget: {buttonImage.raycastTarget}, Enabled: {buttonImage.enabled}");
            }
            
            // Check button's parent objects for blocking
            var parent = goToBattleButton.transform.parent;
            while (parent != null)
            {
                var parentCanvasGroup = parent.GetComponent<CanvasGroup>();
                if (parentCanvasGroup != null)
                {
                    Debug.Log($"[MapTileInfoUI] Battle button parent {parent.name} CanvasGroup - Interactable: {parentCanvasGroup.interactable}, BlocksRaycasts: {parentCanvasGroup.blocksRaycasts}");
                }
                parent = parent.parent;
            }
        }
        
        if (closeButton != null)
        {
            var buttonImage = closeButton.GetComponent<Image>();
            if (buttonImage != null)
            {
                Debug.Log($"[MapTileInfoUI] Close button Image - RaycastTarget: {buttonImage.raycastTarget}, Enabled: {buttonImage.enabled}");
            }
        }
    }

    /// <summary>
    /// Temporary debug method to diagnose button issues
    /// </summary>
    [ContextMenu("Debug Button Issues")]
    public void DebugButtonIssues()
    {
        Debug.Log("=== BUTTON DEBUG DIAGNOSIS ===");
        
        // Check button references
        Debug.Log($"goToBattleButton: {(goToBattleButton != null ? "FOUND" : "NULL")}");
        Debug.Log($"closeButton: {(closeButton != null ? "FOUND" : "NULL")}");
        
        if (goToBattleButton != null)
        {
            Debug.Log($"Battle Button - Interactable: {goToBattleButton.interactable}");
            Debug.Log($"Battle Button - Enabled: {goToBattleButton.enabled}");
            var battleImage = goToBattleButton.GetComponent<Image>();
            Debug.Log($"Battle Button Image - RaycastTarget: {(battleImage != null ? battleImage.raycastTarget.ToString() : "NO IMAGE")}");
        }
        
        if (closeButton != null)
        {
            Debug.Log($"Close Button - Interactable: {closeButton.interactable}");
            Debug.Log($"Close Button - Enabled: {closeButton.enabled}");
            var closeImage = closeButton.GetComponent<Image>();
            Debug.Log($"Close Button Image - RaycastTarget: {(closeImage != null ? closeImage.raycastTarget.ToString() : "NO IMAGE")}");
        }
        
        // Check Canvas setup
        var canvas = GetComponentInParent<Canvas>();
        Debug.Log($"Parent Canvas: {(canvas != null ? canvas.name : "NONE")}");
        if (canvas != null)
        {
            var raycaster = canvas.GetComponent<GraphicRaycaster>();
            Debug.Log($"Canvas GraphicRaycaster: {(raycaster != null ? $"Enabled: {raycaster.enabled}" : "MISSING")}");
        }
        
        // Check EventSystem
        var eventSystem = FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>();
        Debug.Log($"EventSystem: {(eventSystem != null ? $"Enabled: {eventSystem.enabled}" : "MISSING")}");
        
        Debug.Log("=== END DEBUG ===");
    }

    /// <summary>
    /// Check for overlapping UI elements that might block button clicks
    /// </summary>
    [ContextMenu("Check for Blocking Elements")]
    public void CheckForBlockingElements()
    {
        Debug.Log("=== CHECKING FOR BLOCKING ELEMENTS ===");
        
        if (goToBattleButton == null || closeButton == null)
        {
            Debug.LogError("Buttons are null - cannot check for blocking elements");
            return;
        }
        
        // Get button world positions
        var battleButtonRect = goToBattleButton.GetComponent<RectTransform>();
        var closeButtonRect = closeButton.GetComponent<RectTransform>();
        
        if (battleButtonRect != null)
        {
            Vector3[] battleCorners = new Vector3[4];
            battleButtonRect.GetWorldCorners(battleCorners);
            Debug.Log($"Battle Button World Bounds: {battleCorners[0]} to {battleCorners[2]}");
        }
        
        if (closeButtonRect != null)
        {
            Vector3[] closeCorners = new Vector3[4];
            closeButtonRect.GetWorldCorners(closeCorners);
            Debug.Log($"Close Button World Bounds: {closeCorners[0]} to {closeCorners[2]}");
        }
        
        // Check for any UI elements that might be overlapping
        var allUIElements = FindObjectsByType<UnityEngine.UI.Graphic>(FindObjectsSortMode.None);
        int potentialBlockers = 0;
        
        foreach (var uiElement in allUIElements)
        {
            if (uiElement == null || uiElement == goToBattleButton.GetComponent<Image>() || 
                uiElement == closeButton.GetComponent<Image>())
                continue;
                
            if (uiElement.raycastTarget && uiElement.gameObject.activeInHierarchy)
            {
                var elementRect = uiElement.GetComponent<RectTransform>();
                if (elementRect != null)
                {
                    Vector3[] elementCorners = new Vector3[4];
                    elementRect.GetWorldCorners(elementCorners);
                    
                    // Simple overlap check
                    if (IsElementOverButton(uiElement, goToBattleButton) || 
                        IsElementOverButton(uiElement, closeButton))
                    {
                        Debug.LogWarning($"Potential blocking element: {uiElement.name} on {uiElement.gameObject.name}");
                        potentialBlockers++;
                    }
                }
            }
        }
        
        Debug.Log($"Found {potentialBlockers} potentially blocking UI elements");
        Debug.Log("=== END BLOCKING CHECK ===");
    }

    /// <summary>
    /// Test button click detection and add detailed logging
    /// </summary>
    [ContextMenu("Test Button Click Detection")]
    public void TestButtonClickDetection()
    {
        Debug.Log("=== TESTING BUTTON CLICK DETECTION ===");
        
        if (goToBattleButton != null)
        {
            // Remove existing listeners and add new ones with logging
            goToBattleButton.onClick.RemoveAllListeners();
            goToBattleButton.onClick.AddListener(() => {
                Debug.Log("🎯 BATTLE BUTTON CLICKED SUCCESSFULLY!");
                OnGoToBattle();
            });
            Debug.Log("✅ Battle button click listener added with logging");
        }
        
        if (closeButton != null)
        {
            // Remove existing listeners and add new ones with logging
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(() => {
                Debug.Log("🎯 CLOSE BUTTON CLICKED SUCCESSFULLY!");
                Hide();
            });
            Debug.Log("✅ Close button click listener added with logging");
        }
        
        // Force UI update
        Canvas.ForceUpdateCanvases();
        
        Debug.Log("=== BUTTON CLICK TESTING READY ===");
        Debug.Log("Now try clicking the buttons in the Game view!");
    }

    /// <summary>
    /// Add click event logging to existing buttons
    /// </summary>
    private void AddClickEventLogging()
    {
        if (goToBattleButton != null)
        {
            // Add a temporary click event to see if clicks are being detected
            goToBattleButton.onClick.AddListener(() => {
                Debug.Log("🎯 Battle button click event triggered!");
            });
        }
        
        if (closeButton != null)
        {
            // Add a temporary click event to see if clicks are being detected
            closeButton.onClick.AddListener(() => {
                Debug.Log("🎯 Close button click event triggered!");
            });
        }
    }

    /// <summary>
    /// Test if any UI input is working at all
    /// </summary>
    [ContextMenu("Test Basic UI Input")]
    public void TestBasicUIInput()
    {
        Debug.Log("=== TESTING BASIC UI INPUT ===");
        
        // Test if we can detect any input at all
        Debug.Log("Testing basic input detection...");
        
        // Check if we're in play mode
        if (!Application.isPlaying)
        {
            Debug.LogWarning("⚠️ This test only works in Play Mode!");
            return;
        }
        
        // Test if EventSystem is processing events
        var eventSystem = FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>();
        if (eventSystem != null)
        {
            Debug.Log($"✅ EventSystem found: {eventSystem.name}");
            Debug.Log($"✅ EventSystem enabled: {eventSystem.enabled}");
            
            // Check for input modules
            var inputModules = eventSystem.GetComponents<UnityEngine.EventSystems.BaseInputModule>();
            Debug.Log($"✅ Input modules found: {inputModules.Length}");
            
            foreach (var module in inputModules)
            {
                Debug.Log($"   - {module.GetType().Name}: {module.enabled}");
            }
        }
        else
        {
            Debug.LogError("❌ No EventSystem found!");
        }
        
        // Test if our Canvas is receiving input
        var canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            Debug.Log($"✅ Canvas found: {canvas.name}");
            Debug.Log($"✅ Canvas enabled: {canvas.enabled}");
            Debug.Log($"✅ Canvas renderMode: {canvas.renderMode}");
            
            var raycaster = canvas.GetComponent<GraphicRaycaster>();
            if (raycaster != null)
            {
                Debug.Log($"✅ GraphicRaycaster enabled: {raycaster.enabled}");
                Debug.Log($"✅ GraphicRaycaster blockingObjects: {raycaster.blockingObjects}");
            }
        }
        
        // Test if buttons are actually clickable
        if (goToBattleButton != null)
        {
            var buttonRect = goToBattleButton.GetComponent<RectTransform>();
            if (buttonRect != null)
            {
                Debug.Log($"✅ Battle button RectTransform active: {buttonRect.gameObject.activeInHierarchy}");
                Debug.Log($"✅ Battle button RectTransform size: {buttonRect.sizeDelta}");
                Debug.Log($"✅ Battle button RectTransform position: {buttonRect.position}");
            }
        }
        
        Debug.Log("=== BASIC UI INPUT TEST COMPLETE ===");
        Debug.Log("If all checks pass but buttons still don't work, there's a deeper input system issue.");
    }

    /// <summary>
    /// Monitor Canvas property changes to find what's resetting settings
    /// </summary>
    [ContextMenu("Monitor Canvas Changes")]
    public void MonitorCanvasChanges()
    {
        Debug.Log("=== MONITORING CANVAS CHANGES ===");
        
        var canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            Debug.Log($"🔍 Monitoring Canvas: {canvas.name}");
            
            // Store current settings
            var currentShaderChannels = canvas.additionalShaderChannels;
            Debug.Log($"📝 Current shader channels: {currentShaderChannels}");
            
            // Start monitoring
            StartCoroutine(MonitorCanvasCoroutine(canvas, currentShaderChannels));
        }
        else
        {
            Debug.LogError("❌ No Canvas found to monitor!");
        }
    }
    
    private System.Collections.IEnumerator MonitorCanvasCoroutine(Canvas canvas, AdditionalCanvasShaderChannels initialChannels)
    {
        Debug.Log("👀 Starting Canvas monitoring...");
        
        while (true)
        {
            yield return new WaitForSeconds(0.5f); // Check every 0.5 seconds
            
            var currentChannels = canvas.additionalShaderChannels;
            if (currentChannels != initialChannels)
            {
                Debug.LogWarning($"🚨 CANVAS CHANGED! Shader channels changed from {initialChannels} to {currentChannels}");
                Debug.LogWarning($"🚨 This happened at frame: {Time.frameCount}");
                
                // Try to fix it immediately
                canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.None;
                Debug.Log("🔧 Attempted to fix shader channels back to None");
                
                // Update our reference
                initialChannels = canvas.additionalShaderChannels;
            }
        }
    }
    
    /// <summary>
    /// Force fix Canvas shader channels permanently
    /// </summary>
    [ContextMenu("Force Fix Canvas Shader Channels")]
    public void ForceFixCanvasShaderChannels()
    {
        Debug.Log("=== FORCING CANVAS SHADER CHANNEL FIX ===");
        
        var canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            // Force set to None
            canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.None;
            Debug.Log("✅ Set Canvas shader channels to None");
            
            // Force update
            Canvas.ForceUpdateCanvases();
            Debug.Log("✅ Forced Canvas update");
            
            // Verify the change
            var currentChannels = canvas.additionalShaderChannels;
            Debug.Log($"✅ Current shader channels: {currentChannels}");
            
            if (currentChannels == AdditionalCanvasShaderChannels.None)
            {
                Debug.Log("🎉 Canvas shader channels successfully fixed!");
            }
            else
            {
                Debug.LogError("❌ Failed to fix Canvas shader channels!");
            }
        }
        else
        {
            Debug.LogError("❌ No Canvas found!");
        }
    }
}

