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

    void Start()
    {
        Debug.Log("[BattleManager] Start() called!");
        
        SetupUI();
        Debug.Log("[BattleManager] SetupUI() completed");
        
        InitializeDeck();
        Debug.Log("[BattleManager] InitializeDeck() completed");
        
        // Check if hand layout is connected
        if (handLayout == null)
        {
            Debug.LogError("[BattleManager] HandAreaLayout is not assigned! Please assign it in the inspector.");
        }
        else
        {
            Debug.Log("[BattleManager] HandAreaLayout is connected");
        }
        
        StartPlayerTurn();
        Debug.Log("[BattleManager] StartPlayerTurn() completed");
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
        Debug.Log("[BattleManager] Initializing deck...");
        
        // Load some basic cards for testing
        if (deck.Count == 0)
        {
            Debug.Log("[BattleManager] Loading cards from Resources...");
            
            // Load cards using AssetDatabase (works in editor)
            #if UNITY_EDITOR
            var basicAttack = AssetDatabase.LoadAssetAtPath<CardSO>("Assets/ScriptableObjects/Cards/Basic Attack.asset");
            var basicDefend = AssetDatabase.LoadAssetAtPath<CardSO>("Assets/ScriptableObjects/Cards/Basic Defend.asset");
            var basicHeal = AssetDatabase.LoadAssetAtPath<CardSO>("Assets/ScriptableObjects/Cards/Basic Heal.asset");
            var basicEnergy = AssetDatabase.LoadAssetAtPath<CardSO>("Assets/ScriptableObjects/Cards/Basic Energy.asset");
            #else
            // For builds, we'll need to use Resources.Load or assign cards manually
            var basicAttack = Resources.Load<CardSO>("Cards/Basic Attack");
            var basicDefend = Resources.Load<CardSO>("Cards/Basic Defend");
            var basicHeal = Resources.Load<CardSO>("Cards/Basic Heal");
            var basicEnergy = Resources.Load<CardSO>("Cards/Basic Energy");
            #endif
            
            Debug.Log($"[BattleManager] Basic Attack loaded: {basicAttack != null}");
            Debug.Log($"[BattleManager] Basic Defend loaded: {basicDefend != null}");
            Debug.Log($"[BattleManager] Basic Heal loaded: {basicHeal != null}");
            Debug.Log($"[BattleManager] Basic Energy loaded: {basicEnergy != null}");
            
            if (basicAttack != null) deck.Add(basicAttack);
            if (basicDefend != null) deck.Add(basicDefend);
            if (basicHeal != null) deck.Add(basicHeal);
            if (basicEnergy != null) deck.Add(basicEnergy);
            
            // Add duplicates for a proper deck
            for (int i = 0; i < 3; i++)
            {
                if (basicAttack != null) deck.Add(basicAttack);
                if (basicDefend != null) deck.Add(basicDefend);
            }
            
            Debug.Log($"[BattleManager] Deck initialized with {deck.Count} cards");
        }
        else
        {
            Debug.Log($"[BattleManager] Deck already has {deck.Count} cards");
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
        
        Debug.Log($"Player turn started. Energy: {currentEnergy}");
    }

    public void DrawHand()
    {
        Debug.Log($"[BattleManager] Drawing hand... Cards in deck: {deck.Count}");
        ClearHand();
        int cardsToDraw = Mathf.Min(maxHandSize, deck.Count);
        Debug.Log($"[BattleManager] Drawing {cardsToDraw} cards");
        
        for (int i = 0; i < cardsToDraw; i++)
        {
            if (deck.Count > 0)
            {
                CardSO card = deck[0];
                deck.RemoveAt(0);
                CreateCardInHand(card);
                Debug.Log($"[BattleManager] Created card in hand: {card.cardName}");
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
        Debug.Log($"[BattleManager] Creating card in hand: {card.cardName}");
        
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
        
        Debug.Log($"[BattleManager] Creating card in hand area: {handArea?.name}");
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
            
            Debug.Log($"[BattleManager] CardUI initialized for {card.cardName}");
        }
        else
        {
            Debug.LogError("[BattleManager] CardUI component not found on prefab!");
        }
    }

    public void DrawCard()
    {
        Debug.Log($"[BattleManager] Draw button pressed. Cards in deck: {deck.Count}");
        
        if (deck.Count > 0)
        {
            CardSO card = deck[0];
            deck.RemoveAt(0);
            CreateCardInHand(card);
            Debug.Log($"Drew card: {card.cardName}");
        }
        else
        {
            Debug.Log("No cards left in deck!");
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
        Debug.Log($"[BattleManager] Ended dragging card: {cardUI.CardData.cardName}");
        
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
            Debug.Log($"[BattleManager] Card {cardUI.CardData.cardName} dropped over play area - attempting to play");
            TryPlayCard(cardUI.CardData);
        }
        else
        {
            Debug.Log("[BattleManager] Card dropped outside play area - no action taken");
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
        Debug.Log($"[BattleManager] Mouse position: {mousePosition}");
        
        // Convert screen position to local position in play area
        Vector2 localPoint;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(playAreaRect, mousePosition, null, out localPoint))
        {
            Debug.LogWarning("[BattleManager] Failed to convert mouse position to play area local point");
            return false;
        }
        
        Debug.Log($"[BattleManager] Local point in play area: {localPoint}");
        Debug.Log($"[BattleManager] Play area rect: {playAreaRect.rect}");
        
        // Check if the point is within the play area bounds
        bool isOver = playAreaRect.rect.Contains(localPoint);
        Debug.Log($"[BattleManager] Mouse over play area: {isOver}");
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
            enemy.TakeDamage(card.basePower);
            Debug.Log($"Dealt {card.basePower} damage to enemy!");
        }
        else if (card.cardType == CardType.Explore)
        {
            Debug.Log("Explored the area!");
        }
        else if (card.cardType == CardType.Water)
        {
            player.Heal(card.baseHealing);
            Debug.Log($"Healed {card.baseHealing} HP!");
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
        
        isPlayerTurn = false;
        Debug.Log("Player turn ended. Enemy turn starting...");
        
        // Enemy turn
        enemy.TakeTurn(player);
        UpdateTopBar();
        
        // Check for game over
        if (player.CurrentHP <= 0)
        {
            Debug.Log("Game Over! Player defeated!");
            return;
        }
        if (enemy.CurrentHP <= 0)
        {
            Debug.Log("Victory! Enemy defeated!");
            return;
        }
        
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
}
