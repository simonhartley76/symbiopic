using UnityEngine;
using System.Collections.Generic;
using Cards;

[DefaultExecutionOrder(-200)] // Run before CardSetupManager

public class PlayerDeckManager : MonoBehaviour
{
    private static PlayerDeckManager instance;
    public static PlayerDeckManager Instance => instance;

    [Header("Deck Settings")]
    [SerializeField] private List<CardSO> allAvailableCards = new List<CardSO>();
    [SerializeField] private int deckSize = 15; // Option A: Reduced from 20
    [SerializeField] private int handSize = 4;  // Option A: Reduced from 5
    
    // Option A: Progressive drawing system
    [SerializeField] private int cardsPerTurn = 2; // Draw 2 new cards per turn instead of full hand

    [Header("Starting Hand Management")]
    [SerializeField] private bool hasConfirmedStartingHand = false;

    private List<CardSO> currentDeck = new List<CardSO>();
    private List<CardSO> currentHand = new List<CardSO>();
    private bool isInitialized = false;

    public List<CardSO> AllAvailableCards => allAvailableCards;
    public int DeckSize => deckSize;
    public int HandSize => handSize;
    public int CardsPerTurn => cardsPerTurn;
    
    public bool IsDeckReady => isInitialized && (currentDeck.Count > 0 || currentHand.Count > 0);
    public bool HasConfirmedStartingHand => hasConfirmedStartingHand;

    private void Awake()
    {
        try
        {
            Debug.Log("[PlayerDeckManager] Awake called.");
            
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
                Debug.Log("[PlayerDeckManager] Initialized as singleton.");
                
                // Initialize with empty collections
                currentDeck = new List<CardSO>();
                currentHand = new List<CardSO>();
                Debug.Log("[PlayerDeckManager] Collections initialized.");
            }
            else
            {
                Debug.Log("[PlayerDeckManager] Instance already exists, destroying duplicate.");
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
            Debug.Log($"[PlayerDeckManager] Added card to available cards: {card.cardName}");
        }
        else
        {
            Debug.Log($"[PlayerDeckManager] Card {card.cardName} already in available cards.");
        }
    }

    public void AddAvailableCards(List<CardSO> cards)
    {
        if (cards == null)
        {
            Debug.LogError("[PlayerDeckManager] Cannot add null card list!");
            return;
        }

        Debug.Log($"[PlayerDeckManager] Adding {cards.Count} cards to available cards.");
        foreach (var card in cards)
        {
            AddAvailableCard(card);
        }
    }

    public void InitializeDeck()
    {
        try
        {
            Debug.Log("[PlayerDeckManager] Initializing deck...");
            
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
            Debug.Log("[PlayerDeckManager] Cleared existing deck and hand.");

            // Add cards to deck
            int cardsToAdd = Mathf.Min(deckSize, allAvailableCards.Count);
            Debug.Log($"[PlayerDeckManager] Adding {cardsToAdd} cards to deck from {allAvailableCards.Count} available cards.");
            
            for (int i = 0; i < cardsToAdd; i++)
            {
                if (allAvailableCards[i] != null)
                {
                    currentDeck.Add(allAvailableCards[i]);
                    Debug.Log($"[PlayerDeckManager] Added card to deck: {allAvailableCards[i].cardName}");
                }
                else
                {
                    Debug.LogWarning($"[PlayerDeckManager] Null card found at index {i} in allAvailableCards!");
                }
            }
            Debug.Log($"[PlayerDeckManager] Added {cardsToAdd} cards to deck.");

            // Draw initial hand
            DrawInitialHand();
            isInitialized = true;
            Debug.Log("[PlayerDeckManager] Deck initialization completed successfully.");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[PlayerDeckManager] Error in InitializeDeck: {e.Message}\n{e.StackTrace}");
            // Even if there's an error, mark as initialized to prevent infinite retries
            isInitialized = true;
        }
    }

    public void InitializeDeck(List<CardSO> specificCards)
    {
        try
        {
            Debug.Log("[PlayerDeckManager] Initializing deck with specific cards...");
            
            if (specificCards == null || specificCards.Count == 0)
            {
                Debug.LogWarning("[PlayerDeckManager] No specific cards provided to initialize deck!");
                // Even if no cards are provided, mark as initialized to prevent infinite retries
                isInitialized = true;
                return;
            }

            // Clear existing deck and hand
            currentDeck.Clear();
            currentHand.Clear();
            Debug.Log("[PlayerDeckManager] Cleared existing deck and hand.");

            // Add specific cards to deck
            currentDeck.AddRange(specificCards);
            Debug.Log($"[PlayerDeckManager] Added {specificCards.Count} specific cards to deck.");

            // Draw initial hand
            DrawInitialHand();
            isInitialized = true;
            Debug.Log("[PlayerDeckManager] Deck initialization with specific cards completed successfully.");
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
            Debug.Log("[PlayerDeckManager] Drawing initial hand...");
            // Option A: Start with NO cards - player must choose their starting hand
            int initialHandSize = 0; // Player must drag cards to hand
            Debug.Log($"[PlayerDeckManager] Starting with {initialHandSize} cards - player must choose starting hand.");
            
            // Don't draw any cards automatically - let the player choose
            currentHand.Clear();
            Debug.Log($"[PlayerDeckManager] Initial hand is empty - player must select cards.");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[PlayerDeckManager] Error in DrawInitialHand: {e.Message}\n{e.StackTrace}");
        }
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
        Debug.Log($"[PlayerDeckManager] Drawing {cardsToDraw} cards for turn (progressive system).");
        
        for (int i = 0; i < cardsToDraw; i++)
        {
            if (currentDeck.Count > 0 && currentHand.Count < handSize)
            {
                CardSO card = currentDeck[0];
                currentHand.Add(card);
                currentDeck.RemoveAt(0);
                Debug.Log($"[PlayerDeckManager] Drew card for turn: {card.cardName}");
            }
        }
    }

