using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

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
        // Auto-wire common children if fields were not assigned in the Inspector
        AutoWireChildrenIfMissing();

        if (panelRoot != null)
            panelRoot.SetActive(false);

        if (goToBattleButton != null)
            goToBattleButton.onClick.AddListener(OnGoToBattle);
        else
            Debug.LogWarning("[MapTileInfoUI] goToBattleButton is not assigned and could not be auto-found.");

        if (closeButton != null)
            closeButton.onClick.AddListener(Hide);
        else
            Debug.LogWarning("[MapTileInfoUI] closeButton is not assigned and could not be auto-found.");

        Debug.Log("[MapTileInfoUI] Awake - listeners registered and panel hidden");
    }

    private void AutoWireChildrenIfMissing()
    {
        // If panelRoot is not set, assume this component is placed on the panel
        if (panelRoot == null)
        {
            panelRoot = gameObject;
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

        if (panelRoot != null)
            panelRoot.SetActive(true);
        Debug.Log("[MapTileInfoUI] ApplyAndShow - panel shown");
        OnOpened?.Invoke();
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
}

