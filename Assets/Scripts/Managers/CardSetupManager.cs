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
        // Try to load ExampleCards from Resources if not assigned
        if (exampleCards == null)
        {
            exampleCards = Resources.Load<ExampleCards>("ExampleCards");
            if (exampleCards == null)
            {
                Debug.LogError("[CardSetupManager] ExampleCards not found in Resources! Please ensure ExampleCards.asset exists in a Resources folder.");
                return;
            }
        }

        if (deckManager == null)
        {
            deckManager = PlayerDeckManager.Instance;
            if (deckManager == null)
            {
                Debug.LogError("[CardSetupManager] Failed to get PlayerDeckManager instance!");
                return;
            }
        }

        if (deckManager != null)
        {
            // Get all card fields from ExampleCards using reflection
            var cardFields = typeof(ExampleCards).GetFields();
            
            int cardsAdded = 0;
            foreach (var field in cardFields)
            {
                if (field.FieldType == typeof(CardSO))
                {
                    CardSO card = (CardSO)field.GetValue(exampleCards);
                    if (card != null)
                    {
                        // Ensure special card abilities are properly set
                        EnsureCardDataIsSet(card);
                        
                        // Add the card to the deck manager's available cards
                        deckManager.AddAvailableCard(card);
                        cardsAdded++;
                    }
                    else
                    {
                        Debug.LogWarning($"[CardSetupManager] Card field {field.Name} is null!");
                    }
                }
            }
        }
        else
        {
            Debug.LogError("[CardSetupManager] PlayerDeckManager not found!");
        }
    }

    private void Start()
    {
        Debug.Log("[CardSetupManager] Start called...");
        
        if (deckManager != null)
        {
            Debug.Log("[CardSetupManager] Initializing deck...");
            
            // Initialize the deck with the available cards
            deckManager.InitializeDeck();
            
            // Verify the deck was initialized
            var availableCards = deckManager.AllAvailableCards;
            var currentDeck = deckManager.GetCurrentDeck();
            var currentHand = deckManager.GetCurrentHand();
            
            Debug.Log($"[CardSetupManager] Deck initialization complete:");
            Debug.Log($"  - Available cards: {availableCards?.Count ?? 0}");
            Debug.Log($"  - Current deck: {currentDeck?.Count ?? 0}");
            Debug.Log($"  - Current hand: {currentHand?.Count ?? 0}");
            Debug.Log($"  - Is deck ready: {deckManager.IsDeckReady}");
        }
        else
        {
            Debug.LogError("[CardSetupManager] Cannot initialize deck - PlayerDeckManager is null!");
        }
    }
    
    /// <summary>
    /// Ensure that special card abilities are properly set
    /// </summary>
    private void EnsureCardDataIsSet(CardSO card)
    {
        if (card == null) return;
        
        // Set special abilities based on card name
        switch (card.cardName)
        {
            case "Double Attack":
                if (card.hitCount != 2)
                {
                    card.hitCount = 2;
                    Debug.Log($"[CardSetupManager] Fixed Double Attack hitCount to 2");
                }
                break;
                
            case "Energy Burst":
                if (card.energyGain != 4)
                {
                    card.energyGain = 4;
                    Debug.Log($"[CardSetupManager] Fixed Energy Burst energyGain to 4");
                }
                if (card.drawCards != 2)
                {
                    card.drawCards = 2;
                    Debug.Log($"[CardSetupManager] Fixed Energy Burst drawCards to 2");
                }
                break;
                
            case "Shield Block":
                if (card.energyGain != 2)
                {
                    card.energyGain = 2;
                    Debug.Log($"[CardSetupManager] Fixed Shield Block energyGain to 2");
                }
                break;
                
            case "Defensive Stance":
                if (card.drawCards != 1)
                {
                    card.drawCards = 1;
                    Debug.Log($"[CardSetupManager] Fixed Defensive Stance drawCards to 1");
                }
                break;
                
            case "Battle Rage":
                if (card.energyGain != 1)
                {
                    card.energyGain = 1;
                    Debug.Log($"[CardSetupManager] Fixed Battle Rage energyGain to 1");
                }
                break;
                
            case "Rapid Strike":
                if (card.hitCount != 2)
                {
                    card.hitCount = 2;
                    Debug.Log($"[CardSetupManager] Fixed Rapid Strike hitCount to 2");
                }
                break;
                
            case "Piercing Strike":
                if (card.ignoreBlock != 2)
                {
                    card.ignoreBlock = 2;
                    Debug.Log($"[CardSetupManager] Fixed Piercing Strike ignoreBlock to 2");
                }
                break;
        }
    }
    
    [ContextMenu("Test Card Loading")]
    public void TestCardLoading()
    {
        if (exampleCards == null)
        {
            Debug.LogError("[CardSetupManager] ExampleCards is null!");
            return;
        }
        
        var cardFields = typeof(ExampleCards).GetFields();
        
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
    /// Reset to new game state
    /// </summary>
    public void ResetToNewGame()
    {
        // Reset any setup state
        Debug.Log("[CardSetupManager] Reset to new game completed.");
    }
    
    /// <summary>
    /// Static method to ensure CardSetupManager exists in the scene
    /// </summary>
    public static CardSetupManager EnsureExists()
    {
        var existingManager = FindFirstObjectByType<CardSetupManager>();
        if (existingManager != null)
        {
            return existingManager;
        }
        
        GameObject managerObj = new GameObject("CardSetupManager");
        CardSetupManager newManager = managerObj.AddComponent<CardSetupManager>();
        return newManager;
    }
} 