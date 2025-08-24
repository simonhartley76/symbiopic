using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Cards;

[DefaultExecutionOrder(-200)] // Run before CardSetupManager

public class PlayerDeckManager : MonoBehaviour
{
    private static PlayerDeckManager instance;
    public static PlayerDeckManager Instance => instance;

    /// <summary>
    /// Check if a PlayerDeckManager instance already exists
    /// </summary>
    public static bool HasInstance => instance != null;
    
    /// <summary>
    /// Get the current instance, creating one if none exists
    /// </summary>
    public static PlayerDeckManager GetOrCreateInstance()
    {
        if (instance == null)
        {
            // Try to find an existing instance first
            instance = FindFirstObjectByType<PlayerDeckManager>();
            if (instance == null)
            {
                // Create a new instance if none exists
                GameObject go = new GameObject("PlayerDeckManager");
                instance = go.AddComponent<PlayerDeckManager>();
                DontDestroyOnLoad(go);
            }
        }
        return instance;
    }

    [Header("Deck Settings")]
    [SerializeField] private List<CardSO> allAvailableCards = new List<CardSO>();
    [SerializeField] private int startingDeckSize = 12; // Start with smaller deck
    [SerializeField] private int maxDeckSize = 25; // Maximum deck size
    [SerializeField] private int currentDeckSize; // Current deck size (starts at startingDeckSize)
    [SerializeField] private int handSize = 5;  // Increased from 4 for better options
    
    // Progressive drawing system
    [SerializeField] private int cardsPerTurn = 3; // Draw 3 new cards per turn for better card flow

    // Deck progression system
    [SerializeField] private int gamesPlayed = 0; // Track games completed
    [SerializeField] private int deckSizeIncreaseThreshold = 3; // Increase deck size every 3 games
    [SerializeField] private int deckSizeIncreaseAmount = 2; // Add 2 cards per increase

    [Header("Starting Hand Management")]
    [SerializeField] private bool hasConfirmedStartingHand = false;

    private List<CardSO> currentDeck = new List<CardSO>();
    private List<CardSO> currentHand = new List<CardSO>();
    private bool isInitialized = false;

    public List<CardSO> AllAvailableCards => allAvailableCards;
    public int DeckSize => currentDeckSize;
    public int HandSize => handSize;
    public int CardsPerTurn => cardsPerTurn;
    public int StartingDeckSize => startingDeckSize;
    public int MaxDeckSize => maxDeckSize;
    public int GamesPlayed => gamesPlayed;
    
    public bool IsDeckReady => isInitialized && (currentDeck.Count > 0 || currentHand.Count > 0);
    public bool HasConfirmedStartingHand => hasConfirmedStartingHand;

    private void Awake()
    {
        try
        {
            // Check if another instance already exists
            if (instance != null && instance != this)
            {
                Debug.LogWarning($"[PlayerDeckManager] Multiple instances detected! Destroying duplicate. Instance: {instance.name}, This: {gameObject.name}");
                Destroy(gameObject);
                return;
            }
            
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
                
                // Initialize current deck size to starting value
                currentDeckSize = startingDeckSize;
                
                // Initialize with empty collections
                currentDeck = new List<CardSO>();
                currentHand = new List<CardSO>();
                
                Debug.Log($"[PlayerDeckManager] Initialized with deck size: {currentDeckSize}");
            }
            else
            {
                Debug.LogWarning("[PlayerDeckManager] Multiple instances detected! Destroying duplicate.");
                Destroy(gameObject);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[PlayerDeckManager] Error in Awake: {e.Message}\n{e.StackTrace}");
        }
    }

    public void AddAvailableCard(CardSO card)
    {
        if (card == null)
        {
            Debug.LogError("[PlayerDeckManager] Cannot add null card to available cards!");
            return;
        }

        if (!allAvailableCards.Contains(card))
        {
            allAvailableCards.Add(card);
        }
    }

