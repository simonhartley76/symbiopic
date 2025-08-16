using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Cards;

public class CardCraftingUI : MonoBehaviour {
    [Header("Card Selection")]
    public Transform deckContainer;
    public GameObject cardPrefab;
    public Button refreshDeckButton;
    
    [Header("Hand Management")]
    public Transform handContainer;
    public Button confirmHandButton;
    public TMP_Text handCountText;
    
    [Header("Card Modification")]
    public CardSO cardToModify;
    public FungusData fungusToApply;
    public TMP_Text cardInfoText;
    public Button applyFungusButton;
    public Image backgroundPanel;
    
    [Header("Fungus Selection")]
    public Transform fungusContainer;
    public GameObject fungusPrefab;
    
    private List<CardSO> selectedHand = new List<CardSO>();
    private List<CardSO> currentDeck = new List<CardSO>();
    
    void Start() {
        SetupMobileUI();
        SetupButtonListeners();
        LoadPlayerDeck();
        UpdateUI();
    }
    
    void SetupButtonListeners() {
        if (refreshDeckButton != null)
            refreshDeckButton.onClick.AddListener(RefreshDeck);
            
        if (confirmHandButton != null)
            confirmHandButton.onClick.AddListener(ConfirmHandSelection);
            
        if (applyFungusButton != null)
            applyFungusButton.onClick.AddListener(OnApplyFungusClicked);
    }
    
    void LoadPlayerDeck() {
        if (PlayerDeckManager.Instance != null) {
            currentDeck = PlayerDeckManager.Instance.GetCurrentDeck();
            DisplayDeck();
        } else {
            Debug.LogError("PlayerDeckManager instance not found!");
        }
    }
    
    void DisplayDeck() {
        // Clear existing cards
        foreach (Transform child in deckContainer) {
            Destroy(child.gameObject);
        }
        
        // Display current deck
        foreach (var card in currentDeck) {
            CreateCardUI(card, deckContainer);
        }
    }
    
    void CreateCardUI(CardSO card, Transform parent) {
        GameObject cardObj = Instantiate(cardPrefab, parent);
        CardUI cardUI = cardObj.GetComponent<CardUI>();
        if (cardUI != null) {
            cardUI.Initialize(card);
            cardUI.OnCardSelected += HandleCardSelection;
        }
    }
    
    void HandleCardSelection(CardSO card) {
        if (selectedHand.Contains(card)) {
            selectedHand.Remove(card);
        } else if (selectedHand.Count < 4) { // Option A: Reduced from 5
            selectedHand.Add(card);
        }
        
        UpdateHandCount();
    }
    
    void UpdateHandCount() {
        if (handCountText != null)
            handCountText.text = $"Selected: {selectedHand.Count}/4"; // Option A: Reduced from 5
    }
    
    void RefreshDeck() {
        LoadPlayerDeck();
    }
    
    void ConfirmHandSelection() {
        if (selectedHand.Count != 4) { // Option A: Reduced from 5
            Debug.LogWarning("Must select exactly 4 cards for your hand!");
            return;
        }
        
        if (PlayerDeckManager.Instance != null) {
            PlayerDeckManager.Instance.SetCurrentHand(selectedHand);
            Debug.Log("Hand confirmed and saved!");
        }
    }

