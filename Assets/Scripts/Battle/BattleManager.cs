using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using Cards;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class BattleManager : MonoBehaviour
{
    [Header("Battle Participants")]
    public PlayerStats player;
    public EnemyAI enemy;
    
    [Header("UI Areas")]
    public Transform handArea;
    public Transform centerPlayArea;
    public GameObject cardPrefab;
    public HandAreaLayout handLayout;
    
    [Header("Top Bar UI")]
    public TextMeshProUGUI playerHPText;
    public TextMeshProUGUI enemyHPText;
    public TextMeshProUGUI roundText;
    public TextMeshProUGUI energyText;
    
    [Header("Enemy Area UI")]
    public Image enemyPortrait;
    public TextMeshProUGUI enemyIntentText;
    public TextMeshProUGUI enemyBlockText; // Display enemy block amount
    public GameObject enemyFXContainer;
    
    [Header("Bottom Bar UI")]
    public Button endTurnButton;
    public Button drawButton;
    public Button infoButton;
    
    [Header("Celebration UI")]
    public BattleCelebrationUI celebrationUI;
    public BattleEndUI battleEndUI; // optional: used to show Return to Map on draw
    
    [Header("Battle State")]
    public List<CardSO> deck = new List<CardSO>();
    public List<CardSO> discardPile = new List<CardSO>();
    
    [Header("Drag and Drop")]
    public Image handAreaHighlight;
    public Color highlightColor = new Color(0.2f, 0.8f, 0.2f, 0.3f);
    public Color normalColor = new Color(1f, 1f, 1f, 0f);
    
    // Battle energy is separate from explore map energy
    private int currentEnergy = 5; // Battle energy per turn
    private int maxEnergy = 5;     // Battle energy per turn
    private int maxHandSize = 5;   // Increased from 4 for better options
    private int currentRound = 1;
    private bool isPlayerTurn = true;
    private CardUI draggedCard;
    private CardUI selectedCard;
    
    // End-of-turn HP resolution
    private int pendingPlayerDamage = 0;
    private int pendingPlayerHealing = 0;
    private int pendingEnemyDamage = 0;
    private int pendingEnemyBlockIgnore = 0; // Track block ignore amount
    
    // Round-based card limiting system
    [Header("Round Settings")]
    [SerializeField] private int maxCardsPerRound = 2; // Can only play 2 cards per round
    private int cardsPlayedThisRound = 0;

    void Start()
    {
        // Deduct tile energy cost from player health at the start of battle
        DeductTileEnergyCost();
        
        // Initialize battle state
        if (player != null && enemy != null)
        {
            // Set up the battle hand from the pre-selected hand (chosen in homebase)
            if (BattleContext.HasSelectedHand())
            {
                var selectedHand = BattleContext.GetSelectedHand();
                // Clear the deck and add the selected hand cards
                deck.Clear();
                deck.AddRange(selectedHand);
                Debug.Log($"[BattleManager] Initialized battle with {deck.Count} cards from pre-selected hand");
                
                // Create the hand UI directly from the selected cards (no drawing needed)
                CreateHandFromSelectedCards(selectedHand);
            }
            else
            {
                Debug.LogWarning("[BattleManager] No pre-selected hand found in BattleContext!");
                // Fallback: try to get hand from PlayerDeckManager
                if (PlayerDeckManager.Instance != null)
                {
                    var currentHand = PlayerDeckManager.Instance.GetCurrentHand();
                    deck.Clear();
                    deck.AddRange(currentHand);
                    Debug.Log($"[BattleManager] Fallback: using {deck.Count} cards from PlayerDeckManager");
                    CreateHandFromSelectedCards(currentHand);
                }
                else
                {
                    Debug.LogError("[BattleManager] No hand available for battle!");
                }
            }
            
            // Start player's turn
            StartPlayerTurn();
            
            // Update UI
            UpdateTopBar();
            UpdateEnemyArea();
        }
        else
        {
            Debug.LogError("[BattleManager] Player or Enemy not assigned!");
        }
        
        // Check if hand layout is connected
        if (handLayout == null)
        {
            Debug.LogError("[BattleManager] HandAreaLayout is not assigned! Please assign it in the inspector.");
        }
        
        // Setup celebration UI
        if (celebrationUI != null)
        {
            celebrationUI.OnCelebrationComplete += OnCelebrationComplete;
        }
        
        // Initialize enemy and apply pending reward context
        InitializeEnemyAndContext();
        
        // NEW: Setup UI components and button listeners
        Debug.Log("[BattleManager] Calling SetupUI to configure button listeners");
        SetupUI();
    }
    
    /// <summary>
    /// Create the hand UI directly from the pre-selected cards (no drawing needed)
    /// </summary>
    private void CreateHandFromSelectedCards(List<CardSO> selectedCards)
    {
        if (selectedCards == null || selectedCards.Count == 0)
        {
            Debug.LogWarning("[BattleManager] No selected cards to create hand from");
            return;
        }
        
        // Clear any existing hand
        ClearHand();
        
        // Create UI for each selected card
        foreach (var card in selectedCards)
        {
            if (card != null)
            {
                CreateCardInHand(card);
            }
        }
        
        // Force hand layout to refresh
        if (handLayout != null)
        {
            handLayout.RefreshLayout();
        }
        
        Debug.Log($"[BattleManager] Created hand UI with {selectedCards.Count} cards");
    }
    
    /// <summary>
    /// Deduct the tile energy cost from explore energy at the start of battle
    /// </summary>
    private void DeductTileEnergyCost()
    {
        int tileCost = BattleContext.GetTileEnergyCost();
        if (tileCost > 0 && EnergyManager.Instance != null)
        {
            Debug.Log($"[BattleManager] Deducting tile energy cost {tileCost} from explore energy");
            EnergyManager.Instance.UseEnergy(tileCost);
            
            // Show a message about the energy cost
            if (playerHPText != null)
            {
                StartCoroutine(ShowEnergyCostMessage(tileCost));
            }
        }
    }
    
    /// <summary>
    /// Show a temporary message about the energy cost deduction
    /// </summary>
    private IEnumerator ShowEnergyCostMessage(int cost)
    {
        string originalText = playerHPText.text;
        playerHPText.text = $"HP: {player.CurrentHP}/{player.MaxHP} (-{cost} energy from movement)";
        playerHPText.color = Color.red;
        
        yield return new WaitForSeconds(2f);
        
        playerHPText.text = originalText;
        playerHPText.color = Color.white;
    }

    private void InitializeEnemyAndContext()
    {
        // Randomize enemy HP and intent for variety
        if (enemy != null)
        {
            enemy.MaxHP = Random.Range(15, 22); // Reduced from 18-28 for better balance
            enemy.CurrentHP = enemy.MaxHP;
            enemy.NextIntentDamage = Random.Range(3, 7); // Reduced from 4-9 for better balance
        }

        // Apply pending reward to player deck immediately if it's a card,
        // but only grant ownership upon victory; we stage it as a temporary add.
        var reward = BattleContext.GetPendingReward();
        if (reward.Type == BattleContext.RewardType.Card)
        {
            var card = BattleContext.TryResolveCardByName(reward.Name);
            if (card != null)
            {
                // Add an extra copy of the reward card to the deck for this battle
                deck.Add(card);
                Debug.Log($"[BattleManager] Staged reward card '{card.cardName}' into battle deck.");
            }
        }
        else if (reward.Type == BattleContext.RewardType.Fungus)
        {
            Debug.Log($"[BattleManager] Pending fungus reward '{reward.Name}'. Will grant on victory.");
        }
    }

    void SetupUI()
    {
        Debug.Log("[BattleManager] SetupUI called - setting up button listeners");
        
        // Set up button listeners
        if (endTurnButton != null)
        {
            endTurnButton.onClick.AddListener(EndPlayerTurn);
            Debug.Log("[BattleManager] End Turn button listener added");
        }
        else
        {
            Debug.LogWarning("[BattleManager] End Turn button is null!");
        }
        
        if (drawButton != null)
        {
            drawButton.onClick.AddListener(DrawCard);
            Debug.Log("[BattleManager] Draw button listener added");
        }
        
        if (infoButton != null)
        {
            infoButton.onClick.AddListener(ShowBattleInfo);
            Debug.Log("[BattleManager] Info button listener added");
        }
            
        UpdateTopBar();
        Debug.Log("[BattleManager] SetupUI completed");
    }

    private void InitializeDeck()
    {
        // Clear existing deck
        deck.Clear();
        
        // Check if we have a stored hand from HomeBase
        if (BattleContext.HasSelectedHand())
        {
            List<CardSO> storedHand = BattleContext.GetSelectedHand();
            Debug.Log($"[BattleManager] Using stored hand from HomeBase: {storedHand.Count} cards");
            
            // Add the stored hand cards to the deck
            deck.AddRange(storedHand);
            
            // Also add some additional cards from PlayerDeckManager if available
            if (PlayerDeckManager.Instance != null)
            {
                List<CardSO> additionalCards = PlayerDeckManager.Instance.GetCurrentDeck();
                if (additionalCards != null && additionalCards.Count > 0)
                {
                    // Add cards that aren't already in the hand
                    foreach (var card in additionalCards)
                    {
                        if (!deck.Contains(card))
                        {
                            deck.Add(card);
                        }
                    }
                }
            }
            
            Debug.Log($"[BattleManager] Final deck size: {deck.Count} cards");
        }
        else
        {
            // Fallback: use PlayerDeckManager if no stored hand
            if (PlayerDeckManager.Instance != null)
            {
                deck.AddRange(PlayerDeckManager.Instance.GetCurrentDeck());
                Debug.Log($"[BattleManager] Using PlayerDeckManager deck: {deck.Count} cards");
            }
            else
            {
                Debug.LogWarning("[BattleManager] No stored hand and PlayerDeckManager not available!");
            }
        }
        
        // Shuffle the deck
        ShuffleDeck();
    }
    
    private void ShuffleDeck()
    {
        // Simple Fisher-Yates shuffle
        for (int i = deck.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            CardSO temp = deck[i];
            deck[i] = deck[j];
            deck[j] = temp;
        }
        Debug.Log($"[BattleManager] Deck shuffled, first card: {deck[0]?.cardName ?? "null"}");
    }
    
    private void ShuffleDiscardPileBackIntoDeck()
    {
        if (discardPile.Count == 0)
        {
            Debug.Log("[BattleManager] Discard pile is empty, nothing to shuffle back");
            return;
        }
        
        // Move all cards from discard pile back to deck
        deck.AddRange(discardPile);
        discardPile.Clear();
        
        // Shuffle the deck
        ShuffleDeck();
        
        Debug.Log($"[BattleManager] Shuffled {deck.Count} cards from discard pile back into deck");
    }
    
    private void MarkTileAsConquered()
    {
        // Get the tile position from BattleContext (we'll need to store this)
        Vector3Int tilePosition = BattleContext.GetTilePosition();
        
        if (ConqueredTileManager.Instance != null)
        {
            ConqueredTileManager.Instance.MarkTileAsConquered(tilePosition);
            Debug.Log($"[BattleManager] Marked tile at {tilePosition} as conquered");
        }
        else
        {
            Debug.LogWarning("[BattleManager] ConqueredTileManager not found, cannot mark tile as conquered");
        }
    }

    public void StartPlayerTurn()
    {
        isPlayerTurn = true;
        // Option A: Energy carryover system
        if (EnergyManager.Instance != null)
        {
            currentEnergy = maxEnergy + EnergyManager.Instance.EnergyCarryover;
            EnergyManager.Instance.ClearEnergyCarryover();
        }
        else
        {
            currentEnergy = maxEnergy;
        }
        
        // Reset round-based card system
        cardsPlayedThisRound = 0;
        Debug.Log($"[BattleManager] New round started. Deck: {deck?.Count ?? 0}, Discard: {discardPile?.Count ?? 0}");
        
        // Refresh card visuals to show they're available again (only if deck exists)
        if (deck != null && deck.Count > 0)
        {
            RefreshCardVisuals();
        }
        else
        {
            Debug.LogWarning("[BattleManager] Cannot refresh card visuals - deck is null or empty");
        }
        
        // NEW: Initialize End Turn button state
        UpdateEndTurnButtonState();
        
        DrawHand();
        enemy.ShowIntent();
        UpdateTopBar();
        UpdateEnemyArea();
    }
    
    /// <summary>
    /// Draws cards at the end of the turn to avoid drawing during card resolution
    /// </summary>
    private IEnumerator DrawCardsAtEndOfTurn(int cardsToDraw)
    {
        Debug.Log($"[BattleManager] Starting end-of-turn card draw for {cardsToDraw} cards");
        
        // Wait until the end of the current turn
        yield return new WaitUntil(() => !isPlayerTurn);
        
        Debug.Log($"[BattleManager] Player turn ended, drawing {cardsToDraw} cards from end-of-turn effect");
        
        // Draw the specified number of cards
        for (int i = 0; i < cardsToDraw; i++)
        {
            if (deck.Count > 0)
            {
                CardSO card = deck[0];
                deck.RemoveAt(0);
                CreateCardInHand(card);
                Debug.Log($"[BattleManager] Drew card '{card.cardName}' from end-of-turn effect ({i + 1}/{cardsToDraw})");
            }
            else if (discardPile.Count > 0)
            {
                // If deck is empty, shuffle discard pile back
                Debug.Log("[BattleManager] Deck empty, shuffling discard pile back");
                ShuffleDiscardPileBackIntoDeck();
                if (deck.Count > 0)
                {
                    CardSO card = deck[0];
                    deck.RemoveAt(0);
                    CreateCardInHand(card);
                    Debug.Log($"[BattleManager] Drew card '{card.cardName}' from shuffled discard pile ({i + 1}/{cardsToDraw})");
                }
            }
            else
            {
                Debug.LogWarning($"[BattleManager] No cards available to draw from end-of-turn effect ({i + 1}/{cardsToDraw})");
                break;
            }
        }
        
        // Force hand layout to refresh after drawing
        if (handLayout != null)
        {
            handLayout.RefreshLayout();
        }
        
        Debug.Log($"[BattleManager] End-of-turn card draw complete. Hand size: {handArea?.childCount ?? 0}");
    }

    public void DrawHand()
    {
        ClearHand();
        
        // If deck is empty, shuffle discard pile back into deck
        if (deck.Count == 0 && discardPile.Count > 0)
        {
            ShuffleDiscardPileBackIntoDeck();
        }
        
        int cardsToDraw = Mathf.Min(maxHandSize, deck.Count);
        
        for (int i = 0; i < cardsToDraw; i++)
        {
            if (deck.Count > 0)
            {
                CardSO card = deck[0];
                deck.RemoveAt(0);
                CreateCardInHand(card);
            }
        }
        
        // Force hand layout to refresh after all cards are created
        if (handLayout != null)
        {
            handLayout.RefreshLayout();
        }
        
        Debug.Log($"[BattleManager] Drew {cardsToDraw} cards. Deck: {deck.Count}, Discard: {discardPile.Count}");
    }

    void CreateCardInHand(CardSO card)
    {
        if (cardPrefab == null)
        {
            Debug.LogError("[BattleManager] Card prefab is null!");
            return;
        }
        
        if (handArea == null)
        {
            Debug.LogError("[BattleManager] Hand area is null!");
            return;
        }
        
        Debug.Log($"[BattleManager] Creating card in hand: {card.cardName} - Power: {card.basePower}, Hits: {card.hitCount}, IgnoreBlock: {card.ignoreBlock}, DrawCards: {card.drawCards}");
        
        var cardGO = Instantiate(cardPrefab, handArea);
        
        // Test if the GameObject has the right components
        var image = cardGO.GetComponent<Image>();
        var rectTransform = cardGO.GetComponent<RectTransform>();
        
        var ui = cardGO.GetComponent<CardUI>();
        if (ui != null)
        {
            ui.Initialize(card);
            ui.OnCardSelected += HandleCardSelection;
            ui.OnCardDragStarted += HandleCardDragStarted;
            ui.OnCardDragEnded += HandleCardDragEnded;
            
            // Add to hand layout if available
            if (handLayout != null)
            {
                handLayout.AddCard(cardGO.GetComponent<RectTransform>());
            }
            else
            {
                Debug.LogWarning("[BattleManager] HandAreaLayout not assigned!");
            }
        }
        else
        {
            Debug.LogError("[BattleManager] CardUI component not found on prefab!");
        }
    }

    public void DrawCard()
    {
        // If deck is empty, shuffle discard pile back into deck
        if (deck.Count == 0 && discardPile.Count > 0)
        {
            ShuffleDiscardPileBackIntoDeck();
        }
        
        if (deck.Count > 0)
        {
            CardSO card = deck[0];
            deck.RemoveAt(0);
            CreateCardInHand(card);
            
            // Force hand layout to refresh
            if (handLayout != null)
            {
                handLayout.RefreshLayout();
            }
            
            Debug.Log($"[BattleManager] Drew card: {card.cardName}. Deck: {deck.Count}, Discard: {discardPile.Count}");
        }
        else
        {
            Debug.Log("[BattleManager] Cannot draw card - deck and discard pile are empty");
        }
    }

    public void ClearHand()
    {
        if (handArea == null) return;
        
        foreach (Transform child in handArea)
            Destroy(child.gameObject);
    }

    // Card Selection and Drag Handling
    void HandleCardSelection(CardSO card)
    {
        Debug.Log($"[BattleManager] Card selected: {card.cardName}");
        
        // Clear previous selection
        ClearCardSelection();
        
        // Select the clicked card
        selectedCard = FindCardUI(card);
        if (selectedCard != null)
        {
            selectedCard.SetSelected(true);
            Debug.Log($"[BattleManager] Card {card.cardName} is now selected");
        }
    }

    void HandleCardDragStarted(CardUI cardUI)
    {
        if (!isPlayerTurn) return;
        
        Debug.Log($"[BattleManager] Started dragging card: {cardUI.CardData.cardName}");
        
        draggedCard = cardUI;
        
        // Show hand area highlight
        if (handAreaHighlight != null)
        {
            handAreaHighlight.color = highlightColor;
        }
        
        // Show play area highlight
        if (centerPlayArea != null)
        {
            Image playAreaImage = centerPlayArea.GetComponent<Image>();
            if (playAreaImage != null)
            {
                playAreaImage.color = new Color(0.2f, 0.8f, 0.2f, 0.3f); // Green highlight
            }
        }
    }

    void HandleCardDragEnded(CardUI cardUI)
    {
        // Hide hand area highlight
        if (handAreaHighlight != null)
        {
            handAreaHighlight.color = normalColor;
        }
        
        // Hide play area highlight
        if (centerPlayArea != null)
        {
            Image playAreaImage = centerPlayArea.GetComponent<Image>();
            if (playAreaImage != null)
            {
                playAreaImage.color = new Color(1f, 1f, 1f, 0f); // Transparent
            }
        }
        
        // Check if card was dropped over the center play area
        if (IsCardOverPlayArea(cardUI))
        {
            TryPlayCard(cardUI.CardData);
        }
        
        draggedCard = null;
    }

    bool IsCardOverPlayArea(CardUI cardUI)
    {
        if (centerPlayArea == null)
        {
            Debug.LogWarning("[BattleManager] Center play area is null!");
            return false;
        }
        
        // Get the play area's rect transform
        RectTransform playAreaRect = centerPlayArea.GetComponent<RectTransform>();
        if (playAreaRect == null)
        {
            Debug.LogWarning("[BattleManager] Center play area has no RectTransform!");
            return false;
        }
        
        // Use the current mouse position
        Vector2 mousePosition = Input.mousePosition;
        
        // Convert screen position to local position in play area
        Vector2 localPoint;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(playAreaRect, mousePosition, null, out localPoint))
        {
            Debug.LogWarning("[BattleManager] Failed to convert mouse position to play area local point");
            return false;
        }
        
        // Check if the point is within the play area bounds
        bool isOver = playAreaRect.rect.Contains(localPoint);
        return isOver;
    }

    CardUI FindCardUI(CardSO card)
    {
        if (handArea == null) return null;
        
        CardUI[] cardUIs = handArea.GetComponentsInChildren<CardUI>();
        foreach (var cardUI in cardUIs)
        {
            if (cardUI.CardData == card)
            {
                return cardUI;
            }
        }
        return null;
    }

    void ClearCardSelection()
    {
        if (selectedCard != null)
        {
            selectedCard.SetSelected(false);
            selectedCard = null;
        }
    }

    public bool TryPlayCard(CardSO card)
    {
        if (!isPlayerTurn) return false;
        
        // Check if celebration is active
        if (celebrationUI != null && celebrationUI.IsCelebrating) return false;
        
        // NEW: Check if we've reached the card limit for this round
        if (cardsPlayedThisRound >= maxCardsPerRound)
        {
            Debug.Log($"Cannot play more cards this round! Limit reached: {maxCardsPerRound}");
            return false;
        }
        
        // REMOVED: Same card restriction - players can now play the same card multiple times
        // if (exhaustedCards.Contains(card))
        // {
        //     Debug.Log($"Card '{card.cardName}' has already been played this round. Cannot play again.");
        //     return false;
        // }

        if (currentEnergy >= card.energyCost)
        {
            currentEnergy -= card.energyCost;
            ResolveCard(card);
            
            // Move the card to the center play area instead of destroying it
            MoveCardToPlayArea(card);
            
            // Add to discard pile
            discardPile.Add(card);
            
            // REMOVED: No longer tracking exhausted cards since same card can be played multiple times
            // exhaustedCards.Add(card);
            cardsPlayedThisRound++;

            Debug.Log($"Played {card.cardName}. Energy remaining: {currentEnergy}. Cards played this round: {cardsPlayedThisRound}/{maxCardsPerRound}");
            
            // Update the top bar AFTER incrementing the counter
            UpdateTopBar();
            
            // REMOVED: No longer updating card visuals for exhaustion since same card can be played multiple times
            // if (card != null)
            // {
            //     UpdateCardVisualState(card, false);
            // }
            
            // NEW: Update End Turn button state
            UpdateEndTurnButtonState();
            
            return true;
        }
        else
        {
            Debug.Log($"Not enough energy! Need {card.energyCost}, have {currentEnergy}");
            return false;
        }
    }
    
    /// <summary>
    /// NEW: Update End Turn button state based on cards played
    /// </summary>
    private void UpdateEndTurnButtonState()
    {
        Debug.Log($"[BattleManager] UpdateEndTurnButtonState called - cardsPlayed: {cardsPlayedThisRound}, maxCards: {maxCardsPerRound}, currentEnergy: {currentEnergy}");
        
        if (endTurnButton == null)
        {
            Debug.LogWarning("[BattleManager] End Turn button is null, cannot update state");
            return;
        }
        
        // Always enable End Turn button - player can always pass their turn
        endTurnButton.interactable = true;
        
        Debug.Log($"[BattleManager] End Turn button interactable set to: true");
        
        // Update button text to show what will happen
        var buttonText = endTurnButton.GetComponentInChildren<TextMeshProUGUI>();
        if (buttonText != null)
        {
            if (cardsPlayedThisRound > 0)
            {
                buttonText.text = $"End Turn ({cardsPlayedThisRound} cards played)";
            }
            else
            {
                buttonText.text = "Pass Turn";
            }
            Debug.Log($"[BattleManager] Button text updated to: {buttonText.text}");
        }
        else
        {
            Debug.LogWarning("[BattleManager] Could not find TextMeshProUGUI component in End Turn button");
        }
        
        Debug.Log($"[BattleManager] End Turn button state updated: interactable=true, cardsPlayed={cardsPlayedThisRound}");
    }
    
    /// <summary>
    /// Refresh card visuals to show availability
    /// </summary>
    private void RefreshCardVisuals()
    {
        if (handArea == null)
        {
            Debug.LogWarning("[BattleManager] RefreshCardVisuals called with null hand area");
            return;
        }
        
        // Refresh visuals for all cards currently in hand
        CardUI[] cardUIs = handArea.GetComponentsInChildren<CardUI>();
        foreach (var cardUI in cardUIs)
        {
            if (cardUI != null && cardUI.CardData != null)
            {
                UpdateCardVisualState(cardUI.CardData, true);
            }
        }
        
        Debug.Log($"[BattleManager] Refreshed visuals for {cardUIs.Length} cards in hand");
    }
    
    /// <summary>
    /// NEW: Update card visual state (available/exhausted)
    /// </summary>
    private void UpdateCardVisualState(CardSO card, bool isAvailable)
    {
        if (card == null)
        {
            Debug.LogWarning("[BattleManager] UpdateCardVisualState called with null card");
            return;
        }
        
        CardUI cardUI = FindCardUI(card);
        if (cardUI == null)
        {
            Debug.LogWarning($"[BattleManager] Could not find CardUI for card: {card.cardName}");
            return;
        }
        
        // Safely get the Button component
        Button button = cardUI.GetComponent<Button>();
        if (button != null)
        {
            button.interactable = isAvailable;
        }
        
        // Safely get the Image component
        Image image = cardUI.GetComponent<Image>();
        if (image != null)
        {
            if (isAvailable)
            {
                // Reset any visual effects (color, alpha, etc.)
                image.color = Color.white;
            }
            else
            {
                // Add visual effect to show exhaustion
                image.color = new Color(0.5f, 0.5f, 0.5f, 0.7f); // Grayed out
            }
        }
        
        Debug.Log($"[BattleManager] Updated card {card.cardName} visual state: {(isAvailable ? "Available" : "Exhausted")}");
    }

    void MoveCardToPlayArea(CardSO card)
    {
        if (handArea == null || centerPlayArea == null) return;
        
        // Find the card in hand
        CardUI cardUI = null;
        foreach (Transform child in handArea)
        {
            var ui = child.GetComponent<CardUI>();
            if (ui != null && ui.CardData == card)
            {
                cardUI = ui;
                break;
            }
        }
        
        if (cardUI != null)
        {
            // Remove from hand layout first
            if (handLayout != null)
            {
                handLayout.RemoveCard(cardUI.GetComponent<RectTransform>());
                Debug.Log($"[BattleManager] Removed {card.cardName} from hand layout");
            }
            
            // Move the card GameObject to the center play area
            cardUI.transform.SetParent(centerPlayArea, false);
            
            // Resize the card for the play area (make it smaller)
            RectTransform rectTransform = cardUI.GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                rectTransform.sizeDelta = new Vector2(150, 150); // Smaller size for played cards
            }
            
            // Disable drag and selection events for played cards
            cardUI.OnCardSelected -= HandleCardSelection;
            cardUI.OnCardDragStarted -= HandleCardDragStarted;
            cardUI.OnCardDragEnded -= HandleCardDragEnded;
            
            // Set the card as "played" (visual feedback)
            cardUI.SetSelected(false);
            cardUI.SetPlayed(true);
            
            Debug.Log($"[BattleManager] Moved {card.cardName} to play area");
        }
    }
    
    void RemoveCardFromHand(CardSO card)
    {
        if (handArea == null) return;
        
        foreach (Transform child in handArea)
        {
            var cardUI = child.GetComponent<CardUI>();
            if (cardUI != null && cardUI.CardData == card)
            {
                Destroy(child.gameObject);
                break;
            }
        }
    }

    void ResolveCard(CardSO card)
    {
        Debug.Log($"[BattleManager] Resolving card: {card.cardName}");
        Debug.Log($"[BattleManager] Card data - basePower: {card.basePower}, hitCount: {card.hitCount}, ignoreBlock: {card.ignoreBlock}, drawCards: {card.drawCards}");
        
        if (card.cardType == CardType.Fight)
        {
            // Handle multi-hit attacks
            int totalDamage = 0;
            int hitCount = card.hitCount > 0 ? card.hitCount : 1;
            
            Debug.Log($"[BattleManager] Processing {hitCount} hits with {card.basePower} damage each");
            
            for (int i = 0; i < hitCount; i++)
            {
                totalDamage += card.basePower;
                Debug.Log($"[BattleManager] Hit {i + 1}/{hitCount}: {card.basePower} damage (running total: {totalDamage})");
            }
            
            pendingEnemyDamage += totalDamage;
            Debug.Log($"[BattleManager] Queued {totalDamage} total damage to enemy ({hitCount} hits of {card.basePower})!");
            
            // Handle block ignore
            if (card.ignoreBlock > 0)
            {
                // Store block ignore amount for when damage is actually applied
                pendingEnemyBlockIgnore = Mathf.Max(pendingEnemyBlockIgnore, card.ignoreBlock);
                Debug.Log($"[BattleManager] Card ignores {card.ignoreBlock} block (total ignore: {pendingEnemyBlockIgnore})");
            }
        }
        else if (card.cardType == CardType.Explore)
        {
            Debug.Log("[BattleManager] Explored the area!");
        }
        else if (card.cardType == CardType.Water)
        {
            pendingPlayerHealing += card.baseHealing;
            Debug.Log($"[BattleManager] Queued {card.baseHealing} healing to player!");
        }
        else if (card.cardType == CardType.Energy)
        {
            currentEnergy += card.energyGain;
            Debug.Log($"[BattleManager] Gained {card.energyGain} energy!");
        }
        
        // Handle universal card effects (regardless of type)
        
        // Handle energy gain from any card type
        if (card.energyGain > 0 && card.cardType != CardType.Energy)
        {
            currentEnergy += card.energyGain;
            Debug.Log($"[BattleManager] Card granted {card.energyGain} energy!");
        }
        
        // Handle healing from any card type
        if (card.healingAmount > 0 && card.cardType != CardType.Water)
        {
            pendingPlayerHealing += card.healingAmount;
            Debug.Log($"[BattleManager] Card granted {card.healingAmount} healing!");
        }
        
        // Handle card drawing
        if (card.drawCards > 0)
        {
            Debug.Log($"[BattleManager] Card will draw {card.drawCards} cards at end of turn");
            // We'll handle drawing at the end of the turn to avoid drawing during card resolution
            StartCoroutine(DrawCardsAtEndOfTurn(card.drawCards));
        }
        
        UpdateTopBar();
        UpdateEnemyArea();
    }

    public void EndPlayerTurn()
    {
        Debug.Log("[BattleManager] EndPlayerTurn called!");
        
        if (!isPlayerTurn) 
        {
            Debug.Log("[BattleManager] EndPlayerTurn blocked - not player's turn");
            return;
        }
        
        // Check if celebration is active
        if (celebrationUI != null && celebrationUI.IsCelebrating) 
        {
            Debug.Log("[BattleManager] EndPlayerTurn blocked - celebration active");
            return;
        }
        
        Debug.Log($"[BattleManager] Processing end turn. Cards played: {cardsPlayedThisRound}/{maxCardsPerRound}");
        
        // Option A: Energy carryover system
        if (EnergyManager.Instance != null)
        {
            int carryover = Mathf.Min(currentEnergy, EnergyManager.Instance.MaxCarryover);
            EnergyManager.Instance.SetEnergyCarryover(carryover);
        }
        
        isPlayerTurn = false;
        Debug.Log("Player turn ended. Enemy turn starting...");
        
        // Reset cards played this round
        cardsPlayedThisRound = 0;

        // Resolve pending HP changes from player's cards
        ResolvePendingHPChanges();
        
        // Check for immediate victory/defeat after player's cards
        CheckForBattleEnd();
        
        // Enemy turn
        pendingPlayerDamage += enemy.NextIntentDamage;
        enemy.TakeTurn(player);
        
        // Clear enemy block at start of enemy turn
        enemy.ClearBlock();
        
        UpdateTopBar();
        
        // Resolve enemy damage at end of turn
        ResolvePendingHPChanges();
        
        // Check for game over
        CheckForBattleEnd();
        
        // Start next round
        currentRound++;
        StartPlayerTurn();
    }

    void UpdateTopBar()
    {
        if (playerHPText != null)
            playerHPText.text = $"HP: {player.CurrentHP}/{player.MaxHP}";
        if (enemyHPText != null)
            enemyHPText.text = $"Enemy: {enemy.CurrentHP}/{enemy.MaxHP}";
        if (roundText != null)
            roundText.text = $"Round: {currentRound} | Cards: {cardsPlayedThisRound}/{maxCardsPerRound}";
        if (energyText != null)
            energyText.text = $"Energy: {currentEnergy}/{maxEnergy}";
    }

    void UpdateEnemyArea()
    {
        if (enemy == null) return;
        
        if (enemyIntentText != null)
            enemyIntentText.text = $"Intent: Deal {enemy.NextIntentDamage} damage";
        if (enemyBlockText != null)
        {
            if (enemy.CurrentBlock > 0)
            {
                enemyBlockText.text = $"Block: {enemy.CurrentBlock}";
                enemyBlockText.color = Color.cyan; // Highlight block text
            }
            else
            {
                enemyBlockText.text = "Block: 0";
                enemyBlockText.color = Color.white; // Normal text
            }
        }
    }

    void ShowBattleInfo()
    {
        Debug.Log($"Battle Info - Round: {currentRound}, Cards in deck: {deck.Count}, Cards in discard: {discardPile.Count}");
    }
    
    private void ResolvePendingHPChanges()
    {
        // Resolve enemy damage
        if (pendingEnemyDamage > 0)
        {
            Debug.Log($"[BattleManager] About to apply {pendingEnemyDamage} damage to enemy (current HP: {enemy.CurrentHP})");
            Debug.Log($"[BattleManager] Block ignore amount: {pendingEnemyBlockIgnore}");
            enemy.TakeDamage(pendingEnemyDamage, pendingEnemyBlockIgnore);
            Debug.Log($"[BattleManager] Enemy HP after damage: {enemy.CurrentHP}");
            pendingEnemyDamage = 0;
            pendingEnemyBlockIgnore = 0; // Reset block ignore after application
        }
        
        // Resolve player healing
        if (pendingPlayerHealing > 0)
        {
            player.Heal(pendingPlayerHealing);
            Debug.Log($"Resolved {pendingPlayerHealing} healing to player!");
            pendingPlayerHealing = 0;
        }
        
        // Resolve player damage
        if (pendingPlayerDamage > 0)
        {
            player.TakeDamage(pendingPlayerDamage);
            Debug.Log($"Resolved {pendingPlayerDamage} damage to player!");
            pendingPlayerDamage = 0;
        }
        
        UpdateTopBar();
    }
    
    private void CheckForBattleEnd()
    {
        if (player.CurrentHP <= 0)
        {
            Debug.Log("Game Over! Player defeated!");
            ShowDefeat();
            return;
        }
        if (enemy.CurrentHP <= 0)
        {
            Debug.Log("Victory! Enemy defeated!");
            
            // Mark the tile as conquered
            MarkTileAsConquered();
            
            GrantPendingRewardToPlayer();
            ApplyPostBattleHealing();
            ShowVictory();
            return;
        }
        // Draw condition: no energy and no cards left in deck and hand
        bool noEnergy = currentEnergy <= 0;
        bool noCardsLeft = deck.Count == 0 && handArea != null && handArea.childCount == 0;
        if (noEnergy && noCardsLeft)
        {
            Debug.Log("Battle ended in a draw. No energy and no cards remaining.");
            if (battleEndUI != null)
            {
                battleEndUI.ShowReturnButton(true);
            }
            return;
        }
    }

    private void GrantPendingRewardToPlayer()
    {
        var reward = BattleContext.GetPendingReward();
        if (reward.Type == BattleContext.RewardType.Card)
        {
            var card = BattleContext.TryResolveCardByName(reward.Name);
            if (card != null && PlayerDeckManager.Instance != null)
            {
                PlayerDeckManager.Instance.AddAvailableCard(card);
                Debug.Log($"[BattleManager] Granted reward card '{card.cardName}' to player's collection.");
            }
        }
        else if (reward.Type == BattleContext.RewardType.Fungus)
        {
            // Try to find the fungus mod by name and add it to the player's inventory
            var fungusMod = TryResolveFungusByName(reward.Name);
            if (fungusMod != null)
            {
                // Find or create FungusInventory
                FungusInventory fungusInventory = FindFirstObjectByType<FungusInventory>();
                if (fungusInventory == null)
                {
                    // Create a new FungusInventory if none exists
                    GameObject inventoryObj = new GameObject("FungusInventory");
                    fungusInventory = inventoryObj.AddComponent<FungusInventory>();
                    DontDestroyOnLoad(inventoryObj);
                    Debug.Log("[BattleManager] Created new FungusInventory for fungus rewards");
                }
                
                fungusInventory.AddModToInventory(fungusMod);
                Debug.Log($"[BattleManager] Granted fungus reward '{fungusMod.modName}' to player's inventory.");
            }
            else
            {
                Debug.LogWarning($"[BattleManager] Could not resolve fungus reward '{reward.Name}'");
            }
        }

        BattleContext.Clear();
    }
    
    /// <summary>
    /// Try to resolve a fungus mod by name from available fungus assets
    /// </summary>
    private FungusModSO TryResolveFungusByName(string fungusName)
    {
        if (string.IsNullOrEmpty(fungusName)) return null;

#if UNITY_EDITOR
        // Try to load by known asset path patterns in the editor
        string[] searchInFolders = { "Assets/ScriptableObjects/Fungus" };
        string[] guids = AssetDatabase.FindAssets($"t:{nameof(FungusModSO)} {fungusName}", searchInFolders);
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var fungus = AssetDatabase.LoadAssetAtPath<FungusModSO>(path);
            if (fungus != null && fungus.modName == fungusName) return fungus;
        }
