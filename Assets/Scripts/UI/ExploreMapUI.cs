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
    
    [Header("Game Status")]
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private TextMeshProUGUI playerHealthText;
    

    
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

        SetupHealthDisplay();
        
        // Fix raycast blocking issues that prevent button clicks
        FixRaycastBlockingIssues();
        
        UpdateUI();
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
        
        // Subscribe to energy changes
        if (EnergyManager.Instance != null)
        {
            EnergyManager.Instance.OnEnergyChanged += OnEnergyChanged;
        }
        else
        {
            Debug.LogWarning("[ExploreMapUI] EnergyManager not found!");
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
        
        // Unsubscribe from energy events
        if (EnergyManager.Instance != null)
        {
            EnergyManager.Instance.OnEnergyChanged -= OnEnergyChanged;
        }
    }
    
    private void UpdateUI()
    {
        // Update energy display
        UpdateEnergyDisplay();
        
        // Update chapter display
        if (chapterText != null && GameManager.Instance != null)
        {
            chapterText.text = $"Chapter: {GameManager.Instance.currentChapter}";
        }
        
        // Update status display
        if (statusText != null)
        {
            statusText.text = "Status: Exploring";
        }
        
        // Update player health display
        UpdatePlayerHealthDisplay();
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
    
    private void UpdateEnergyDisplay()
    {
        if (energyText != null && EnergyManager.Instance != null)
        {
            energyText.text = $"Energy: {EnergyManager.Instance.CurrentEnergy}/{EnergyManager.Instance.MaxEnergy}";
            
            // Change color based on energy status
            if (EnergyManager.Instance.CurrentEnergy <= 5)
            {
                energyText.color = Color.red; // Low energy warning
            }
            else if (EnergyManager.Instance.CurrentEnergy >= EnergyManager.Instance.MaxEnergy * 0.8f)
            {
                energyText.color = Color.green; // High energy
            }
            else
            {
                energyText.color = Color.white; // Normal energy
            }
        }
    }
    

    
    // Tile Selection Events
    private void OnTileSelected(Vector3Int gridPosition, TileBase tileData)
    {
        selectedTilePosition = gridPosition;
        selectedTileData = tileData;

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
    
    /// <summary>
    /// Called when energy changes
    /// </summary>
    private void OnEnergyChanged(int newEnergy)
    {
        UpdateEnergyDisplay();
        Debug.Log($"[ExploreMapUI] Energy changed to: {newEnergy}");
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
    

    


    private void OnEnable()
    {
        // Refresh health display when returning to scene
        StartCoroutine(RefreshHealthDisplayDelayed());
        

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
        
        // Force refresh energy display
        UpdateEnergyDisplay();
        
        // Refresh conquered tile visuals
        if (ConqueredTileManager.Instance != null)
        {
            ConqueredTileManager.Instance.RefreshVisuals();
        }
        
        // Also update the overall UI
        UpdateUI();
    }
    

} 