    void SetupMobileUI() {
        // Get the canvas
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null) {
            // Set canvas to scale with screen size
            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler != null) {
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1280, 720);
                scaler.matchWidthOrHeight = 0.5f;
            }

            // Setup background panel if it exists
            if (backgroundPanel != null) {
                backgroundPanel.transform.SetAsFirstSibling();
                
                RectTransform panelRect = backgroundPanel.GetComponent<RectTransform>();
                if (panelRect != null) {
                    panelRect.anchorMin = Vector2.zero;
                    panelRect.anchorMax = Vector2.one;
                    panelRect.offsetMin = Vector2.zero;
                    panelRect.offsetMax = Vector2.zero;
                    panelRect.anchoredPosition = Vector2.zero;
                    
                    backgroundPanel.color = new Color(0, 0, 0, 0.8f);
                    backgroundPanel.type = Image.Type.Sliced;
                }
            }

            // Position the card info text
            if (cardInfoText != null) {
                RectTransform textRect = cardInfoText.GetComponent<RectTransform>();
                if (textRect != null) {
                    textRect.anchorMin = new Vector2(0.5f, 0.5f);
                    textRect.anchorMax = new Vector2(0.5f, 0.5f);
                    textRect.pivot = new Vector2(0.5f, 0.5f);
                    textRect.anchoredPosition = new Vector2(0, 0);
                    textRect.sizeDelta = new Vector2(1024f, textRect.sizeDelta.y);
                    
                    cardInfoText.color = Color.white;
                    cardInfoText.fontSize = 36;
                    cardInfoText.alignment = TextAlignmentOptions.Center;
                }
            }

            // Position the apply button
            if (applyFungusButton != null) {
                RectTransform buttonRect = applyFungusButton.GetComponent<RectTransform>();
                if (buttonRect != null) {
                    buttonRect.anchorMin = new Vector2(0.5f, 0f);
                    buttonRect.anchorMax = new Vector2(0.5f, 0f);
                    buttonRect.pivot = new Vector2(0.5f, 0f);
                    buttonRect.anchoredPosition = new Vector2(0, 100f);
                    buttonRect.sizeDelta = new Vector2(300f, 80f);
                }
            }
            
            // Setup deck container
            if (deckContainer != null) {
                RectTransform deckRect = deckContainer.GetComponent<RectTransform>();
                if (deckRect != null) {
                    // Position deck container on the left side
                    deckRect.anchorMin = new Vector2(0, 0.5f);
                    deckRect.anchorMax = new Vector2(0.3f, 0.9f);
                    deckRect.offsetMin = Vector2.zero;
                    deckRect.offsetMax = Vector2.zero;
                    
                    // Add Grid Layout Group if not present
                    GridLayoutGroup grid = deckContainer.GetComponent<GridLayoutGroup>();
                    if (grid == null) {
                        grid = deckContainer.gameObject.AddComponent<GridLayoutGroup>();
                        grid.cellSize = new Vector2(200, 300);
                        grid.spacing = new Vector2(10, 10);
                        grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
                        grid.startAxis = GridLayoutGroup.Axis.Horizontal;
                        grid.childAlignment = TextAnchor.UpperLeft;
                        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                        grid.constraintCount = 2;
                    }
                }
            }
            
            // Setup hand container
            if (handContainer != null) {
                RectTransform handRect = handContainer.GetComponent<RectTransform>();
                if (handRect != null) {
                    // Position hand container on the right side
                    handRect.anchorMin = new Vector2(0.7f, 0.5f);
                    handRect.anchorMax = new Vector2(1f, 0.9f);
                    handRect.offsetMin = Vector2.zero;
                    handRect.offsetMax = Vector2.zero;
                    
                    // Add Grid Layout Group if not present
                    GridLayoutGroup grid = handContainer.GetComponent<GridLayoutGroup>();
                    if (grid == null) {
                        grid = handContainer.gameObject.AddComponent<GridLayoutGroup>();
                        grid.cellSize = new Vector2(200, 300);
                        grid.spacing = new Vector2(10, 10);
                        grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
                        grid.startAxis = GridLayoutGroup.Axis.Horizontal;
                        grid.childAlignment = TextAnchor.UpperLeft;
                        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                        grid.constraintCount = 2;
                    }
                }
            }
        }
    }

    void OnApplyFungusClicked() {
        if (cardToModify != null && fungusToApply != null) {
            CardRuntime cardRuntime = new CardRuntime { baseData = cardToModify };
            cardRuntime.ApplyFungus(fungusToApply);
            UpdateUI();
            DisplayDeck(); // Refresh deck display after modification
        }
    }

    void UpdateUI() {
        if (cardToModify != null) {
            string cardInfo = $"{cardToModify.cardName}\nEffect: {cardToModify.basePower}\n{cardToModify.description}";
            
            if (fungusToApply != null) {
                string fungusEffect = fungusToApply.modType switch
                {
                    FungusModType.Buff => "Power +20%, Energy -10%",
                    FungusModType.Debuff => "Power -20%, Energy +10%",
                    FungusModType.Heal => "Healing +50%",
                    FungusModType.Utility => "Energy -20%",
                    _ => "Unknown Effect"
                };
                
                cardInfo += $"\n\nSelected Fungus: {fungusToApply.modName}\nFungus Effect: {fungusEffect}";
            }
            
            cardInfoText.text = cardInfo;
        }
    }
}