    public void AddAvailableCards(List<CardSO> cards)
    {
        if (cards == null)
        {
            Debug.LogError("[PlayerDeckManager] Cannot add null card list!");
            return;
        }

        foreach (var card in cards)
        {
            AddAvailableCard(card);
        }
    }
    
    /// <summary>
    /// Clear all available cards
    /// </summary>
    public void ClearAvailableCards()
    {
        allAvailableCards.Clear();
        Debug.Log("[PlayerDeckManager] Cleared all available cards.");
    }

    public void InitializeDeck()
    {
        try
        {
            if (allAvailableCards == null || allAvailableCards.Count == 0)
            {
                Debug.LogWarning("[PlayerDeckManager] No cards available to initialize deck!");
                // Even if no cards are available, mark as initialized to prevent infinite retries
                isInitialized = true;
                return;
            }

            // Clear existing deck and hand
            currentDeck.Clear();
            currentHand.Clear();

            // Create a balanced deck with more attack cards
            var balancedCards = CreateBalancedDeck();
            int cardsToAdd = Mathf.Min(currentDeckSize, balancedCards.Count);
            
            for (int i = 0; i < cardsToAdd; i++)
            {
                if (balancedCards[i] != null)
                {
                    currentDeck.Add(balancedCards[i]);
                }
            }

            // Draw initial hand
            DrawInitialHand();
            isInitialized = true;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[PlayerDeckManager] Error in InitializeDeck: {e.Message}\n{e.StackTrace}");
            // Even if there's an error, mark as initialized to prevent infinite retries
            isInitialized = true;
        }
    }
    
    /// <summary>
    /// Creates a balanced deck with more attack cards for better battle success
    /// </summary>
    private List<CardSO> CreateBalancedDeck()
    {
        var balancedCards = new List<CardSO>();
        var attackCards = new List<CardSO>();
        var defensiveCards = new List<CardSO>();
        var utilityCards = new List<CardSO>();
        
        // Categorize all available cards
        foreach (var card in allAvailableCards)
        {
            if (card == null) continue;
            
            if (card.cardType == CardType.Fight && card.basePower > 0)
            {
                attackCards.Add(card);
            }
            else if (card.cardType == CardType.Fight && card.baseHealing > 0)
            {
                defensiveCards.Add(card);
            }
            else
            {
                utilityCards.Add(card);
            }
        }
        
        // Ensure we have a good mix: 60% attack, 25% defensive, 15% utility
        int targetAttackCards = Mathf.RoundToInt(currentDeckSize * 0.6f);
        int targetDefensiveCards = Mathf.RoundToInt(currentDeckSize * 0.25f);
        int targetUtilityCards = Mathf.RoundToInt(currentDeckSize * 0.15f);
        
        // Add attack cards first (most important for winning battles)
        for (int i = 0; i < Mathf.Min(targetAttackCards, attackCards.Count); i++)
        {
            balancedCards.Add(attackCards[i]);
        }
        
        // Add defensive cards
        for (int i = 0; i < Mathf.Min(targetDefensiveCards, defensiveCards.Count); i++)
        {
            balancedCards.Add(defensiveCards[i]);
        }
        
        // Add utility cards
        for (int i = 0; i < Mathf.Min(targetUtilityCards, utilityCards.Count); i++)
        {
            balancedCards.Add(utilityCards[i]);
        }
        
        // If we don't have enough cards, duplicate some attack cards to fill the deck
        while (balancedCards.Count < currentDeckSize && attackCards.Count > 0)
        {
            int randomIndex = Random.Range(0, attackCards.Count);
            balancedCards.Add(attackCards[randomIndex]);
        }
        
        // Shuffle the balanced deck
        for (int i = balancedCards.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            var temp = balancedCards[i];
            balancedCards[i] = balancedCards[randomIndex];
            balancedCards[randomIndex] = temp;
        }
        
        return balancedCards;
    }

