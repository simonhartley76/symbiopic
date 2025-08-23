using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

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
    private Vector3Int currentTilePosition = Vector3Int.zero;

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
        // Auto-wire components first, before anything else
        AutoWireChildrenIfMissing();
        
        // Ensure panel starts hidden initially
        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
        }
        else
        {
            Debug.LogWarning("[MapTileInfoUI] panelRoot is null in Awake!");
        }
    }
    
    private void OnEnable()
    {
        // Auto-wire is already done in Awake, but re-check if needed
        if (titleText == null || detailsText == null || rewardText == null || costText == null)
        {
            Debug.Log("[MapTileInfoUI] Components missing in OnEnable, re-running auto-wire");
            AutoWireChildrenIfMissing();
        }
    }
    
    private void Start()
    {
        // Auto-wire is already done in Awake, just ensure panel is hidden
        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
        }
        else
        {
            Debug.LogWarning("[MapTileInfoUI] panelRoot is null in Start!");
        }
    }

    private void AutoWireChildrenIfMissing()
    {
        Debug.Log("[MapTileInfoUI] AutoWireChildrenIfMissing called");
        
        // If panelRoot is not set, use this GameObject (TileInfoPanel)
        if (panelRoot == null)
        {
            panelRoot = gameObject;
            Debug.Log("[MapTileInfoUI] panelRoot was null, set to self");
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
                    if (comp != null) 
                    {
                        return comp;
                    }
                }
            }
            return null;
        }

        if (titleText == null) 
        {
            titleText = FindChildByName<TextMeshProUGUI>("TitleText");
            Debug.Log($"[MapTileInfoUI] titleText found: {titleText != null}");
        }
        
        if (detailsText == null) 
        {
            detailsText = FindChildByName<TextMeshProUGUI>("DetailsText");
            Debug.Log($"[MapTileInfoUI] detailsText found: {detailsText != null}");
        }
        
        if (rewardText == null) 
        {
            rewardText = FindChildByName<TextMeshProUGUI>("RewardText");
            Debug.Log($"[MapTileInfoUI] rewardText found: {rewardText != null}");
        }
        
        if (costText == null) 
        {
            costText = FindChildByName<TextMeshProUGUI>("CostText");
            Debug.Log($"[MapTileInfoUI] costText found: {costText != null}");
        }

        if (goToBattleButton == null) 
        {
            goToBattleButton = FindChildByName<Button>("GoToBattleButton");
            Debug.Log($"[MapTileInfoUI] goToBattleButton found: {goToBattleButton != null}");
        }
        
        if (closeButton == null) 
        {
            closeButton = FindChildByName<Button>("CloseButton");
            Debug.Log($"[MapTileInfoUI] closeButton found: {closeButton != null}");
        }
        
        Debug.Log($"[MapTileInfoUI] Final component status - titleText: {titleText != null}, detailsText: {detailsText != null}, rewardText: {rewardText != null}, costText: {costText != null}");
        
        // Wire up button click events
        WireUpButtonEvents();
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
        }
        else
        {
            Debug.LogWarning("[MapTileInfoUI] Close button is null, cannot wire up events");
        }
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

        // Check if this tile has already been conquered
        bool isConquered = ConqueredTileManager.Instance != null && ConqueredTileManager.Instance.IsTileConquered(hexTile.GridPosition);

        string header = $"Tile ({hexTile.TileData?.tileType.ToString() ?? "Unknown"})";
        string details = hexTile.GetTileInfo();
        int cost = hexTile.TileData != null ? hexTile.TileData.energyCost : 0;

        ApplyAndShow(header, details, cost, isConquered);
    }

    public void ShowForGridPosition(Vector3Int gridPos, UnityEngine.Tilemaps.TileBase tileBase)
    {
        Debug.Log($"[MapTileInfoUI] ShowForGridPosition called with gridPos: {gridPos}, tileBase: {tileBase?.name ?? "null"}");
        
        // Store the current tile position for battle
        currentTilePosition = gridPos;
        
        // Check if this tile has already been conquered
        bool isConquered = ConqueredTileManager.Instance != null && ConqueredTileManager.Instance.IsTileConquered(gridPos);
        
        string tileName = tileBase != null ? tileBase.name : "Unknown";
        string header = isConquered ? $"Tile {gridPos.x},{gridPos.y} (Conquered)" : $"Tile {gridPos.x},{gridPos.y}";
        string details = isConquered ? 
            $"Tile Asset: {tileName}\nStatus: Already Conquered\nNo more encounters here" : 
            $"Tile Asset: {tileName}\nHas Encounter: Likely";
        int cost = isConquered ? 0 : Mathf.Clamp(Random.Range(0, 4), 0, 9);

        Debug.Log($"[MapTileInfoUI] About to call ApplyAndShow with header: {header}, details: {details}, cost: {cost}");
        ApplyAndShow(header, details, cost, isConquered);
    }

    private void ApplyAndShow(string header, string details, int energyCost, bool isConquered = false)
    {
        Debug.Log($"[MapTileInfoUI] ApplyAndShow called with header: {header}, details: {details}, cost: {energyCost}");
        
        // Check if we have valid content to show
        if (string.IsNullOrEmpty(header) && string.IsNullOrEmpty(details))
        {
            Debug.LogWarning("[MapTileInfoUI] Header and details are empty, hiding panel");
            Hide();
            return;
        }
        
        // Only proceed if we have the required components
        Debug.Log($"[MapTileInfoUI] Component check - titleText: {titleText != null}, detailsText: {detailsText != null}, rewardText: {rewardText != null}, costText: {costText != null}");
        
        if (titleText == null || detailsText == null || rewardText == null || costText == null)
        {
            Debug.LogWarning("[MapTileInfoUI] Required text components are missing, attempting to auto-wire");
            AutoWireChildrenIfMissing();
            
            // Check again after auto-wiring
            if (titleText == null || detailsText == null || rewardText == null || costText == null)
            {
                Debug.LogError("[MapTileInfoUI] Required text components are still missing after auto-wire, cannot show panel");
                return;
            }
            else
            {
                Debug.Log("[MapTileInfoUI] Components found after auto-wire, proceeding");
            }
        }
        
        Debug.Log("[MapTileInfoUI] All required components found, setting text content");
        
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

        // Handle conquered tiles - no rewards or battle
        if (isConquered)
        {
            rewardText.text = "Status: Already Conquered - No Rewards Available";
            
            // Disable the battle button for conquered tiles
            if (goToBattleButton != null)
            {
                goToBattleButton.interactable = false;
                goToBattleButton.GetComponentInChildren<TextMeshProUGUI>().text = "Already Conquered";
                Debug.Log("[MapTileInfoUI] Battle button disabled for conquered tile");
            }
        }
        else
        {
            // Enable the battle button for available tiles
            if (goToBattleButton != null)
            {
                goToBattleButton.interactable = true;
                goToBattleButton.GetComponentInChildren<TextMeshProUGUI>().text = "Battle";
                Debug.Log("[MapTileInfoUI] Battle button enabled for available tile");
            }
        }

        // Show the panel
        if (panelRoot != null)
        {
            Debug.Log($"[MapTileInfoUI] Activating panelRoot: {panelRoot.name}");
            panelRoot.SetActive(true);
            isPanelOpen = true;
            
            // Force immediate layout update for first-click visibility
            Canvas.ForceUpdateCanvases();
            
            // Ensure the panel has proper dimensions
            var rectTransform = panelRoot.GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                // If the panel has zero size, give it reasonable dimensions
                if (rectTransform.sizeDelta.x <= 0 || rectTransform.sizeDelta.y <= 0)
                {
                    Debug.Log("[MapTileInfoUI] Panel has zero size, setting reasonable dimensions");
                    rectTransform.sizeDelta = new Vector2(400, 300); // Set a reasonable size
                }
                
                // Force layout refresh
                LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
                
                Debug.Log($"[MapTileInfoUI] Panel activated. isPanelOpen: {isPanelOpen}, panelRoot.activeInHierarchy: {panelRoot.activeInHierarchy}");
                
                // Debug panel state
                Debug.Log($"[MapTileInfoUI] Panel position: {rectTransform.position}, localPosition: {rectTransform.localPosition}");
                Debug.Log($"[MapTileInfoUI] Panel scale: {rectTransform.localScale}, sizeDelta: {rectTransform.sizeDelta}");
                Debug.Log($"[MapTileInfoUI] Panel anchoredPosition: {rectTransform.anchoredPosition}");
            }
            
            // Force another canvas update after layout rebuild
            Canvas.ForceUpdateCanvases();
            
            // Check CanvasGroup
            var canvasGroup = panelRoot.GetComponent<CanvasGroup>();
            if (canvasGroup != null)
            {
                Debug.Log($"[MapTileInfoUI] CanvasGroup - alpha: {canvasGroup.alpha}, interactable: {canvasGroup.interactable}, blocksRaycasts: {canvasGroup.blocksRaycasts}");
            }
            
            // Check if panel has Image component and its settings
            var image = panelRoot.GetComponent<Image>();
            if (image != null)
            {
                Debug.Log($"[MapTileInfoUI] Image - color: {image.color}, enabled: {image.enabled}");
            }
            
            // Check parent Canvas
            var canvas = panelRoot.GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                Debug.Log($"[MapTileInfoUI] Parent Canvas - enabled: {canvas.enabled}, renderMode: {canvas.renderMode}, sortingOrder: {canvas.sortingOrder}");
            }
        }
        else
        {
            Debug.LogError("[MapTileInfoUI] panelRoot is null!");
        }
        
        Debug.Log("[MapTileInfoUI] Invoking OnOpened event");
        OnOpened?.Invoke();
        
        // Start coroutine to ensure panel visibility on first click
        StartCoroutine(EnsurePanelVisibility());
        
        Debug.Log("[MapTileInfoUI] ApplyAndShow completed");
    }
    
    private IEnumerator EnsurePanelVisibility()
    {
        // Wait one frame to ensure all UI updates are complete
        yield return null;
        
        if (panelRoot != null && panelRoot.activeInHierarchy)
        {
            // Force another canvas update to ensure rendering
            Canvas.ForceUpdateCanvases();
            
            // Check if panel is actually visible
            var rectTransform = panelRoot.GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                Debug.Log($"[MapTileInfoUI] Post-frame check - Panel active: {panelRoot.activeInHierarchy}, sizeDelta: {rectTransform.sizeDelta}, position: {rectTransform.position}");
            }
        }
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
        // Check if this tile has already been conquered
        if (ConqueredTileManager.Instance != null && ConqueredTileManager.Instance.IsTileConquered(currentTilePosition))
        {
            Debug.Log($"[MapTileInfoUI] Tile at {currentTilePosition} has already been conquered, cannot battle again");
            // You could show a message to the player here
            return;
        }
        
        // Get the current energy cost from the cost text
        int energyCost = 0;
        if (costText != null && !string.IsNullOrEmpty(costText.text))
        {
            // Extract the number from "Energy Cost: X" format
            string costString = costText.text.Replace("Energy Cost: ", "");
            if (int.TryParse(costString, out int parsedCost))
            {
                energyCost = parsedCost;
            }
        }
        
        // Store the tile energy cost in BattleContext
        BattleContext.SetTileEnergyCost(energyCost);
        Debug.Log($"[MapTileInfoUI] Stored tile energy cost: {energyCost}");
        
        // Store the tile position for marking as conquered after battle
        Vector3Int tilePosition = GetCurrentTilePosition();
        BattleContext.SetTilePosition(tilePosition);
        Debug.Log($"[MapTileInfoUI] Stored tile position: {tilePosition}");
        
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
    
    private Vector3Int GetCurrentTilePosition()
    {
        return currentTilePosition;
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
        
        // Note: This method doesn't have grid position info, so we can't check if conquered
        // You might want to update this method to accept a grid position parameter
        bool isConquered = false; // Default to false since we don't have position info
        
        // Show the panel with tile information
        ApplyAndShow(header, details, cost, isConquered);
    }
}

