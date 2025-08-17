using UnityEngine;
using UnityEngine.UI;
using TMPro;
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

    void Start()
    {
        SetupUI();
        InitializeDeck();

        // Initialize enemy and apply pending reward context
        InitializeEnemyAndContext();
        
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
        
        StartPlayerTurn();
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
        // Set up button listeners
        if (endTurnButton != null)
            endTurnButton.onClick.AddListener(EndPlayerTurn);
        if (drawButton != null)
            drawButton.onClick.AddListener(DrawCard);
        if (infoButton != null)
            infoButton.onClick.AddListener(ShowBattleInfo);
            
        UpdateTopBar();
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
        DrawHand();
        enemy.ShowIntent();
        UpdateTopBar();
        UpdateEnemyArea();
    }

    public void DrawHand()
    {
        ClearHand();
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
        if (deck.Count > 0)
        {
            CardSO card = deck[0];
            deck.RemoveAt(0);
            CreateCardInHand(card);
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
        
        if (currentEnergy >= card.energyCost)
        {
            currentEnergy -= card.energyCost;
            ResolveCard(card);
            UpdateTopBar();
            
            // Move the card to the center play area instead of destroying it
            MoveCardToPlayArea(card);
            
            // Add to discard pile
            discardPile.Add(card);
            
            Debug.Log($"Played {card.cardName}. Energy remaining: {currentEnergy}");
            return true;
        }
        else
        {
            Debug.Log($"Not enough energy! Need {card.energyCost}, have {currentEnergy}");
            return false;
        }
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
        if (card.cardType == CardType.Fight)
        {
            pendingEnemyDamage += card.basePower;
            Debug.Log($"Queued {card.basePower} damage to enemy!");
        }
        else if (card.cardType == CardType.Explore)
        {
            Debug.Log("Explored the area!");
        }
        else if (card.cardType == CardType.Water)
        {
            pendingPlayerHealing += card.baseHealing;
            Debug.Log($"Queued {card.baseHealing} healing!");
        }
        else if (card.cardType == CardType.Energy)
        {
            currentEnergy += card.energyGain;
            Debug.Log($"Gained {card.energyGain} energy!");
        }
        
        UpdateTopBar();
        UpdateEnemyArea();
    }

    public void EndPlayerTurn()
    {
        if (!isPlayerTurn) return;
        
        // Check if celebration is active
        if (celebrationUI != null && celebrationUI.IsCelebrating) return;
        
        // Option A: Energy carryover system
        if (EnergyManager.Instance != null)
        {
            int carryover = Mathf.Min(currentEnergy, EnergyManager.Instance.MaxCarryover);
            EnergyManager.Instance.SetEnergyCarryover(carryover);
        }
        
        isPlayerTurn = false;
        Debug.Log("Player turn ended. Enemy turn starting...");
        
        // Resolve pending HP changes from player's cards
        ResolvePendingHPChanges();
        
        // Check for immediate victory/defeat after player's cards
        CheckForBattleEnd();
        
        // Enemy turn
        pendingPlayerDamage += enemy.NextIntentDamage;
        enemy.TakeTurn(player);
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
            roundText.text = $"Round: {currentRound}";
        if (energyText != null)
            energyText.text = $"Energy: {currentEnergy}/{maxEnergy}";
    }

    void UpdateEnemyArea()
    {
        if (enemyIntentText != null)
            enemyIntentText.text = $"Intent: Deal {enemy.NextIntentDamage} damage";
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
            enemy.TakeDamage(pendingEnemyDamage);
            Debug.Log($"Resolved {pendingEnemyDamage} damage to enemy!");
            pendingEnemyDamage = 0;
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
            // If there is a fungus inventory system available, grant there; for now just log
            Debug.Log($"[BattleManager] Granted fungus reward '{reward.Name}' to player (stub).");
        }

        BattleContext.Clear();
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
}
