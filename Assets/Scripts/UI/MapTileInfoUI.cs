using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Linq; // Added for .Where()
using System.Collections.Generic; // Added for List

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

    public System.Action OnOpened;
    public System.Action OnClosed;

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
        // NEW: Check for duplicate panels and fix them
        CheckForDuplicatePanels();
        
        // Auto-wire common children if fields were not assigned in the Inspector
        AutoWireChildrenIfMissing();

        // NEW: Ensure panel starts completely hidden
        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
            Debug.Log("[MapTileInfoUI] Awake - panel hidden initially");
        }

        if (goToBattleButton != null)
            goToBattleButton.onClick.AddListener(OnGoToBattle);
        else
            Debug.LogWarning("[MapTileInfoUI] goToBattleButton is not assigned and could not be auto-found.");

        if (closeButton != null)
            closeButton.onClick.AddListener(Hide);
        else
            Debug.LogWarning("[MapTileInfoUI] closeButton is not assigned and could not be auto-found.");

        // Fix raycast blocking issues
        FixRaycastBlocking();

        Debug.Log("[MapTileInfoUI] Awake - listeners registered and panel hidden");
    }
    
    private void Start()
    {
        // NEW: Double-check that the panel is hidden after all components are initialized
        if (panelRoot != null && panelRoot.activeInHierarchy)
        {
            Debug.Log("[MapTileInfoUI] Start - ensuring panel is hidden");
            panelRoot.SetActive(false);
        }
        
        // NEW: Also check if we have any duplicate panels that need cleanup
        CheckForDuplicatePanels();
    }
    
    private void CheckForDuplicatePanels()
    {
        Debug.Log("[MapTileInfoUI] Checking for duplicate panels...");
        
        // NEW: First, ensure any visible blank panels are hidden
        var allVisiblePanels = FindObjectsByType<GameObject>(FindObjectsSortMode.None)
            .Where(go => (go.name.Contains("TileInfoPanel") || go.name.Contains("Tile Info")) && go.activeInHierarchy)
            .ToArray();
            
        if (allVisiblePanels.Length > 1)
        {
            Debug.LogWarning($"[MapTileInfoUI] Found {allVisiblePanels.Length} visible TileInfoPanel GameObjects! Hiding extras...");
            
            // Keep only the first one visible, hide the rest
            for (int i = 1; i < allVisiblePanels.Length; i++)
            {
                Debug.LogWarning($"[MapTileInfoUI] Hiding duplicate visible panel: {allVisiblePanels[i].name}");
                allVisiblePanels[i].SetActive(false);
            }
        }
        
        // Find all MapTileInfoUI components in the scene
        var allTileInfoUIs = FindObjectsByType<MapTileInfoUI>(FindObjectsSortMode.None);
        
        if (allTileInfoUIs.Length > 1)
        {
            Debug.LogWarning($"[MapTileInfoUI] Found {allTileInfoUIs.Length} MapTileInfoUI components! This will cause issues.");
            
            // NEW: Check if any of these were created by the auto-binder
            var autoBinderCreated = new List<MapTileInfoUI>();
            var manuallyCreated = new List<MapTileInfoUI>();
            
            foreach (var tileInfoUI in allTileInfoUIs)
            {
                // Check if this component was created by the auto-binder
                bool isAutoBinderCreated = false;
                
                // Look for TileInfoPanelAutoBinder component on the same GameObject
                if (tileInfoUI.gameObject.GetComponent<TileInfoPanelAutoBinder>() != null)
                {
                    isAutoBinderCreated = true;
                }
                
                // Also check if the GameObject name suggests it's auto-created
                if (tileInfoUI.gameObject.name == "TileInfoPanel" && 
                    tileInfoUI.gameObject.scene.name != "DontDestroyOnLoad")
                {
                    // Check if this is the first one we've seen
                    if (autoBinderCreated.Count == 0)
                    {
                        // Keep the first one, mark others as duplicates
                        autoBinderCreated.Add(tileInfoUI);
                    }
                    else
                    {
                        isAutoBinderCreated = true;
                    }
                }
                
                if (isAutoBinderCreated)
                {
                    autoBinderCreated.Add(tileInfoUI);
                }
                else
                {
                    manuallyCreated.Add(tileInfoUI);
                }
            }
            
            Debug.Log($"[MapTileInfoUI] Found {autoBinderCreated.Count} auto-binder created and {manuallyCreated.Count} manually created components");
            
            // Keep only the first auto-binder created one, remove all others
            if (autoBinderCreated.Count > 1)
            {
                Debug.LogWarning($"[MapTileInfoUI] Found {autoBinderCreated.Count} auto-binder created components. Removing duplicates...");
                
                // Keep only the first auto-binder created one
                for (int i = 1; i < autoBinderCreated.Count; i++)
                {
                    Debug.LogWarning($"[MapTileInfoUI] Removing duplicate auto-binder MapTileInfoUI component on {autoBinderCreated[i].gameObject.name}");
                    DestroyImmediate(autoBinderCreated[i]);
                }
            }
            
            // If we still have multiple, disable the extras
            allTileInfoUIs = FindObjectsByType<MapTileInfoUI>(FindObjectsSortMode.None);
            if (allTileInfoUIs.Length > 1)
            {
                Debug.LogWarning($"[MapTileInfoUI] Still have {allTileInfoUIs.Length} components after cleanup. Disabling extras...");
                for (int i = 1; i < allTileInfoUIs.Length; i++)
                {
                    Debug.LogWarning($"[MapTileInfoUI] Disabling remaining duplicate MapTileInfoUI component on {allTileInfoUIs[i].gameObject.name}");
                    allTileInfoUIs[i].enabled = false;
                    allTileInfoUIs[i].gameObject.SetActive(false);
                }
            }
        }
        
        // Also check for duplicate TileInfoPanel GameObjects
        var allTileInfoPanels = FindObjectsByType<GameObject>(FindObjectsSortMode.None)
            .Where(go => go.name.Contains("TileInfoPanel") || go.name.Contains("Tile Info"))
            .ToArray();
            
        if (allTileInfoPanels.Length > 1)
        {
            Debug.LogWarning($"[MapTileInfoUI] Found {allTileInfoPanels.Length} TileInfoPanel GameObjects! This will cause issues.");
            
            // Keep only the first one, disable the rest
            for (int i = 1; i < allTileInfoPanels.Length; i++)
            {
                Debug.LogWarning($"[MapTileInfoUI] Disabling duplicate TileInfoPanel GameObject: {allTileInfoPanels[i].name}");
                allTileInfoPanels[i].SetActive(false);
            }
        }
        
        // NEW: Ensure the panel starts hidden
        if (panelRoot != null && panelRoot.activeInHierarchy)
        {
            Debug.Log("[MapTileInfoUI] Hiding panel initially to prevent blank display");
            panelRoot.SetActive(false);
        }
    }

    private void AutoWireChildrenIfMissing()
    {
        // NEW: If panelRoot is not set, find the TileInfoPanel child
        if (panelRoot == null)
        {
            // Look for a child named "TileInfoPanel" or containing "Tile Info"
            var tileInfoPanel = GetComponentsInChildren<Transform>(includeInactive: true)
                .FirstOrDefault(t => t.name.Contains("TileInfoPanel") || t.name.Contains("Tile Info"));
            
            if (tileInfoPanel != null)
            {
                panelRoot = tileInfoPanel.gameObject;
                Debug.Log($"[MapTileInfoUI] Auto-wired panelRoot to: {panelRoot.name}");
            }
            else
            {
                // Fallback: assume this component is placed on the panel
                panelRoot = gameObject;
                Debug.LogWarning("[MapTileInfoUI] Could not find TileInfoPanel child, using current GameObject as panelRoot");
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

    public void Hide()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
        Debug.Log("[MapTileInfoUI] Hide called - panel hidden");
        OnClosed?.Invoke();
        EnableTilemapInteraction(); // Re-enable tilemap interaction when hiding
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

    private void ApplyAndShow(string header, string details, int energyCost)
    {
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

        // NEW: Ensure we're using the existing panel, not creating a new one
        if (panelRoot != null)
        {
            // Make sure the panel is active but check if it's the right one
            if (!panelRoot.activeInHierarchy)
            {
                panelRoot.SetActive(true);
                Debug.Log("[MapTileInfoUI] Activated existing TileInfoPanel");
            }
            else
            {
                Debug.Log("[MapTileInfoUI] TileInfoPanel was already active");
            }
        }
        else
        {
            Debug.LogWarning("[MapTileInfoUI] No panelRoot assigned! Cannot show panel.");
            return;
        }
            
        // NEW: Disable tilemap interaction when panel is shown
        DisableTilemapInteraction();
        
        Debug.Log("[MapTileInfoUI] ApplyAndShow - panel shown");
        OnOpened?.Invoke();
    }
    
    private void DisableTilemapInteraction()
    {
        Debug.Log("[MapTileInfoUI] Disabling tilemap interaction...");
        
        // Find and disable the TilemapInteractionManager
        var tilemapInteraction = FindFirstObjectByType<TilemapInteractionManager>();
        if (tilemapInteraction != null)
        {
            // Store reference to re-enable later
            if (tilemapInteraction.gameObject.GetComponent<TilemapInteractionManager>() != null)
            {
                tilemapInteraction.enabled = false;
                Debug.Log("[MapTileInfoUI] Disabled TilemapInteractionManager");
            }
        }
        
        // Also disable any other tilemap-related components
        var tilemapSelectors = FindObjectsByType<HexTileSelector>(FindObjectsSortMode.None);
        foreach (var selector in tilemapSelectors)
        {
            if (selector != null)
            {
                selector.enabled = false;
            }
        }
        Debug.Log($"[MapTileInfoUI] Disabled {tilemapSelectors.Length} HexTileSelector components");
    }
    
    private void EnableTilemapInteraction()
    {
        Debug.Log("[MapTileInfoUI] Re-enabling tilemap interaction...");
        
        // Re-enable the TilemapInteractionManager
        var tilemapInteraction = FindFirstObjectByType<TilemapInteractionManager>();
        if (tilemapInteraction != null)
        {
            tilemapInteraction.enabled = true;
            Debug.Log("[MapTileInfoUI] Re-enabled TilemapInteractionManager");
        }
        
        // Re-enable HexTileSelector components
        var tilemapSelectors = FindObjectsByType<HexTileSelector>(FindObjectsSortMode.None);
        foreach (var selector in tilemapSelectors)
        {
            if (selector != null)
            {
                selector.enabled = true;
            }
        }
        Debug.Log($"[MapTileInfoUI] Re-enabled {tilemapSelectors.Length} HexTileSelector components");
    }

    private void ShowFallback(string message)
    {
        if (titleText != null) titleText.text = "Tile";
        if (detailsText != null) detailsText.text = message;
        if (rewardText != null) rewardText.text = "Potential Reward: Unknown";
        if (costText != null) costText.text = string.Empty;
        if (panelRoot != null) panelRoot.SetActive(true);
    }

    private void OnGoToBattle()
    {
        Debug.Log("[MapTileInfoUI] Go To Battle clicked");
        // Persist selected reward to the battle context
        if (!string.IsNullOrEmpty(selectedRewardDescription))
        {
            if (selectedRewardIsCard)
            {
                // Extract name after "Card: "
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
        else
        {
            Debug.LogError("[MapTileInfoUI] Battle scene name is not set.");
        }
    }

    private void FixRaycastBlocking()
    {
        Debug.Log("[MapTileInfoUI] Starting comprehensive raycast blocking fix...");
        
        // NEW: Force enable raycast target on buttons first
        ForceEnableButtonRaycastTargets();
        
        // Fix the panel image itself
        var panelImage = panelRoot?.GetComponent<Image>();
        if (panelImage != null)
        {
            panelImage.raycastTarget = false;
            Debug.Log("[MapTileInfoUI] Disabled raycast target on panel image");
        }
        
        // Fix parent UI elements
        var parentImage = transform.parent?.GetComponent<Image>();
        if (parentImage != null)
        {
            parentImage.raycastTarget = false;
            Debug.Log("[MapTileInfoUI] Disabled raycast target on parent image");
        }
        
        // Check for any other blocking UI elements in the hierarchy
        var blockingImages = GetComponentsInParent<Image>();
        foreach (var img in blockingImages)
        {
            if (img != panelImage && img != parentImage && img.raycastTarget)
            {
                img.raycastTarget = false;
                Debug.Log($"[MapTileInfoUI] Disabled raycast target on {img.name}");
            }
        }
        
        // NEW: Ensure the panel is properly positioned in the UI hierarchy
        EnsurePanelBlocksTilemap();
        
        // NEW: Comprehensive fix for the entire scene
        FixAllBlockingUIElements();
        
        // NEW: Final button check
        FinalButtonCheck();
    }
    
    private void ForceEnableButtonRaycastTargets()
    {
        Debug.Log("[MapTileInfoUI] Force enabling raycast targets on buttons...");
        
        // Force enable raycast target on Battle button
        if (goToBattleButton != null)
        {
            var buttonImage = goToBattleButton.GetComponent<Image>();
            if (buttonImage != null)
            {
                buttonImage.raycastTarget = true;
                Debug.Log("[MapTileInfoUI] Force enabled raycast target on Battle button");
            }
            
            // Also ensure the button is interactable
            goToBattleButton.interactable = true;
            Debug.Log("[MapTileInfoUI] Ensured Battle button is interactable");
        }
        
        // Force enable raycast target on Close button
        if (closeButton != null)
        {
            var buttonImage = closeButton.GetComponent<Image>();
            if (buttonImage != null)
            {
                buttonImage.raycastTarget = true;
                Debug.Log("[MapTileInfoUI] Force enabled raycast target on Close button");
            }
            
            // Also ensure the button is interactable
            closeButton.interactable = true;
            Debug.Log("[MapTileInfoUI] Ensured Close button is interactable");
        }
    }
    
    private void FinalButtonCheck()
    {
        Debug.Log("[MapTileInfoUI] Performing final button check...");
        
        if (goToBattleButton != null)
        {
            var buttonImage = goToBattleButton.GetComponent<Image>();
            var buttonRect = goToBattleButton.GetComponent<RectTransform>();
            
            Debug.Log($"[MapTileInfoUI] Battle button - Active: {goToBattleButton.gameObject.activeInHierarchy}, " +
                     $"Interactable: {goToBattleButton.interactable}, " +
                     $"RaycastTarget: {buttonImage?.raycastTarget}, " +
                     $"Size: {buttonRect?.sizeDelta}, " +
                     $"Position: {buttonRect?.anchoredPosition}");
        }
        
        if (closeButton != null)
        {
            var buttonImage = closeButton.GetComponent<Image>();
            var buttonRect = closeButton.GetComponent<RectTransform>();
            
            Debug.Log($"[MapTileInfoUI] Close button - Active: {closeButton.gameObject.activeInHierarchy}, " +
                     $"Interactable: {closeButton.interactable}, " +
                     $"RaycastTarget: {buttonImage?.raycastTarget}, " +
                     $"Size: {buttonRect?.sizeDelta}, " +
                     $"Position: {buttonRect?.anchoredPosition}");
        }
    }
    
    private void EnsurePanelBlocksTilemap()
    {
        Debug.Log("[MapTileInfoUI] Ensuring panel properly blocks tilemap interactions...");
        
        // Make sure the panel is on the UI layer (Layer 5)
        if (panelRoot != null && panelRoot.layer != 5)
        {
            panelRoot.layer = 5;
            Debug.Log("[MapTileInfoUI] Set panel to UI layer (5)");
        }
        
        // Ensure the panel has a proper Canvas component
        var canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            // Make sure the Canvas is set to Screen Space - Overlay
            if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                Debug.Log("[MapTileInfoUI] Set Canvas to Screen Space - Overlay mode");
            }
            
            // Ensure the Canvas has proper sorting order
            if (canvas.sortingOrder < 100)
            {
                canvas.sortingOrder = 100;
                Debug.Log("[MapTileInfoUI] Set Canvas sorting order to 100");
            }
        }
        
        // Ensure the panel has proper RectTransform settings
        var rectTransform = panelRoot?.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            // Make sure the panel covers the full screen area
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.sizeDelta = Vector2.zero;
            rectTransform.anchoredPosition = Vector2.zero;
            Debug.Log("[MapTileInfoUI] Set panel to full screen coverage");
        }
        
        // Ensure the panel is active and visible
        if (panelRoot != null)
        {
            panelRoot.SetActive(true);
            Debug.Log("[MapTileInfoUI] Ensured panel is active");
        }
        
        // NEW: Check and fix UI hierarchy issues
        CheckAndFixUIHierarchy();
    }
    
    private void CheckAndFixUIHierarchy()
    {
        Debug.Log("[MapTileInfoUI] Checking and fixing UI hierarchy...");
        
        // Check if we have an EventSystem
        var eventSystem = FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>();
        if (eventSystem == null)
        {
            Debug.LogWarning("[MapTileInfoUI] No EventSystem found! Creating one...");
            var eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystemObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }
        
        // Check Canvas hierarchy
        var canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            // Ensure Canvas has a CanvasScaler
            var canvasScaler = canvas.GetComponent<CanvasScaler>();
            if (canvasScaler == null)
            {
                Debug.LogWarning("[MapTileInfoUI] Canvas missing CanvasScaler! Adding one...");
                canvasScaler = canvas.gameObject.AddComponent<CanvasScaler>();
                canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                canvasScaler.referenceResolution = new Vector2(1920, 1080);
            }
            
            // Ensure Canvas has a GraphicRaycaster
            var graphicRaycaster = canvas.GetComponent<GraphicRaycaster>();
            if (graphicRaycaster == null)
            {
                Debug.LogWarning("[MapTileInfoUI] Canvas missing GraphicRaycaster! Adding one...");
                graphicRaycaster = canvas.gameObject.AddComponent<GraphicRaycaster>();
            }
        }
        
        // Check if buttons are properly parented
        if (goToBattleButton != null && goToBattleButton.transform.parent == null)
        {
            Debug.LogWarning("[MapTileInfoUI] Battle button has no parent! This will cause issues.");
        }
        
        if (closeButton != null && closeButton.transform.parent == null)
        {
            Debug.LogWarning("[MapTileInfoUI] Close button has no parent! This will cause issues.");
        }
    }
    
    private void FixAllBlockingUIElements()
    {
        Debug.Log("[MapTileInfoUI] Starting comprehensive UI raycast fix...");
        
        // Find all UI elements with raycast target enabled
        var allUIElements = FindObjectsByType<UnityEngine.UI.Graphic>(FindObjectsSortMode.None);
        int fixedCount = 0;
        
        foreach (var uiElement in allUIElements)
        {
            if (uiElement.raycastTarget)
            {
                // Only disable raycast target on non-interactive elements
                // Keep it enabled on buttons, input fields, etc.
                if (ShouldDisableRaycastTarget(uiElement))
                {
                    uiElement.raycastTarget = false;
                    fixedCount++;
                    Debug.Log($"[MapTileInfoUI] Fixed raycast target on: {uiElement.name}");
                }
            }
        }
        
        Debug.Log($"[MapTileInfoUI] Fixed raycast target on {fixedCount} UI elements");
    }
    
    private bool ShouldDisableRaycastTarget(UnityEngine.UI.Graphic uiElement)
    {
        // Keep raycast target enabled on interactive elements
        if (uiElement.GetComponent<Button>() != null) return false;
        if (uiElement.GetComponent<InputField>() != null) return false;
        if (uiElement.GetComponent<TMP_InputField>() != null) return false;
        if (uiElement.GetComponent<ScrollRect>() != null) return false;
        if (uiElement.GetComponent<Slider>() != null) return false;
        if (uiElement.GetComponent<Toggle>() != null) return false;
        if (uiElement.GetComponent<Dropdown>() != null) return false;
        
        // Keep raycast target enabled on the specific buttons we need
        if (uiElement.name.Contains("Button")) return false;
        if (uiElement.name.Contains("Close")) return false;
        if (uiElement.name.Contains("Battle")) return false;
        
        // Disable on everything else (panels, backgrounds, containers, etc.)
        return true;
    }
    
    [ContextMenu("Fix Tile Info Panel Buttons")]
    public void FixTileInfoPanelButtons()
    {
        Debug.Log("[MapTileInfoUI] Manually fixing Tile Info panel buttons...");
        
        // Ensure the buttons themselves have raycast target enabled
        if (goToBattleButton != null)
        {
            var buttonImage = goToBattleButton.GetComponent<Image>();
            if (buttonImage != null)
            {
                buttonImage.raycastTarget = true;
                Debug.Log("[MapTileInfoUI] Enabled raycast target on Battle button");
            }
        }
        
        if (closeButton != null)
        {
            var buttonImage = closeButton.GetComponent<Image>();
            if (buttonImage != null)
            {
                buttonImage.raycastTarget = true;
                Debug.Log("[MapTileInfoUI] Enabled raycast target on Close button");
            }
        }
        
        // Fix the panel and parent elements
        FixRaycastBlocking();
        
        // Test button functionality
        TestButtonFunctionality();
    }
    
    [ContextMenu("Test Button Functionality")]
    public void TestButtonFunctionality()
    {
        Debug.Log("[MapTileInfoUI] Testing button functionality...");
        
        if (goToBattleButton != null)
        {
            Debug.Log($"[MapTileInfoUI] Battle button - Interactable: {goToBattleButton.interactable}, RaycastTarget: {goToBattleButton.GetComponent<Image>()?.raycastTarget}");
        }
        
        if (closeButton != null)
        {
            Debug.Log($"[MapTileInfoUI] Close button - Interactable: {closeButton.interactable}, RaycastTarget: {closeButton.GetComponent<Image>()?.raycastTarget}");
        }
    }
    
    [ContextMenu("Test Tilemap Blocking")]
    public void TestTilemapBlocking()
    {
        Debug.Log("[MapTileInfoUI] Testing tilemap blocking functionality...");
        
        // Test disabling tilemap interaction
        DisableTilemapInteraction();
        
        // Wait a moment
        StartCoroutine(TestTilemapBlockingCoroutine());
    }
    
    [ContextMenu("Fix Duplicate Panels")]
    public void FixDuplicatePanelsManual()
    {
        Debug.Log("[MapTileInfoUI] Manually fixing duplicate panels...");
        CheckForDuplicatePanels();
        FixRaycastBlocking();
    }
    
    [ContextMenu("Force Fix All Issues")]
    public void ForceFixAllIssues()
    {
        Debug.Log("[MapTileInfoUI] Force fixing all issues...");
        
        // Fix duplicates
        CheckForDuplicatePanels();
        
        // Force fix raycast blocking
        FixRaycastBlocking();
        
        // Force enable buttons
        ForceEnableButtonRaycastTargets();
        
        // Final check
        FinalButtonCheck();
        
        Debug.Log("[MapTileInfoUI] All issues should now be fixed!");
    }
    
    [ContextMenu("Clean Up Auto-Binder Issues")]
    public void CleanUpAutoBinderIssues()
    {
        Debug.Log("[MapTileInfoUI] Cleaning up auto-binder issues...");
        
        // NEW: First, try to disable the auto-binder itself
        DisableAutoBinder();
        
        // Find all MapTileInfoUI components
        var allTileInfoUIs = FindObjectsByType<MapTileInfoUI>(FindObjectsSortMode.None);
        
        if (allTileInfoUIs.Length > 1)
        {
            Debug.LogWarning($"[MapTileInfoUI] Found {allTileInfoUIs.Length} MapTileInfoUI components. Cleaning up...");
            
            // Find the one that should be kept (the one on the active panel)
            MapTileInfoUI componentToKeep = null;
            
            foreach (var tileInfoUI in allTileInfoUIs)
            {
                if (tileInfoUI.gameObject.activeInHierarchy && 
                    tileInfoUI.gameObject.name.Contains("TileInfoPanel"))
                {
                    componentToKeep = tileInfoUI;
                    break;
                }
            }
            
            // If no active one found, keep the first one
            if (componentToKeep == null)
            {
                componentToKeep = allTileInfoUIs[0];
            }
            
            Debug.Log($"[MapTileInfoUI] Keeping component on: {componentToKeep.gameObject.name}");
            
            // Remove all others
            foreach (var tileInfoUI in allTileInfoUIs)
            {
                if (tileInfoUI != componentToKeep)
                {
                    Debug.LogWarning($"[MapTileInfoUI] Removing duplicate component on: {tileInfoUI.gameObject.name}");
                    DestroyImmediate(tileInfoUI);
                }
            }
        }
        
        // Also clean up any inactive TileInfoPanel GameObjects
        var allTileInfoPanels = FindObjectsByType<GameObject>(FindObjectsSortMode.None)
            .Where(go => go.name.Contains("TileInfoPanel") || go.name.Contains("Tile Info"))
            .ToArray();
            
        if (allTileInfoPanels.Length > 1)
        {
            Debug.LogWarning($"[MapTileInfoUI] Found {allTileInfoPanels.Length} TileInfoPanel GameObjects. Cleaning up...");
            
            // Keep only the active one
            GameObject panelToKeep = null;
            foreach (var panel in allTileInfoPanels)
            {
                if (panel.activeInHierarchy)
                {
                    panelToKeep = panel;
                    break;
                }
            }
            
            if (panelToKeep == null)
            {
                panelToKeep = allTileInfoPanels[0];
            }
            
            Debug.Log($"[MapTileInfoUI] Keeping panel: {panelToKeep.name}");
            
            // Deactivate all others
            foreach (var panel in allTileInfoPanels)
            {
                if (panel != panelToKeep)
                {
                    Debug.LogWarning($"[MapTileInfoUI] Deactivating duplicate panel: {panel.name}");
                    panel.SetActive(false);
                }
            }
        }
        
        Debug.Log("[MapTileInfoUI] Auto-binder cleanup complete!");
    }
    
    [ContextMenu("Disable Auto-Binder")]
    public void DisableAutoBinder()
    {
        Debug.Log("[MapTileInfoUI] Disabling auto-binder...");
        
        // Find and disable all TileInfoPanelAutoBinder components
        var autoBinders = FindObjectsByType<TileInfoPanelAutoBinder>(FindObjectsSortMode.None);
        
        if (autoBinders.Length > 0)
        {
            Debug.LogWarning($"[MapTileInfoUI] Found {autoBinders.Length} TileInfoPanelAutoBinder components. Disabling them...");
            
            foreach (var autoBinder in autoBinders)
            {
                if (autoBinder != null)
                {
                    autoBinder.enabled = false;
                    Debug.Log($"[MapTileInfoUI] Disabled auto-binder on: {autoBinder.gameObject.name}");
                }
            }
        }
        else
        {
            Debug.Log("[MapTileInfoUI] No TileInfoPanelAutoBinder components found.");
        }
    }
    
    [ContextMenu("Remove Auto-Binder Completely")]
    public void RemoveAutoBinderCompletely()
    {
        Debug.Log("[MapTileInfoUI] Removing auto-binder completely...");
        
        // Find and destroy all TileInfoPanelAutoBinder components
        var autoBinders = FindObjectsByType<TileInfoPanelAutoBinder>(FindObjectsSortMode.None);
        
        if (autoBinders.Length > 0)
        {
            Debug.LogWarning($"[MapTileInfoUI] Found {autoBinders.Length} TileInfoPanelAutoBinder components. Removing them completely...");
            
            foreach (var autoBinder in autoBinders)
            {
                if (autoBinder != null)
                {
                    Debug.Log($"[MapTileInfoUI] Removing auto-binder from: {autoBinder.gameObject.name}");
                    DestroyImmediate(autoBinder);
                }
            }
        }
        else
        {
            Debug.Log("[MapTileInfoUI] No TileInfoPanelAutoBinder components found.");
        }
        
        // Also clean up any duplicate panels that might have been created
        CheckForDuplicatePanels();
    }
    
    [ContextMenu("Fix Startup Panel Issue")]
    public void FixStartupPanelIssue()
    {
        Debug.Log("[MapTileInfoUI] Fixing startup panel issue...");
        
        // First, remove auto-binder
        RemoveAutoBinderCompletely();
        
        // Then, ensure all panels are hidden
        var allPanels = FindObjectsByType<GameObject>(FindObjectsSortMode.None)
            .Where(go => go.name.Contains("TileInfoPanel") || go.name.Contains("Tile Info"))
            .ToArray();
            
        foreach (var panel in allPanels)
        {
            if (panel.activeInHierarchy)
            {
                Debug.Log($"[MapTileInfoUI] Hiding panel: {panel.name}");
                panel.SetActive(false);
            }
        }
        
        // Finally, ensure our panelRoot is properly set and hidden
        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
            Debug.Log($"[MapTileInfoUI] Ensured {panelRoot.name} is hidden");
        }
        
        Debug.Log("[MapTileInfoUI] Startup panel issue should now be fixed!");
    }
    
    private System.Collections.IEnumerator TestTilemapBlockingCoroutine()
    {
        yield return new WaitForSeconds(2f);
        
        Debug.Log("[MapTileInfoUI] Re-enabling tilemap interaction after test...");
        EnableTilemapInteraction();
    }
}

