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
    [SerializeField] private int deckSize = 20;
    [SerializeField] private int handSize = 5;

    private List<CardSO> currentDeck = new List<CardSO>();
    private List<CardSO> currentHand = new List<CardSO>();
    private bool isInitialized = false;

    public List<CardSO> AllAvailableCards => allAvailableCards;
    
    public bool IsDeckReady => isInitialized && (currentDeck.Count > 0 || currentHand.Count > 0);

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
            // Start with 3 cards instead of 5
            int initialHandSize = 3;
            int cardsToDraw = Mathf.Min(initialHandSize, currentDeck.Count);
            Debug.Log($"[PlayerDeckManager] Attempting to draw {cardsToDraw} cards for initial hand.");
            
            for (int i = 0; i < cardsToDraw; i++)
            {
                if (currentDeck.Count > 0)
                {
                    CardSO card = currentDeck[0];
                    currentHand.Add(card);
                    currentDeck.RemoveAt(0);
                    Debug.Log($"[PlayerDeckManager] Drew card: {card.cardName}");
                }
            }
            Debug.Log($"[PlayerDeckManager] Drew {cardsToDraw} cards for initial hand. Current hand size: {currentHand.Count}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[PlayerDeckManager] Error in DrawInitialHand: {e.Message}\n{e.StackTrace}");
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
    /// Move a specific card from hand to deck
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

        // Find the card in the hand
        int cardIndex = currentHand.IndexOf(card);
        if (cardIndex == -1)
        {
            Debug.LogWarning($"[PlayerDeckManager] Card {card.cardName} not found in hand!");
            return false;
        }

        // Remove from hand and add to deck
        currentHand.RemoveAt(cardIndex);
        currentDeck.Add(card);
        Debug.Log($"[PlayerDeckManager] Moved {card.cardName} from hand to deck. Deck: {currentDeck.Count}, Hand: {currentHand.Count}");
        
        return true;
    }

    public void AddCardToDeck(CardSO card)
    {
        if (!isInitialized)
        {
            Debug.LogWarning("[PlayerDeckManager] Deck not initialized!");
            return;
        }

        if (card == null)
        {
            Debug.LogError("[PlayerDeckManager] Cannot add null card to deck!");
            return;
        }

        currentDeck.Add(card);
        Debug.Log($"[PlayerDeckManager] Added {card.cardName} to deck.");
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
            Debug.LogError("[PlayerDeckManager] Cannot remove null card from deck!");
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

        // Remove from deck
        currentDeck.RemoveAt(cardIndex);
        
        // Insert at specific position in hand
        insertIndex = Mathf.Clamp(insertIndex, 0, currentHand.Count);
        currentHand.Insert(insertIndex, card);
        
        Debug.Log($"[PlayerDeckManager] Moved {card.cardName} from deck to hand at position {insertIndex}. Deck: {currentDeck.Count}, Hand: {currentHand.Count}");
        
        return true;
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

        // Find the card in the hand
        int cardIndex = currentHand.IndexOf(card);
        if (cardIndex == -1)
        {
            Debug.LogWarning($"[PlayerDeckManager] Card {card.cardName} not found in hand!");
            return false;
        }

        // Remove from hand
        currentHand.RemoveAt(cardIndex);
        
        // Insert at specific position in deck
        insertIndex = Mathf.Clamp(insertIndex, 0, currentDeck.Count);
        currentDeck.Insert(insertIndex, card);
        
        Debug.Log($"[PlayerDeckManager] Moved {card.cardName} from hand to deck at position {insertIndex}. Deck: {currentDeck.Count}, Hand: {currentHand.Count}");
        
        return true;
    }
} 