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
    
    private int currentEnergy = 3;
    private int maxEnergy = 3;
    private int maxHandSize = 5;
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
            enemy.MaxHP = Random.Range(18, 28);
            enemy.CurrentHP = enemy.MaxHP;
            enemy.NextIntentDamage = Random.Range(4, 9);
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

    void InitializeDeck()
    {
        // Load some basic cards for testing
        if (deck.Count == 0)
        {
            // Load cards using AssetDatabase (works in editor)
            #if UNITY_EDITOR
            var basicAttack = AssetDatabase.LoadAssetAtPath<CardSO>("Assets/ScriptableObjects/Cards/Basic Attack.asset");
            var basicDefend = AssetDatabase.LoadAssetAtPath<CardSO>("Assets/ScriptableObjects/Cards/Basic Defend.asset");
            var basicHeal = AssetDatabase.LoadAssetAtPath<CardSO>("Assets/ScriptableObjects/Cards/Basic Heal.asset");
            var basicEnergy = AssetDatabase.LoadAssetAtPath<CardSO>("Assets/ScriptableObjects/Cards/Basic Energy.asset");
            
            // Load uncommon cards
            var doubleAttack = AssetDatabase.LoadAssetAtPath<CardSO>("Assets/ScriptableObjects/Cards/Double Attack.asset");
            var shieldBlock = AssetDatabase.LoadAssetAtPath<CardSO>("Assets/ScriptableObjects/Cards/Shield Block.asset");
            
            // Load rare cards
            var energyBurst = AssetDatabase.LoadAssetAtPath<CardSO>("Assets/ScriptableObjects/Cards/Energy Burst.asset");
            var massHeal = AssetDatabase.LoadAssetAtPath<CardSO>("Assets/ScriptableObjects/Cards/Mass Heal.asset");
            #else
            // For builds, we'll need to use Resources.Load or assign cards manually
            var basicAttack = Resources.Load<CardSO>("Cards/Basic Attack");
            var basicDefend = Resources.Load<CardSO>("Cards/Basic Defend");
            var basicHeal = Resources.Load<CardSO>("Cards/Basic Heal");
            var basicEnergy = Resources.Load<CardSO>("Cards/Basic Energy");
            
            // Load uncommon cards
            var doubleAttack = Resources.Load<CardSO>("Cards/Double Attack");
            var shieldBlock = Resources.Load<CardSO>("Cards/Shield Block");
            
            // Load rare cards
            var energyBurst = Resources.Load<CardSO>("Cards/Energy Burst");
            var massHeal = Resources.Load<CardSO>("Cards/Mass Heal");
            #endif
            
            // Add basic cards (common)
            if (basicAttack != null) deck.Add(basicAttack);
            if (basicDefend != null) deck.Add(basicDefend);
            if (basicHeal != null) deck.Add(basicHeal);
            if (basicEnergy != null) deck.Add(basicEnergy);
            
            // Add uncommon cards (at least 2)
            if (doubleAttack != null) deck.Add(doubleAttack);
            if (shieldBlock != null) deck.Add(shieldBlock);
            if (doubleAttack != null) deck.Add(doubleAttack); // Add another copy for more variety
            
            // Add rare cards (at least 1)
            if (energyBurst != null) deck.Add(energyBurst);
            if (massHeal != null) deck.Add(massHeal);
            
            // Add more duplicates for a proper deck size
            for (int i = 0; i < 2; i++)
            {
                if (basicAttack != null) deck.Add(basicAttack);
                if (basicDefend != null) deck.Add(basicDefend);
                if (basicHeal != null) deck.Add(basicHeal);
            }
        }
        
        ShuffleDeck();
    }

    void ShuffleDeck()
    {
        for (int i = deck.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            CardSO temp = deck[i];
            deck[i] = deck[randomIndex];
            deck[randomIndex] = temp;
        }
    }

    public void StartPlayerTurn()
    {
        isPlayerTurn = true;
        currentEnergy = maxEnergy;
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
        
        isPlayerTurn = false;
        Debug.Log("Player turn ended. Enemy turn starting...");
        
        // Resolve pending HP changes from player's cards
        ResolvePendingHPChanges();
        
        // Check for immediate victory/defeat after player's cards
        if (CheckForBattleEnd()) return;
        
        // Enemy turn
        pendingPlayerDamage += enemy.NextIntentDamage;
        enemy.TakeTurn(player);
        UpdateTopBar();
        
        // Resolve enemy damage at end of turn
        ResolvePendingHPChanges();
        
        // Check for game over
        if (CheckForBattleEnd()) return;
        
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
    
    private bool CheckForBattleEnd()
    {
        if (player.CurrentHP <= 0)
        {
            Debug.Log("Game Over! Player defeated!");
            ShowDefeat();
            return true;
        }
        if (enemy.CurrentHP <= 0)
        {
            Debug.Log("Victory! Enemy defeated!");
            GrantPendingRewardToPlayer();
            ShowVictory();
            return true;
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
            return true;
        }
        return false;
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
    
    private void ShowVictory()
    {
        if (celebrationUI != null)
        {
            celebrationUI.ShowVictory();
        }
        else
        {
            Debug.Log("Victory! Enemy defeated!");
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
        }
    }
    
    private void OnCelebrationComplete()
    {
        // Handle what happens after celebration (e.g., return to map, restart battle, etc.)
        Debug.Log("Celebration complete. Battle ended.");
        // You can add scene transition logic here
    }
}