    public List<CardSO> GetCurrentDeck()
    {
        if (!IsDeckReady)
        {
            Debug.LogWarning("[PlayerDeckManager] Deck not ready! Initialized: " + isInitialized + ", Deck size: " + currentDeck.Count + ", Hand size: " + currentHand.Count);
            return new List<CardSO>();
        }
        return new List<CardSO>(currentDeck);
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
            Debug.Log($"[PlayerDeckManager] Getting current hand. Size: {currentHand.Count}");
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
        Debug.Log($"[PlayerDeckManager] Hand set to {currentHand.Count} cards.");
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
            Debug.Log("[PlayerDeckManager] Cannot draw card - deck is empty!");
            return false;
        }

        if (currentHand.Count >= handSize)
        {
            Debug.Log($"[PlayerDeckManager] Cannot draw card - hand is full! Current: {currentHand.Count}, Max: {handSize}");
            return false;
        }

        // Get a random card from the deck
        int randomIndex = Random.Range(0, currentDeck.Count);
        CardSO card = currentDeck[randomIndex];
        
        // Add to hand and remove from deck
        currentHand.Add(card);
        currentDeck.RemoveAt(randomIndex);
        Debug.Log($"[PlayerDeckManager] Added {card.cardName} to hand. New hand size: {currentHand.Count}");
        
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
            Debug.Log($"[PlayerDeckManager] Cannot move card - hand is full! Current: {currentHand.Count}, Max: {handSize}");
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
        Debug.Log($"[PlayerDeckManager] Moved {card.cardName} from deck to hand. Deck: {currentDeck.Count}, Hand: {currentHand.Count}");
        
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
            Debug.Log($"[PlayerDeckManager] Moved {card.cardName} from hand to deck. Deck: {currentDeck.Count}, Hand: {currentHand.Count}");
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
            Debug.Log($"[PlayerDeckManager] Moved {card.cardName} from hand to deck at position {insertIndex}. Deck: {currentDeck.Count}, Hand: {currentHand.Count}");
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

        if (currentDeck.Remove(card))
        {
            Debug.Log($"[PlayerDeckManager] Removed {card.cardName} from deck.");
        }
        else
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
        Debug.Log("[PlayerDeckManager] Deck shuffled.");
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
            Debug.Log($"[PlayerDeckManager] Cannot move card - hand is full! Current: {currentHand.Count}, Max: {handSize}");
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
        Debug.Log($"[PlayerDeckManager] Moved {card.cardName} from deck to hand at position {insertIndex}. Deck: {currentDeck.Count}, Hand: {currentHand.Count}");
        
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
        deckSize = Mathf.Max(10, newSize); // Minimum 10 cards
        Debug.Log($"[PlayerDeckManager] Deck size set to {deckSize}");
    }

    // Option A: Set hand size for progression
    public void SetHandSize(int newSize)
    {
        handSize = Mathf.Max(3, Mathf.Min(6, newSize)); // Between 3 and 6
        Debug.Log($"[PlayerDeckManager] Hand size set to {handSize}");
    }
    
    public void MarkStartingHandConfirmed()
    {
        hasConfirmedStartingHand = true;
        Debug.Log("[PlayerDeckManager] Starting hand marked as confirmed.");
    }
    
    public void ResetToNewGame()
    {
        // Clear all data
        currentDeck.Clear();
        currentHand.Clear();
        hasConfirmedStartingHand = false;
        
        // Reinitialize with random starting cards
        InitializeStartingDeck();
        
        Debug.Log("[PlayerDeckManager] Reset to new game completed.");
    }
    
    private void InitializeStartingDeck()
    {
        if (allAvailableCards == null || allAvailableCards.Count == 0)
        {
            Debug.LogWarning("[PlayerDeckManager] No available cards to create starting deck!");
            return;
        }
        
        // Create a random starting deck
        List<CardSO> shuffledCards = new List<CardSO>(allAvailableCards);
        
        // Shuffle the cards
        for (int i = shuffledCards.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            CardSO temp = shuffledCards[i];
            shuffledCards[i] = shuffledCards[randomIndex];
            shuffledCards[randomIndex] = temp;
        }
        
        // Take the first 'deckSize' cards
        int cardsToTake = Mathf.Min(deckSize, shuffledCards.Count);
        currentDeck = shuffledCards.GetRange(0, cardsToTake);
        
        // Ensure all cards have proper images
        foreach (var card in currentDeck)
        {
            if (CardImageManager.Instance != null)
            {
                CardImageManager.Instance.AssignCardImage(card);
            }
        }
        
        Debug.Log($"[PlayerDeckManager] Created starting deck with {currentDeck.Count} cards.");
    }
} 