    public void InitializeDeck(List<CardSO> specificCards)
    {
        try
        {
            if (specificCards == null || specificCards.Count == 0)
            {
                Debug.LogWarning("[PlayerDeckManager] No specific cards provided to initialize deck!");
                // Even if no cards are provided, mark as initialized to prevent infinite retries
                isInitialized = true;
                return;
            }

            Debug.Log($"[PlayerDeckManager] InitializeDeck called with {specificCards.Count} cards");
            
            // Clear existing deck and hand
            currentDeck.Clear();
            currentHand.Clear();

            // Add specific cards to deck, filtering out null entries
            int validCardsAdded = 0;
            foreach (var card in specificCards)
            {
                if (card != null)
                {
                    currentDeck.Add(card);
                    validCardsAdded++;
                }
                else
                {
                    Debug.LogWarning("[PlayerDeckManager] InitializeDeck: Skipping null card in specificCards!");
                }
            }
            Debug.Log($"[PlayerDeckManager] Added {validCardsAdded} valid cards to deck. Deck count now: {currentDeck.Count}");

            // Draw initial hand
            DrawInitialHand();
            Debug.Log($"[PlayerDeckManager] After DrawInitialHand - Deck count: {currentDeck.Count}, Hand count: {currentHand.Count}");
            isInitialized = true;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[PlayerDeckManager] Error in InitializeDeck with specific cards: {e.Message}\n{e.StackTrace}");
            // Even if there's an error, mark as initialized to prevent infinite retries
            isInitialized = true;
        }
    }

    private void DrawInitialHand()
    {
        try
        {
            if (currentDeck == null || currentDeck.Count == 0)
            {
                Debug.LogWarning("[PlayerDeckManager] No cards in deck to draw from!");
                return;
            }

            Debug.Log($"[PlayerDeckManager] DrawInitialHand: Starting with {currentDeck.Count} cards in deck");
            
            // Draw a balanced initial hand with more attack cards
            var balancedHand = DrawBalancedHand();
            currentHand.Clear();
            currentHand.AddRange(balancedHand);
            
            Debug.Log($"[PlayerDeckManager] DrawInitialHand: Drew {balancedHand.Count} cards to hand. Deck now has {currentDeck.Count} cards, hand has {currentHand.Count} cards");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[PlayerDeckManager] Error in DrawInitialHand: {e.Message}\n{e.StackTrace}");
        }
    }
    
    /// <summary>
    /// Draws a balanced initial hand with more attack cards for better battle success
    /// </summary>
    private List<CardSO> DrawBalancedHand()
    {
        var balancedHand = new List<CardSO>();
        var attackCards = new List<CardSO>();
        var defensiveCards = new List<CardSO>();
        var utilityCards = new List<CardSO>();
        
        // Categorize cards in the deck
        foreach (var card in currentDeck)
        {
            if (card == null) continue;
            
            if (card.cardType == CardType.Fight && card.basePower > 0)
            {
                attackCards.Add(card);
            }
            else if (card.cardType == CardType.Fight && card.baseHealing > 0)
            {
                defensiveCards.Add(card);
            }
            else
            {
                utilityCards.Add(card);
            }
        }
        
        // Ensure we have a good mix in the starting hand: 70% attack, 20% defensive, 10% utility
        int targetAttackCards = Mathf.RoundToInt(handSize * 0.7f);
        int targetDefensiveCards = Mathf.RoundToInt(handSize * 0.2f);
        int targetUtilityCards = Mathf.RoundToInt(handSize * 0.1f);
        
        // Add attack cards first (most important for winning battles)
        for (int i = 0; i < Mathf.Min(targetAttackCards, attackCards.Count); i++)
        {
            balancedHand.Add(attackCards[i]);
            currentDeck.Remove(attackCards[i]);
        }
        
        // Add defensive cards
        for (int i = 0; i < Mathf.Min(targetDefensiveCards, defensiveCards.Count); i++)
        {
            balancedHand.Add(defensiveCards[i]);
            currentDeck.Remove(defensiveCards[i]);
        }
        
        // Add utility cards
        for (int i = 0; i < Mathf.Min(targetUtilityCards, utilityCards.Count); i++)
        {
            balancedHand.Add(utilityCards[i]);
            currentDeck.Remove(utilityCards[i]);
        }
        
        // If we don't have enough cards, fill with remaining attack cards
        while (balancedHand.Count < handSize && attackCards.Count > 0)
        {
            var remainingAttackCards = attackCards.Where(c => currentDeck.Contains(c)).ToList();
            if (remainingAttackCards.Count > 0)
            {
                var card = remainingAttackCards[0];
                balancedHand.Add(card);
                currentDeck.Remove(card);
            }
            else
            {
                break;
            }
        }
        
        // If still not enough, add any remaining cards
        while (balancedHand.Count < handSize && currentDeck.Count > 0)
        {
            balancedHand.Add(currentDeck[0]);
            currentDeck.RemoveAt(0);
        }
        
        return balancedHand;
    }

