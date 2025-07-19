using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using TMPro;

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
        Debug.Log("[ExploreMapUI] Initializing...");
        
        ValidateReferences();
        SetupButtonListeners();
        SetupTileSelectionEvents();
        UpdateUI();
        
        Debug.Log("[ExploreMapUI] Initialization complete.");
    }
    
    private void ValidateReferences()
    {
        Debug.Log("[ExploreMapUI] Validating references...");
        
        // Navigation buttons are optional but recommended
        if (returnToHomeBaseButton == null)
            Debug.LogWarning("[ExploreMapUI] Return to HomeBase Button is not assigned!");
        else
            Debug.Log("[ExploreMapUI] Return to HomeBase Button is assigned.");
            
        if (saveAndQuitButton == null)
            Debug.LogWarning("[ExploreMapUI] Save and Quit Button is not assigned!");
        else
            Debug.Log("[ExploreMapUI] Save and Quit Button is assigned.");
            
        if (restartButton == null)
            Debug.LogWarning("[ExploreMapUI] Restart Button is not assigned!");
        else
            Debug.Log("[ExploreMapUI] Restart Button is assigned.");
        
        // Info texts are optional
        if (energyText == null)
            Debug.LogWarning("[ExploreMapUI] Energy Text is not assigned (optional).");
        else
            Debug.Log("[ExploreMapUI] Energy Text is assigned.");
            
        if (chapterText == null)
            Debug.LogWarning("[ExploreMapUI] Chapter Text is not assigned (optional).");
        else
            Debug.Log("[ExploreMapUI] Chapter Text is assigned.");
            
        if (locationText == null)
            Debug.LogWarning("[ExploreMapUI] Location Text is not assigned (optional).");
        else
            Debug.Log("[ExploreMapUI] Location Text is assigned.");
            
        if (statusText == null)
            Debug.LogWarning("[ExploreMapUI] Status Text is not assigned (optional).");
        else
            Debug.Log("[ExploreMapUI] Status Text is assigned.");
            
        // Map controls
        if (cameraController == null)
            Debug.LogWarning("[ExploreMapUI] Camera Controller is not assigned!");
        else
            Debug.Log("[ExploreMapUI] Camera Controller is assigned.");
    }
    
    private void SetupButtonListeners()
    {
        Debug.Log("[ExploreMapUI] Setting up button listeners...");
        
        if (returnToHomeBaseButton != null)
        {
            returnToHomeBaseButton.onClick.AddListener(OnReturnToHomeBaseClicked);
            Debug.Log("[ExploreMapUI] Return to HomeBase button listener added.");
        }
        
        if (saveAndQuitButton != null)
        {
            saveAndQuitButton.onClick.AddListener(OnSaveAndQuitClicked);
            Debug.Log("[ExploreMapUI] Save and quit button listener added.");
        }
        
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartClicked);
            Debug.Log("[ExploreMapUI] Restart button listener added.");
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
        
        Debug.Log("[ExploreMapUI] Button listeners set up complete.");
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
            Debug.Log("[ExploreMapUI] Subscribed to tilemap interaction manager");
        }
        else
        {
            Debug.LogWarning("[ExploreMapUI] No TilemapInteractionManager found!");
        }
    }
    
    private void UpdateUI()
    {
        Debug.Log("[ExploreMapUI] Updating UI...");
        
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
        
        // Update tile info panel
        UpdateTileInfoPanel();
        
        Debug.Log("[ExploreMapUI] UI updated.");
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
        Debug.Log($"[ExploreMapUI] Status: {message}");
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
} 