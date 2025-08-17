using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using TMPro;
using System.Collections;
using System.Linq; // Added for .Where()

/// <summary>
/// UI controller for the ExploreMap scene
/// </summary>
public class ExploreMapUI : MonoBehaviour
{
    [Header("Navigation")]
    [SerializeField] private Button returnToHomeBaseButton;
    [SerializeField] private Button saveAndQuitButton;
    [SerializeField] private Button restartButton;
    
    [Header("Map Information")]
    [SerializeField] private TextMeshProUGUI energyText;
    [SerializeField] private TextMeshProUGUI chapterText;
    [SerializeField] private TextMeshProUGUI locationText;
    
    [Header("Game Status")]
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private TextMeshProUGUI playerHealthText;
    
    [Header("Tile Information")]
    [SerializeField] private GameObject tileInfoPanel;
    [SerializeField] private TextMeshProUGUI tileInfoText;
    [SerializeField] private Button moveToTileButton;
    
    [Header("Map Controls")]
    [SerializeField] private MapCameraController cameraController;
    [SerializeField] private Button zoomInButton;
    [SerializeField] private Button zoomOutButton;
    [SerializeField] private Button resetViewButton;
    
    [Header("Tilemap Interaction")]
    [SerializeField] private TilemapInteractionManager tilemapInteraction;
    
    private Vector3Int selectedTilePosition;
    private TileBase selectedTileData;
    
    private void Start()
    {
        ValidateReferences();
        SetupButtonListeners();
        SetupTileSelectionEvents();
        SetupHealthDisplay();
        
        // Fix raycast blocking issues that prevent button clicks
        FixRaycastBlockingIssues();
        
        // Ensure tile info panel is hidden on scene load
        EnsureTileInfoPanelHiddenOnStart();
        
        UpdateUI();
        
        // Ensure tile info buttons work after a short delay to allow full initialization
        StartCoroutine(EnsureTileInfoButtonsWorkDelayed());
        
        // Additional delay to ensure all components are properly initialized
        StartCoroutine(DelayedTileInfoPanelCheck());
    }
    
    private System.Collections.IEnumerator DelayedTileInfoPanelCheck()
    {
        // Wait for a few frames to ensure all components are initialized
        yield return new WaitForSeconds(0.1f);
        
        Debug.Log("[ExploreMapUI] Performing delayed tile info panel check...");
        
        // Force hide any visible tile info panels
        var allTileInfoPanels = FindObjectsByType<GameObject>(FindObjectsSortMode.None)
            .Where(go => go.name.Contains("TileInfoPanel") || go.name.Contains("Tile Info"))
            .ToArray();
            
        foreach (var panel in allTileInfoPanels)
        {
            if (panel.activeInHierarchy)
            {
                Debug.Log($"[ExploreMapUI] Delayed hiding of tile info panel: {panel.name}");
                panel.SetActive(false);
            }
        }
        
        // Also ensure any MapTileInfoUI components are properly initialized
        var tileInfoUI = FindFirstObjectByType<MapTileInfoUI>();
        if (tileInfoUI != null)
        {
            Debug.Log("[ExploreMapUI] Delayed check - found MapTileInfoUI, ensuring proper initialization");
            tileInfoUI.SendMessage("ForceHidePanel", SendMessageOptions.DontRequireReceiver);
        }
        
        Debug.Log("[ExploreMapUI] Delayed tile info panel check complete");
    }
    
    private void EnsureTileInfoPanelHiddenOnStart()
    {
        Debug.Log("[ExploreMapUI] Ensuring tile info panel is hidden on scene load...");
        
        // Find and hide any visible TileInfoPanel GameObjects
        var allTileInfoPanels = FindObjectsByType<GameObject>(FindObjectsSortMode.None)
            .Where(go => go.name.Contains("TileInfoPanel") || go.name.Contains("Tile Info"))
            .ToArray();
            
        foreach (var panel in allTileInfoPanels)
        {
            if (panel.activeInHierarchy)
            {
                Debug.Log($"[ExploreMapUI] Hiding tile info panel on scene load: {panel.name}");
                panel.SetActive(false);
            }
        }
        
        // Also ensure any MapTileInfoUI components are properly initialized
        var tileInfoUI = FindFirstObjectByType<MapTileInfoUI>();
        if (tileInfoUI != null)
        {
            Debug.Log("[ExploreMapUI] Found MapTileInfoUI, ensuring proper initialization");
            tileInfoUI.SendMessage("ForceHidePanel", SendMessageOptions.DontRequireReceiver);
        }
    }
    