    // Option A: Progressive drawing system
    public void DrawCardsForTurn()
    {
        if (!isInitialized)
        {
            Debug.LogWarning("[PlayerDeckManager] Deck not initialized!");
            return;
        }

        int cardsToDraw = Mathf.Min(cardsPerTurn, currentDeck.Count);
        
        for (int i = 0; i < cardsToDraw; i++)
        {
            if (currentDeck.Count > 0 && currentHand.Count < handSize)
            {
                CardSO card = currentDeck[0];
                currentHand.Add(card);
                currentDeck.RemoveAt(0);
            }
        }
    }

    public List<CardSO> GetCurrentDeck()
    {
        Debug.Log($"[PlayerDeckManager] GetCurrentDeck called - IsDeckReady: {IsDeckReady}, Initialized: {isInitialized}, Deck size: {currentDeck.Count}, Hand size: {currentHand.Count}");
        
        if (!IsDeckReady)
        {
            Debug.LogWarning("[PlayerDeckManager] Deck not ready! Initialized: " + isInitialized + ", Deck size: " + currentDeck.Count + ", Hand size: " + currentHand.Count);
            return new List<CardSO>();
        }
        
        var result = new List<CardSO>(currentDeck);
        Debug.Log($"[PlayerDeckManager] GetCurrentDeck returning {result.Count} cards");
        return result;
    }
    
    /// <summary>
    /// Get all cards (both deck and hand) for display purposes
    /// </summary>
    public List<CardSO> GetAllCards()
    {
        var allCards = new List<CardSO>();
        
        // Add deck cards, filtering out null entries
        if (currentDeck != null)
        {
            foreach (var card in currentDeck)
            {
                if (card != null)
                {
                    allCards.Add(card);
                }
                else
                {
                    Debug.LogWarning("[PlayerDeckManager] GetAllCards: Found null card in currentDeck!");
                }
            }
        }
        
        // Add hand cards, filtering out null entries
        if (currentHand != null)
        {
            foreach (var card in currentHand)
            {
                if (card != null)
                {
                    allCards.Add(card);
                }
                else
                {
                    Debug.LogWarning("[PlayerDeckManager] GetAllCards: Found null card in currentHand!");
                }
            }
        }
        
        Debug.Log($"[PlayerDeckManager] GetAllCards returning {allCards.Count} valid cards (deck: {currentDeck?.Count ?? 0}, hand: {currentHand?.Count ?? 0})");
        return allCards;
    }

    public List<CardSO> GetCurrentHand()
    {
        try
        {
            if (!IsDeckReady)
            {
                Debug.LogWarning("[PlayerDeckManager] Deck not ready! Initialized: " + isInitialized + ", Deck size: " + currentDeck.Count + ", Hand size: " + currentHand.Count);
                return new List<CardSO>();
            }
            return new List<CardSO>(currentHand);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[PlayerDeckManager] Error in GetCurrentHand: {e.Message}\n{e.StackTrace}");
            return new List<CardSO>();
        }
    }