#endif
        Debug.LogWarning($"[BattleManager] Could not resolve FungusModSO by name '{fungusName}'.");
        return null;
    }
    
    /// <summary>
    /// Apply post-battle healing and check for player death
    /// </summary>
    private void ApplyPostBattleHealing()
    {
        if (PlayerHealthManager.Instance != null)
        {
            // Apply post-battle healing
            PlayerHealthManager.Instance.ApplyPostBattleHealing();
            
            // Check if player died after healing
            if (PlayerHealthManager.Instance.IsDead)
            {
                Debug.Log("[BattleManager] Player died after battle, death sequence will handle scene transition.");
                // The PlayerHealthManager will handle the death sequence and scene transition
                return;
            }
        }
        
        // If player survived, return to explore map
        Debug.Log("[BattleManager] Battle victory! Returning to explore map...");
        ReturnToExploreMap();
    }
    
    /// <summary>
    /// Return to explore map scene after victory
    /// </summary>
    private void ReturnToExploreMap()
    {
        // Save progress before returning to preserve current game state
        SaveSystem.SaveProgress();
        
        if (SceneController.Instance != null)
        {
            SceneController.Instance.GoToExploreMap();
        }
        else
        {
            Debug.LogError("[BattleManager] SceneController not found! Cannot return to explore map.");
            // Fallback: use direct scene loading
            UnityEngine.SceneManagement.SceneManager.LoadScene("05_ExploreMap");
        }
    }
    
    private void ShowVictory()
    {
        if (celebrationUI != null)
        {
            celebrationUI.ShowVictory();
        }
        else
        {
            Debug.Log("Victory! Enemy defeated!");
            // If no celebration UI, return to map immediately
            ReturnToExploreMap();
        }
    }
    
    private void ShowDefeat()
    {
        if (celebrationUI != null)
        {
            celebrationUI.ShowDefeat();
        }
        else
        {
            Debug.Log("Game Over! Player defeated!");
            // If no celebration UI, return to home base immediately
            ReturnToHomeBase();
        }
    }
    
    /// <summary>
    /// Return to home base scene after defeat
    /// </summary>
    private void ReturnToHomeBase()
    {
        if (SceneController.Instance != null)
        {
            SceneController.Instance.GoToHomeBase();
        }
        else
        {
            Debug.LogError("[BattleManager] SceneController not found! Cannot return to home base.");
            // Fallback: use direct scene loading
            UnityEngine.SceneManagement.SceneManager.LoadScene("02_HomeBase");
        }
    }
    
    private void OnCelebrationComplete()
    {
        // Handle what happens after celebration
        Debug.Log("Celebration complete. Battle ended.");
        
        // Check if player died during the battle
        if (PlayerHealthManager.Instance != null && PlayerHealthManager.Instance.IsDead)
        {
            Debug.Log("[BattleManager] Player died during battle, death sequence will handle scene transition.");
            // The PlayerHealthManager will handle the death sequence and scene transition
            return;
        }
        
        // If player survived and we're in victory celebration, return to explore map
        if (enemy.CurrentHP <= 0)
        {
            ReturnToExploreMap();
        }
        else
        {
            // If we're in defeat celebration, return to home base
            ReturnToHomeBase();
        }
    }

    [ContextMenu("Give Enemy Block (Test)")]
    public void GiveEnemyBlockTest()
    {
        if (enemy != null)
        {
            enemy.AddBlock(5);
            UpdateEnemyArea();
            Debug.Log("[BattleManager] Gave enemy 5 block for testing");
        }
    }
    
    [ContextMenu("Clear Enemy Block (Test)")]
    public void ClearEnemyBlockTest()
    {
        if (enemy != null)
        {
            enemy.ClearBlock();
            UpdateEnemyArea();
            Debug.Log("[BattleManager] Cleared enemy block for testing");
        }
    }
    
    [ContextMenu("Inspect Hand Cards")]
    public void InspectHandCards()
    {
        Debug.Log("[BattleManager] Inspecting hand cards...");
        if (handArea != null)
        {
            CardUI[] handCards = handArea.GetComponentsInChildren<CardUI>();
            Debug.Log($"[BattleManager] Found {handCards.Length} cards in hand");
            
            foreach (var cardUI in handCards)
            {
                if (cardUI.CardData != null)
                {
                    var card = cardUI.CardData;
                    Debug.Log($"[BattleManager] Card: {card.cardName} - Power: {card.basePower}, Hits: {card.hitCount}, IgnoreBlock: {card.ignoreBlock}, DrawCards: {card.drawCards}");
                }
            }
        }
    }
    
    [ContextMenu("Inspect Deck Cards")]
    public void InspectDeckCards()
    {
        Debug.Log("[BattleManager] Inspecting deck cards...");
        Debug.Log($"[BattleManager] Deck has {deck.Count} cards");
        
        for (int i = 0; i < Mathf.Min(deck.Count, 5); i++) // Show first 5 cards
        {
            var card = deck[i];
            if (card != null)
            {
                Debug.Log($"[BattleManager] Deck[{i}]: {card.cardName} - Power: {card.basePower}, Hits: {card.hitCount}, IgnoreBlock: {card.ignoreBlock}, DrawCards: {card.drawCards}");
            }
        }
    }
}
