using UnityEngine;
using Cards;

[DefaultExecutionOrder(-100)] // Run before other scripts

public class CardSetupManager : MonoBehaviour
{
    [Header("Card Setup")]
    [SerializeField] private ExampleCards exampleCards;
    [SerializeField] private PlayerDeckManager deckManager;

    private void Awake()
    {
        Debug.Log("[CardSetupManager] Awake called.");
        
        // Try to load ExampleCards from Resources if not assigned
        if (exampleCards == null)
        {
            Debug.Log("[CardSetupManager] ExampleCards not assigned, attempting to load from Resources...");
            exampleCards = Resources.Load<ExampleCards>("ExampleCards");
            if (exampleCards == null)
            {
                Debug.LogError("[CardSetupManager] ExampleCards not found in Resources! Please ensure ExampleCards.asset exists in a Resources folder.");
                return;
            }
            Debug.Log($"[CardSetupManager] Successfully loaded ExampleCards from Resources: {exampleCards.name}");
        }
        else
        {
            Debug.Log($"[CardSetupManager] ExampleCards found: {exampleCards.name}");
        }

        if (deckManager == null)
        {
            Debug.Log("[CardSetupManager] Attempting to get PlayerDeckManager instance...");
            deckManager = PlayerDeckManager.Instance;
            if (deckManager == null)
            {
                Debug.LogError("[CardSetupManager] Failed to get PlayerDeckManager instance!");
                return;
            }
            Debug.Log("[CardSetupManager] PlayerDeckManager instance found.");
        }

        if (deckManager != null)
        {
            Debug.Log("[CardSetupManager] Adding cards to deck manager...");
            // Get all card fields from ExampleCards using reflection
            var cardFields = typeof(ExampleCards).GetFields();
            Debug.Log($"[CardSetupManager] Found {cardFields.Length} fields in ExampleCards");
            
            int cardsAdded = 0;
            foreach (var field in cardFields)
            {
                Debug.Log($"[CardSetupManager] Checking field: {field.Name} of type {field.FieldType}");
                if (field.FieldType == typeof(CardSO))
                {
                    CardSO card = (CardSO)field.GetValue(exampleCards);
                    if (card != null)
                    {
                        // Add the card to the deck manager's available cards
                        deckManager.AddAvailableCard(card);
                        Debug.Log($"[CardSetupManager] Added card: {card.cardName}");
                        cardsAdded++;
                    }
                    else
                    {
                        Debug.LogWarning($"[CardSetupManager] Card field {field.Name} is null!");
                    }
                }
            }
            Debug.Log($"[CardSetupManager] Finished adding {cardsAdded} cards to deck manager.");
        }
        else
        {
            Debug.LogError("[CardSetupManager] PlayerDeckManager not found!");
        }
    }

    private void Start()
    {
        Debug.Log("[CardSetupManager] Start called.");
        if (deckManager != null)
        {
            Debug.Log("[CardSetupManager] Initializing deck...");
            // Initialize the deck with the available cards
            deckManager.InitializeDeck();
            Debug.Log("[CardSetupManager] Deck initialization complete.");
            
            // Verify the deck was initialized
            var availableCards = deckManager.AllAvailableCards;
            var currentDeck = deckManager.GetCurrentDeck();
            var currentHand = deckManager.GetCurrentHand();
            Debug.Log($"[CardSetupManager] After initialization - Available: {availableCards?.Count ?? 0}, Deck: {currentDeck?.Count ?? 0}, Hand: {currentHand?.Count ?? 0}");
        }
        else
        {
            Debug.LogError("[CardSetupManager] Cannot initialize deck - PlayerDeckManager is null!");
        }
    }
    
    [ContextMenu("Test Card Loading")]
    public void TestCardLoading()
    {
        Debug.Log("[CardSetupManager] Testing card loading...");
        
        if (exampleCards == null)
        {
            Debug.LogError("[CardSetupManager] ExampleCards is null!");
            return;
        }
        
        var cardFields = typeof(ExampleCards).GetFields();
        Debug.Log($"[CardSetupManager] Found {cardFields.Length} fields in ExampleCards");
        
        foreach (var field in cardFields)
        {
            if (field.FieldType == typeof(CardSO))
            {
                CardSO card = (CardSO)field.GetValue(exampleCards);
                if (card != null)
                {
                    Debug.Log($"[CardSetupManager] Field {field.Name}: {card.cardName}");
                }
                else
                {
                    Debug.LogWarning($"[CardSetupManager] Field {field.Name}: null");
                }
            }
        }
    }
    
    /// <summary>
    /// Static method to ensure CardSetupManager exists in the scene
    /// </summary>
    public static CardSetupManager EnsureExists()
    {
        var existingManager = FindFirstObjectByType<CardSetupManager>();
        if (existingManager != null)
        {
            Debug.Log("[CardSetupManager] Found existing CardSetupManager in scene.");
            return existingManager;
        }
        
        Debug.Log("[CardSetupManager] No CardSetupManager found, creating one...");
        GameObject managerObj = new GameObject("CardSetupManager");
        CardSetupManager newManager = managerObj.AddComponent<CardSetupManager>();
        Debug.Log("[CardSetupManager] Created new CardSetupManager.");
        return newManager;
    }
} 