    public void SetCurrentHand(List<CardSO> newHand)
    {
        if (newHand == null)
        {
            Debug.LogError("[PlayerDeckManager] Cannot set null hand!");
            return;
        }

        if (newHand.Count > handSize)
        {
            Debug.LogWarning($"[PlayerDeckManager] Hand size {newHand.Count} exceeds maximum {handSize}!");
            newHand = newHand.GetRange(0, handSize);
        }

        currentHand = new List<CardSO>(newHand);
    }

    public bool AddRandomCardToHand()
    {
        if (!isInitialized)
        {
            Debug.LogWarning("[PlayerDeckManager] Deck not initialized!");
            return false;
        }

        if (currentDeck.Count == 0)
        {
            return false;
        }

        if (currentHand.Count >= handSize)
        {
            return false;
        }

        // Get a random card from the deck
        int randomIndex = Random.Range(0, currentDeck.Count);
        CardSO card = currentDeck[randomIndex];
        
        // Add to hand and remove from deck
        currentHand.Add(card);
        currentDeck.RemoveAt(randomIndex);
        
        return true;
    }

    /// <summary>
    /// Move a specific card from deck to hand
    /// </summary>
    /// <param name="card">The card to move</param>
    /// <returns>True if successful, false if hand is full or card not found</returns>
    public bool MoveCardFromDeckToHand(CardSO card)
    {
        if (!isInitialized)
        {
            Debug.LogWarning("[PlayerDeckManager] Deck not initialized!");
            return false;
        }

        if (card == null)
        {
            Debug.LogError("[PlayerDeckManager] Cannot move null card!");
            return false;
        }

        if (currentHand.Count >= handSize)
        {
            Debug.LogWarning($"[PlayerDeckManager] Cannot move card - hand is full! Current: {currentHand.Count}, Max: {handSize}");
            return false;
        }

        // Find the card in the deck
        int cardIndex = currentDeck.IndexOf(card);
        if (cardIndex == -1)
        {
            Debug.LogWarning($"[PlayerDeckManager] Card {card.cardName} not found in deck!");
            return false;
        }

        // Remove from deck and add to hand
        currentDeck.RemoveAt(cardIndex);
        currentHand.Add(card);
        
        return true;
    }

    /// <summary>
    /// Move a card from hand to deck
    /// </summary>
    /// <param name="card">The card to move</param>
    /// <returns>True if successful, false if card not found in hand</returns>
    public bool MoveCardFromHandToDeck(CardSO card)
    {
        if (!isInitialized)
        {
            Debug.LogWarning("[PlayerDeckManager] Deck not initialized!");
            return false;
        }

        if (card == null)
        {
            Debug.LogError("[PlayerDeckManager] Cannot move null card!");
            return false;
        }

        if (currentHand.Remove(card))
        {
            currentDeck.Add(card);
            return true;
        }
        else
        {
            Debug.LogWarning($"[PlayerDeckManager] Card {card.cardName} not found in hand!");
            return false;
        }
    }

    /// <summary>
    /// Move a card from hand to deck at a specific position
    /// </summary>
    /// <param name="card">The card to move</param>
    /// <param name="insertIndex">The position to insert the card in the deck</param>
    /// <returns>True if successful, false if card not found in hand</returns>
    public bool MoveCardFromHandToDeckAtPosition(CardSO card, int insertIndex)
    {
        if (!isInitialized)
        {
            Debug.LogWarning("[PlayerDeckManager] Deck not initialized!");
            return false;
        }

        if (card == null)
        {
            Debug.LogError("[PlayerDeckManager] Cannot move null card!");
            return false;
        }

        if (insertIndex < 0 || insertIndex > currentDeck.Count)
        {
            Debug.LogError($"[PlayerDeckManager] Invalid insert index: {insertIndex}. Deck size: {currentDeck.Count}");
            return false;
        }

        if (currentHand.Remove(card))
        {
            currentDeck.Insert(insertIndex, card);
            return true;
        }
        else
        {
            Debug.LogWarning($"[PlayerDeckManager] Card {card.cardName} not found in hand!");
            return false;
        }
    }