    private void ValidateReferences()
    {
        // Navigation buttons are optional but recommended
        if (returnToHomeBaseButton == null)
            Debug.LogWarning("[ExploreMapUI] Return to HomeBase Button is not assigned!");
            
        if (saveAndQuitButton == null)
            Debug.LogWarning("[ExploreMapUI] Save and Quit Button is not assigned!");
            
        if (restartButton == null)
            Debug.LogWarning("[ExploreMapUI] Restart Button is not assigned!");
        
        // Info texts are optional
        if (energyText == null)
            Debug.LogWarning("[ExploreMapUI] Energy Text is not assigned (optional).");
            
        if (chapterText == null)
            Debug.LogWarning("[ExploreMapUI] Chapter Text is not assigned (optional).");
            
        if (locationText == null)
            Debug.LogWarning("[ExploreMapUI] Location Text is not assigned (optional).");
            
        if (statusText == null)
            Debug.LogWarning("[ExploreMapUI] Status Text is not assigned (optional).");
            
        // Map controls
        if (cameraController == null)
            Debug.LogWarning("[ExploreMapUI] Camera Controller is not assigned!");
    }
    
    private void SetupButtonListeners()
    {
        if (returnToHomeBaseButton != null)
        {
            returnToHomeBaseButton.onClick.AddListener(OnReturnToHomeBaseClicked);
        }
        
        if (saveAndQuitButton != null)
        {
            saveAndQuitButton.onClick.AddListener(OnSaveAndQuitClicked);
        }
        
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartClicked);
        }
        
        // Map control buttons
        if (zoomInButton != null)
        {
            zoomInButton.onClick.AddListener(OnZoomInClicked);
        }
        
        if (zoomOutButton != null)
        {
            zoomOutButton.onClick.AddListener(OnZoomOutClicked);
        }
        
        if (resetViewButton != null)
        {
            resetViewButton.onClick.AddListener(OnResetViewClicked);
        }
        
        if (moveToTileButton != null)
        {
            moveToTileButton.onClick.AddListener(OnMoveToTileClicked);
        }
    }
    
    private void SetupTileSelectionEvents()
    {
        // Find tilemap interaction manager and subscribe to its events
        if (tilemapInteraction == null)
        {
            tilemapInteraction = FindFirstObjectByType<TilemapInteractionManager>();
        }
        
        if (tilemapInteraction != null)
        {
            tilemapInteraction.OnTileSelected += OnTileSelected;
            tilemapInteraction.OnTileHovered += OnTileHovered;
            tilemapInteraction.OnTileUnhovered += OnTileUnhovered;
        }
        else
        {
            Debug.LogWarning("[ExploreMapUI] No TilemapInteractionManager found!");
        }
    }
    
    private void SetupHealthDisplay()
    {
        // Subscribe to health changes
        if (PlayerHealthManager.Instance != null)
        {
            PlayerHealthManager.Instance.OnHealthChanged += OnPlayerHealthChanged;
            PlayerHealthManager.Instance.OnPlayerDied += OnPlayerDied;
            PlayerHealthManager.Instance.OnPlayerResurrected += OnPlayerResurrected;
        }
        else
        {
            Debug.LogWarning("[ExploreMapUI] PlayerHealthManager not found!");
        }
    }
    
    private void OnDestroy()
    {
        // Unsubscribe from health events
        if (PlayerHealthManager.Instance != null)
        {
            PlayerHealthManager.Instance.OnHealthChanged -= OnPlayerHealthChanged;
            PlayerHealthManager.Instance.OnPlayerDied -= OnPlayerDied;
            PlayerHealthManager.Instance.OnPlayerResurrected -= OnPlayerResurrected;
        }
    }
    
    private void UpdateUI()
    {
        // Update energy display
        if (energyText != null && EnergyManager.Instance != null)
        {
            energyText.text = $"Energy: {EnergyManager.Instance.CurrentEnergy}/{EnergyManager.Instance.MaxEnergy}";
        }
        
        // Update chapter display
        if (chapterText != null && GameManager.Instance != null)
        {
            chapterText.text = $"Chapter: {GameManager.Instance.currentChapter}";
        }
        
        // Update location display
        if (locationText != null)
        {
            locationText.text = "Location: Explore Map";
        }
        
        // Update status display
        if (statusText != null)
        {
            statusText.text = "Status: Exploring";
        }
        
        // Update player health display
        UpdatePlayerHealthDisplay();
        
        // Update tile info panel
        UpdateTileInfoPanel();
    }
    
    private void UpdatePlayerHealthDisplay()
    {
        if (playerHealthText != null && PlayerHealthManager.Instance != null)
        {
            playerHealthText.text = $"Health: {PlayerHealthManager.Instance.CurrentHealth}/{PlayerHealthManager.Instance.MaxHealth}";
            
            // Change color based on health status
            if (PlayerHealthManager.Instance.IsAtLowHealth())
            {
                playerHealthText.color = Color.red;
            }
            else if (PlayerHealthManager.Instance.IsAtFullHealth())
            {
                playerHealthText.color = Color.green;
            }
            else
            {
                playerHealthText.color = Color.white;
            }
        }
    }
    
    private void UpdateTileInfoPanel()
    {
        if (tileInfoPanel == null) return;
        
        if (tilemapInteraction != null && tilemapInteraction.IsSelected)
        {
            tileInfoPanel.SetActive(true);
            if (tileInfoText != null)
            {
                tileInfoText.text = tilemapInteraction.GetTileInfo(selectedTilePosition);
            }
            if (moveToTileButton != null)
            {
                moveToTileButton.interactable = true;
            }
        }
        else
        {
            tileInfoPanel.SetActive(false);
            if (moveToTileButton != null)
            {
                moveToTileButton.interactable = false;
            }
        }
    }
    
    // Tile Selection Events
    private void OnTileSelected(Vector3Int gridPosition, TileBase tileData)
    {
        selectedTilePosition = gridPosition;
        selectedTileData = tileData;
        UpdateTileInfoPanel();
        ShowStatusMessage($"Selected tile at {gridPosition}");
    }
    
    private void OnTileHovered(Vector3Int gridPosition, TileBase tileData)
    {
        // Reduced logging to prevent console spam
        ShowStatusMessage($"Hovering over tile at {gridPosition}");
    }
    
    private void OnTileUnhovered()
    {
        ShowStatusMessage("Exploring");
    }
    
    // Map Control Events
    private void OnZoomInClicked()
    {
        if (cameraController != null)
        {
            Camera cam = cameraController.GetComponent<Camera>();
            if (cam != null)
            {
                float newSize = cam.orthographicSize - 1f;
                cameraController.SetZoom(newSize);
            }
        }
    }
    
    private void OnZoomOutClicked()
    {
        if (cameraController != null)
        {
            Camera cam = cameraController.GetComponent<Camera>();
            if (cam != null)
            {
                float newSize = cam.orthographicSize + 1f;
                cameraController.SetZoom(newSize);
            }
        }
    }
    
    private void OnResetViewClicked()
    {
        if (cameraController != null)
        {
            cameraController.FocusOnPosition(Vector3.zero);
            cameraController.SetZoom(10f);
        }
    }
    
    private void OnMoveToTileClicked()
    {
        if (tilemapInteraction != null && tilemapInteraction.IsSelected)
        {
            if (cameraController != null)
            {
                Vector3 worldPosition = tilemapInteraction.GetWorldPosition(selectedTilePosition);
                cameraController.FocusOnPosition(worldPosition);
            }
            ShowStatusMessage($"Moved to tile at {selectedTilePosition}");
        }
    }
    
    /// <summary>
    /// Update the UI with current game state
    /// </summary>
    public void RefreshUI()
    {
        UpdateUI();
    }
    
    /// <summary>
    /// Show a status message
    /// </summary>
    public void ShowStatusMessage(string message)
    {
        if (statusText != null)
        {
            statusText.text = $"Status: {message}";
        }
    }
    
    // Navigation Methods
    private void OnReturnToHomeBaseClicked()
    {
        Debug.Log("[ExploreMapUI] Return to HomeBase button clicked.");
        if (SceneController.Instance != null)
        {
            SceneController.Instance.GoToHomeBase();
        }
        else
        {
            Debug.LogError("[ExploreMapUI] SceneController not found!");
        }
    }
    
    private void OnSaveAndQuitClicked()
    {
        Debug.Log("[ExploreMapUI] Save and quit button clicked.");
        if (SceneController.Instance != null)
        {
            SceneController.Instance.SaveAndQuit();
        }
        else
        {
            Debug.LogError("[ExploreMapUI] SceneController not found!");
        }
    }
    
    private void OnRestartClicked()
    {
        Debug.Log("[ExploreMapUI] Restart button clicked.");
        if (SceneController.Instance != null)
        {
            SceneController.Instance.RestartGame();
        }
        else
        {
            Debug.LogError("[ExploreMapUI] SceneController not found!");
        }
    }
    
    /// <summary>
    /// Called when the player encounters something on the map
    /// </summary>
    public void OnEncounterTriggered(string encounterType)
    {
        ShowStatusMessage($"Encounter: {encounterType}");
    }
    
    /// <summary>
    /// Called when the player moves to a new tile
    /// </summary>
    public void OnTileMoved(string tileType)
    {
        ShowStatusMessage($"Moved to {tileType} tile");
    }

    /// <summary>
    /// Called when player health changes
    /// </summary>
    private void OnPlayerHealthChanged(int currentHealth, int maxHealth)
    {
        UpdatePlayerHealthDisplay();
        ShowStatusMessage($"Health: {currentHealth}/{maxHealth}");
    }
    
    /// <summary>
    /// Called when player dies
    /// </summary>
    private void OnPlayerDied()
    {
        ShowStatusMessage("You died! Returning to home base...");
        // The PlayerHealthManager will handle the scene transition
    }
    
    /// <summary>
    /// Called when player is resurrected
    /// </summary>
    private void OnPlayerResurrected()
    {
        ShowStatusMessage("Health restored to full!");
        UpdatePlayerHealthDisplay();
    }

    private void FixRaycastBlockingIssues()
    {
        Debug.Log("[ExploreMapUI] Fixing raycast blocking issues...");
        
        // Find all UI elements with raycast target enabled
        var allUIElements = FindObjectsByType<UnityEngine.UI.Graphic>(FindObjectsSortMode.None);
        int fixedCount = 0;
        
        foreach (var uiElement in allUIElements)
        {
            if (uiElement.raycastTarget)
            {
                // Only disable raycast target on non-interactive elements
                if (ShouldDisableRaycastTarget(uiElement))
                {
                    uiElement.raycastTarget = false;
                    fixedCount++;
                    Debug.Log($"[ExploreMapUI] Fixed raycast target on: {uiElement.name}");
                }
            }
        }
        
        Debug.Log($"[ExploreMapUI] Fixed raycast target on {fixedCount} UI elements");
        
        // Also ensure the Tile Info panel buttons are properly set up
        EnsureTileInfoButtonsWork();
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
        
        // Keep raycast target enabled on specific important elements
        if (uiElement.name.Contains("Button")) return false;
        if (uiElement.name.Contains("Close")) return false;
        if (uiElement.name.Contains("Battle")) return false;
        if (uiElement.name.Contains("Return")) return false;
        if (uiElement.name.Contains("Save")) return false;
        if (uiElement.name.Contains("Restart")) return false;
        
        // Disable on everything else (panels, backgrounds, containers, etc.)
        return true;
    }
    
    private void EnsureTileInfoButtonsWork()
    {
        // Find the MapTileInfoUI and ensure its buttons work
        var tileInfoUI = FindFirstObjectByType<MapTileInfoUI>();
        if (tileInfoUI != null)
        {
            Debug.Log("[ExploreMapUI] Found MapTileInfoUI, ensuring buttons work...");
            // This will trigger the raycast blocking fix in MapTileInfoUI
            tileInfoUI.SendMessage("FixTileInfoPanelButtons", SendMessageOptions.DontRequireReceiver);
        }
        else
        {
            Debug.LogWarning("[ExploreMapUI] MapTileInfoUI not found!");
        }
    }
    
    [ContextMenu("Fix Raycast Blocking Issues")]
    public void FixRaycastBlockingIssuesManual()
    {
        Debug.Log("[ExploreMapUI] Manually fixing raycast blocking issues...");
        FixRaycastBlockingIssues();
    }
    
    [ContextMenu("Test Button Functionality")]
    public void TestButtonFunctionality()
    {
        Debug.Log("[ExploreMapUI] Testing button functionality...");
        
        if (returnToHomeBaseButton != null)
        {
            Debug.Log($"[ExploreMapUI] Return button - Interactable: {returnToHomeBaseButton.interactable}, RaycastTarget: {returnToHomeBaseButton.GetComponent<Image>()?.raycastTarget}");
        }
        
        if (saveAndQuitButton != null)
        {
            Debug.Log($"[ExploreMapUI] Save button - Interactable: {saveAndQuitButton.interactable}, RaycastTarget: {saveAndQuitButton.GetComponent<Image>()?.raycastTarget}");
        }
        
        if (restartButton != null)
        {
            Debug.Log($"[ExploreMapUI] Restart button - Interactable: {restartButton.interactable}, RaycastTarget: {restartButton.GetComponent<Image>()?.raycastTarget}");
        }
    }
    
    [ContextMenu("Test Tile Info Buttons")]
    public void TestTileInfoButtons()
    {
        Debug.Log("[ExploreMapUI] Testing tile info buttons...");
        EnsureTileInfoButtonsWork();
    }
    
    private IEnumerator EnsureTileInfoButtonsWorkDelayed()
    {
        // Wait a few frames to ensure all components are fully initialized
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        
        Debug.Log("[ExploreMapUI] Delayed tile info button fix...");
        EnsureTileInfoButtonsWork();
    }

    private void OnEnable()
    {
        // Refresh health display when returning to scene
        StartCoroutine(RefreshHealthDisplayDelayed());
        
        // Ensure tile info panel is properly hidden and buttons work
        StartCoroutine(EnsureTileInfoPanelWorksDelayed());
    }
    
    private System.Collections.IEnumerator RefreshHealthDisplayDelayed()
    {
        // Wait a few frames to ensure everything is initialized
        yield return new WaitForSeconds(0.1f);
        
        // Refresh health manager display
        if (PlayerHealthManager.Instance != null)
        {
            PlayerHealthManager.Instance.RefreshHealthDisplay();
        }
        
        // Refresh energy manager display
        if (EnergyManager.Instance != null)
        {
            EnergyManager.Instance.RefreshEnergyDisplay();
        }
        
        // Force refresh health display
        UpdatePlayerHealthDisplay();
        
        // Also update the overall UI
        UpdateUI();
    }
    
    private System.Collections.IEnumerator EnsureTileInfoPanelWorksDelayed()
    {
        // Wait a few frames to ensure everything is initialized
        yield return new WaitForSeconds(0.2f);
        
        // Find and ensure the MapTileInfoUI buttons work
        var mapTileInfoUI = FindFirstObjectByType<MapTileInfoUI>();
        if (mapTileInfoUI != null)
        {
            mapTileInfoUI.ForceEnsureButtonsWork();
        }
        
        Debug.Log("[ExploreMapUI] Tile info panel setup complete");
    }
    
    /// <summary>
    /// Manually ensure tile info panel buttons work - useful for testing
    /// </summary>
    [ContextMenu("Ensure Tile Info Panel Works")]
    public void EnsureTileInfoPanelWorks()
    {
        Debug.Log("[ExploreMapUI] Manually ensuring tile info panel works...");
        StartCoroutine(EnsureTileInfoPanelWorksDelayed());
    }
} 