    public void RemoveCardFromDeck(CardSO card)
    {
        if (!isInitialized)
        {
            Debug.LogWarning("[PlayerDeckManager] Deck not initialized!");
            return;
        }

        if (card == null)
        {
            Debug.LogError("[PlayerDeckManager] Cannot remove null card!");
            return;
        }

        if (!currentDeck.Remove(card))
        {
            Debug.LogWarning($"[PlayerDeckManager] Card {card.cardName} not found in deck!");
        }
    }

    public void ShuffleDeck()
    {
        if (!isInitialized)
        {
            Debug.LogWarning("[PlayerDeckManager] Deck not initialized!");
            return;
        }

        for (int i = currentDeck.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            CardSO temp = currentDeck[i];
            currentDeck[i] = currentDeck[randomIndex];
            currentDeck[randomIndex] = temp;
        }
    }

    /// <summary>
    /// Move a card from deck to hand at a specific position
    /// </summary>
    /// <param name="card">The card to move</param>
    /// <param name="insertIndex">The position to insert the card in the hand</param>
    /// <returns>True if successful, false if hand is full or card not found</returns>
    public bool MoveCardFromDeckToHandAtPosition(CardSO card, int insertIndex)
    {
        if (!isInitialized)
        {
            Debug.LogWarning("[PlayerDeckManager] Deck not initialized!");
            return false;
        }

        if (card == null)
        {
            Debug.LogError("[PlayerDeckManager] Cannot move null card!");
            return false;
        }

        if (insertIndex < 0 || insertIndex > currentHand.Count)
        {
            Debug.LogError($"[PlayerDeckManager] Invalid insert index: {insertIndex}. Hand size: {currentHand.Count}");
            return false;
        }

        if (currentHand.Count >= handSize)
        {
            Debug.LogWarning($"[PlayerDeckManager] Cannot move card - hand is full! Current: {currentHand.Count}, Max: {handSize}");
            return false;
        }

        // Find the card in the deck
        int cardIndex = currentDeck.IndexOf(card);
        if (cardIndex == -1)
        {
            Debug.LogWarning($"[PlayerDeckManager] Card {card.cardName} not found in deck!");
            return false;
        }

        // Remove from deck and add to hand at specific position
        currentDeck.RemoveAt(cardIndex);
        currentHand.Insert(insertIndex, card);
        
        return true;
    }

    // Option A: Get deck statistics for balance testing
    public (int deckCount, int handCount, int availableCount) GetDeckStatistics()
    {
        return (currentDeck.Count, currentHand.Count, allAvailableCards.Count);
    }

    // Option A: Set deck size for progression
    public void SetDeckSize(int newSize)
    {
        currentDeckSize = Mathf.Max(10, newSize); // Minimum 10 cards
    }

    /// <summary>
    /// Mark a game as completed and potentially increase deck size
    /// </summary>
    public void MarkGameCompleted()
    {
        gamesPlayed++;
        Debug.Log($"[PlayerDeckManager] Game completed! Total games: {gamesPlayed}");
        
        // Check if we should increase deck size
        if (gamesPlayed % deckSizeIncreaseThreshold == 0)
        {
            int newDeckSize = Mathf.Min(maxDeckSize, currentDeckSize + deckSizeIncreaseAmount);
            if (newDeckSize > currentDeckSize)
            {
                currentDeckSize = newDeckSize;
                Debug.Log($"[PlayerDeckManager] Deck size increased to {currentDeckSize} after {gamesPlayed} games!");
                
                // Optionally add more cards to the current deck
                AddMoreCardsToDeck();
            }
        }
    }

    /// <summary>
    /// Add more cards to the current deck when deck size increases
    /// </summary>
    private void AddMoreCardsToDeck()
    {
        if (allAvailableCards == null || allAvailableCards.Count == 0) return;
        
        int currentCardCount = currentDeck.Count;
        int targetCardCount = currentDeckSize;
        int cardsToAdd = targetCardCount - currentCardCount;
        
        if (cardsToAdd <= 0) return;
        
        Debug.Log($"[PlayerDeckManager] Adding {cardsToAdd} more cards to deck");
        
        // Add random cards to fill the new deck size
        for (int i = 0; i < cardsToAdd; i++)
        {
            var randomCard = allAvailableCards[Random.Range(0, allAvailableCards.Count)];
            if (randomCard != null && !currentDeck.Contains(randomCard))
            {
                currentDeck.Add(randomCard);
            }
        }
        
        Debug.Log($"[PlayerDeckManager] Deck now contains {currentDeck.Count} cards");
    }

    /// <summary>
    /// Reset deck size to starting value (for new game)
    /// </summary>
    public void ResetDeckSize()
    {
        currentDeckSize = startingDeckSize;
        Debug.Log($"[PlayerDeckManager] Deck size reset to starting size: {currentDeckSize}");
    }

    // Option A: Set hand size for progression
    public void SetHandSize(int newSize)
    {
        handSize = Mathf.Max(3, Mathf.Min(6, newSize)); // Between 3 and 6
    }
    
    public void MarkStartingHandConfirmed()
    {
        hasConfirmedStartingHand = true;
    }
    
    public void ResetToNewGame()
    {
        Debug.Log("[PlayerDeckManager] Resetting to new game...");
        
        // Clear all data
        currentDeck.Clear();
        currentHand.Clear();
        hasConfirmedStartingHand = false;
        
        // Reset deck size and progression for new game
        ResetDeckSize();
        
        // Ensure we have available cards loaded
        if (allAvailableCards == null || allAvailableCards.Count == 0)
        {
            Debug.Log("[PlayerDeckManager] No available cards found, attempting to load from CardSetupManager...");
            LoadAvailableCardsFromSetup();
        }
        
        // Reinitialize with random starting cards
        InitializeStartingDeck();
        
        Debug.Log($"[PlayerDeckManager] Reset complete. Deck size: {currentDeck.Count}, Available cards: {allAvailableCards.Count}");
    }
    
    /// <summary>
    /// Load available cards from CardSetupManager if not already loaded
    /// </summary>
    private void LoadAvailableCardsFromSetup()
    {
        var cardSetupManager = FindFirstObjectByType<CardSetupManager>();
        if (cardSetupManager != null)
        {
            // Try to get cards from the setup manager
            var exampleCards = Resources.Load<ExampleCards>("ExampleCards");
            if (exampleCards != null)
            {
                // Use reflection to get all card fields
                var cardFields = typeof(ExampleCards).GetFields();
                foreach (var field in cardFields)
                {
                    if (field.FieldType == typeof(CardSO))
                    {
                        CardSO card = (CardSO)field.GetValue(exampleCards);
                        if (card != null && !allAvailableCards.Contains(card))
                        {
                            allAvailableCards.Add(card);
                            Debug.Log($"[PlayerDeckManager] Added card: {card.cardName}");
                        }
                    }
                }
            }
        }
        
        if (allAvailableCards.Count == 0)
        {
            Debug.LogWarning("[PlayerDeckManager] Still no available cards after setup attempt!");
        }
    }
    
    private void InitializeStartingDeck()
    {
        if (allAvailableCards == null || allAvailableCards.Count == 0)
        {
            Debug.LogWarning("[PlayerDeckManager] No available cards to create starting deck!");
            return;
        }
        
        Debug.Log($"[PlayerDeckManager] Creating starting deck from {allAvailableCards.Count} available cards...");
        
        // Clear existing deck
        currentDeck.Clear();
        
        // Separate cards by type for balanced distribution
        var attackCards = new List<CardSO>();
        var defendCards = new List<CardSO>();
        var otherCards = new List<CardSO>();
        
        foreach (var card in allAvailableCards)
        {
            if (card == null) continue;
            
            // Categorize cards by their type or name
            if (card.cardName.ToLower().Contains("attack") || card.cardName.ToLower().Contains("damage"))
            {
                attackCards.Add(card);
            }
            else if (card.cardName.ToLower().Contains("defend") || card.cardName.ToLower().Contains("block") || card.cardName.ToLower().Contains("shield"))
            {
                defendCards.Add(card);
            }
            else
            {
                otherCards.Add(card);
            }
        }
        
        Debug.Log($"[PlayerDeckManager] Card distribution - Attack: {attackCards.Count}, Defend: {defendCards.Count}, Other: {otherCards.Count}");
        
        // Ensure we have enough attack cards (at least 40% of deck should be attack cards)
        int minAttackCards = Mathf.Max(3, Mathf.RoundToInt(currentDeckSize * 0.4f));
        int minDefendCards = Mathf.Max(2, Mathf.RoundToInt(currentDeckSize * 0.3f));
        
        // Add attack cards first
        if (attackCards.Count > 0)
        {
            int attackCardsToAdd = Mathf.Min(minAttackCards, attackCards.Count);
            var shuffledAttack = new List<CardSO>(attackCards);
            ShuffleList(shuffledAttack);
            currentDeck.AddRange(shuffledAttack.GetRange(0, attackCardsToAdd));
            Debug.Log($"[PlayerDeckManager] Added {attackCardsToAdd} attack cards");
        }
        
        // Add defend cards
        if (defendCards.Count > 0)
        {
            int defendCardsToAdd = Mathf.Min(minDefendCards, defendCards.Count);
            var shuffledDefend = new List<CardSO>(defendCards);
            ShuffleList(shuffledDefend);
            currentDeck.AddRange(shuffledDefend.GetRange(0, defendCardsToAdd));
            Debug.Log($"[PlayerDeckManager] Added {defendCardsToAdd} defend cards");
        }
        
        // Fill remaining slots with other cards
        int remainingSlots = currentDeckSize - currentDeck.Count;
        if (remainingSlots > 0 && otherCards.Count > 0)
        {
            var shuffledOther = new List<CardSO>(otherCards);
            ShuffleList(shuffledOther);
            int otherCardsToAdd = Mathf.Min(remainingSlots, shuffledOther.Count);
            currentDeck.AddRange(shuffledOther.GetRange(0, otherCardsToAdd));
            Debug.Log($"[PlayerDeckManager] Added {otherCardsToAdd} other cards");
        }
        
        // If we still don't have enough cards, duplicate some cards to reach deck size
        while (currentDeck.Count < currentDeckSize && allAvailableCards.Count > 0)
        {
            var randomCard = allAvailableCards[Random.Range(0, allAvailableCards.Count)];
            if (randomCard != null)
            {
                currentDeck.Add(randomCard);
            }
        }
        
        // Shuffle the final deck
        ShuffleList(currentDeck);
        
        // Ensure all cards have proper images
        foreach (var card in currentDeck)
        {
            if (CardImageManager.Instance != null)
            {
                CardImageManager.Instance.AssignCardImage(card);
            }
        }
        
        Debug.Log($"[PlayerDeckManager] Starting deck created with {currentDeck.Count} cards");
    }
    
    /// <summary>
    /// Shuffle a list using Fisher-Yates algorithm
    /// </summary>
    private void ShuffleList<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            T temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
} 