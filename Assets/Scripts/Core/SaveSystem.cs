using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages saving and loading game progress.
/// </summary>
public class SaveSystem {
    private const string SAVE_KEY_PREFIX = "Symbiopic_Save_";
    private const string CURRENT_CHAPTER_KEY = "CurrentChapter";
    private const string PLAYER_ENERGY_KEY = "PlayerEnergy";
    private const string PLAYER_HEALTH_KEY = "PlayerHealth";
    private const string PLAYER_MAX_HEALTH_KEY = "PlayerMaxHealth";
    private const string DECK_COUNT_KEY = "DeckCount";
    private const string CARD_PREFIX = "Card_";
    
    public static void SaveProgress()
    {
        // Save current chapter
        if (GameManager.Instance != null)
        {
            PlayerPrefs.SetInt(SAVE_KEY_PREFIX + CURRENT_CHAPTER_KEY, GameManager.Instance.currentChapter);
        }
        
        // Save player energy
        if (EnergyManager.Instance != null)
        {
            int energy = EnergyManager.Instance.CurrentEnergy;
            PlayerPrefs.SetInt(SAVE_KEY_PREFIX + PLAYER_ENERGY_KEY, energy);
            Debug.Log($"[SaveSystem] Saved energy: {energy}");
        }
        
        // Save player health
        if (PlayerHealthManager.Instance != null)
        {
            PlayerPrefs.SetInt(SAVE_KEY_PREFIX + PLAYER_HEALTH_KEY, PlayerHealthManager.Instance.CurrentHealth);
            PlayerPrefs.SetInt(SAVE_KEY_PREFIX + PLAYER_MAX_HEALTH_KEY, PlayerHealthManager.Instance.MaxHealth);
        }
        
        // Save deck
        if (PlayerDeckManager.Instance != null)
        {
            var deck = PlayerDeckManager.Instance.GetCurrentDeck();
            PlayerPrefs.SetInt(SAVE_KEY_PREFIX + DECK_COUNT_KEY, deck.Count);
            
            for (int i = 0; i < deck.Count; i++)
            {
                if (deck[i] != null)
                {
                    // Save card ID or other unique identifier
                    PlayerPrefs.SetString(SAVE_KEY_PREFIX + CARD_PREFIX + i, deck[i].cardName);
                }
            }
        }
        
        // Save all changes
        PlayerPrefs.Save();
        Debug.Log("Game progress saved successfully!");
    }
    
    public static void LoadProgress()
    {
        Debug.Log("[SaveSystem] Loading progress...");
        
        // Load current chapter
        if (GameManager.Instance != null)
        {
            int chapter = PlayerPrefs.GetInt(SAVE_KEY_PREFIX + CURRENT_CHAPTER_KEY, 1);
            GameManager.Instance.StartChapter(chapter);
            Debug.Log($"[SaveSystem] Loaded chapter: {chapter}");
        }
        else
        {
            Debug.LogWarning("[SaveSystem] GameManager not ready, will load chapter later");
        }
        
        // Load player energy
        if (EnergyManager.Instance != null)
        {
            int energy = PlayerPrefs.GetInt(SAVE_KEY_PREFIX + PLAYER_ENERGY_KEY, EnergyManager.Instance.MaxEnergy);
            Debug.Log($"[SaveSystem] Loading energy: {energy} (default: {EnergyManager.Instance.MaxEnergy})");
            // Set the energy directly to the saved value instead of resetting to max first
            EnergyManager.Instance.SetEnergy(energy);
        }
        else
        {
            Debug.LogWarning("[SaveSystem] EnergyManager not ready, will load energy later");
        }
        
        // Load player health
        if (PlayerHealthManager.Instance != null)
        {
            int health = PlayerPrefs.GetInt(SAVE_KEY_PREFIX + PLAYER_HEALTH_KEY, 30);
            int maxHealth = PlayerPrefs.GetInt(SAVE_KEY_PREFIX + PLAYER_MAX_HEALTH_KEY, 30);
            
            PlayerHealthManager.Instance.SetMaxHealth(maxHealth);
            PlayerHealthManager.Instance.SetHealth(health);
            Debug.Log($"[SaveSystem] Loaded health: {health}/{maxHealth}");
        }
        else
        {
            Debug.LogWarning("[SaveSystem] PlayerHealthManager not ready, will load health later");
        }
        
        // Load deck - be more defensive here
        if (PlayerDeckManager.Instance != null)
        {
            int deckCount = PlayerPrefs.GetInt(SAVE_KEY_PREFIX + DECK_COUNT_KEY, 0);
            Debug.Log($"[SaveSystem] Loading deck with {deckCount} cards");
            
            if (deckCount > 0)
            {
                List<CardSO> loadedDeck = new List<CardSO>();
                
                for (int i = 0; i < deckCount; i++)
                {
                    string cardId = PlayerPrefs.GetString(SAVE_KEY_PREFIX + CARD_PREFIX + i, "");
                    if (!string.IsNullOrEmpty(cardId))
                    {
                        // TODO: Load card data from resources or card database
                        // For now, we'll just create a placeholder
                        CardSO card = ScriptableObject.CreateInstance<CardSO>();
                        card.cardName = cardId;
                        loadedDeck.Add(card);
                    }
                }
                
                PlayerDeckManager.Instance.InitializeDeck(loadedDeck);
                Debug.Log($"[SaveSystem] Successfully loaded {loadedDeck.Count} cards into deck");
            }
            else
            {
                Debug.Log("[SaveSystem] No saved deck found, will use default deck");
            }
        }
        else
        {
            Debug.LogWarning("[SaveSystem] PlayerDeckManager not ready, will load deck later");
        }
        
        Debug.Log("[SaveSystem] Game progress loaded successfully!");
    }
    
    public static void ClearSaveData()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("Save data cleared!");
    }
    
    /// <summary>
    /// Check if there's any saved progress available
    /// </summary>
    public static bool HasSavedProgress()
    {
        return PlayerPrefs.HasKey(SAVE_KEY_PREFIX + CURRENT_CHAPTER_KEY);
    }
    
    /// <summary>
    /// Check if the game is in a valid state for loading saved progress
    /// </summary>
    public static bool IsGameStateValidForLoading()
    {
        return PlayerDeckManager.Instance != null && 
               EnergyManager.Instance != null && 
               PlayerHealthManager.Instance != null && 
               GameManager.Instance != null;
    }
    
    /// <summary>
    /// Get the saved chapter number without loading the full progress
    /// </summary>
    public static int GetSavedChapter()
    {
        return PlayerPrefs.GetInt(SAVE_KEY_PREFIX + CURRENT_CHAPTER_KEY, 1);
    }
    
    /// <summary>
    /// Load saved progress when managers are ready (called from scene after initialization)
    /// </summary>
    public static void LoadProgressWhenReady()
    {
        Debug.Log("[SaveSystem] Loading progress when managers are ready...");
        
        // Load current chapter
        if (GameManager.Instance != null)
        {
            int chapter = PlayerPrefs.GetInt(SAVE_KEY_PREFIX + CURRENT_CHAPTER_KEY, 1);
            GameManager.Instance.StartChapter(chapter);
            Debug.Log($"[SaveSystem] Loaded chapter: {chapter}");
        }
        else
        {
            Debug.LogError("[SaveSystem] GameManager still not ready!");
            return;
        }
        
        // Load player energy
        if (EnergyManager.Instance != null)
        {
            int energy = PlayerPrefs.GetInt(SAVE_KEY_PREFIX + PLAYER_ENERGY_KEY, EnergyManager.Instance.MaxEnergy);
            Debug.Log($"[SaveSystem] Loading energy: {energy} (default: {EnergyManager.Instance.MaxEnergy})");
            EnergyManager.Instance.SetEnergy(energy);
        }
        else
        {
            Debug.LogError("[SaveSystem] EnergyManager still not ready!");
            return;
        }
        
        // Load player health
        if (PlayerHealthManager.Instance != null)
        {
            int health = PlayerPrefs.GetInt(SAVE_KEY_PREFIX + PLAYER_HEALTH_KEY, 30);
            int maxHealth = PlayerPrefs.GetInt(SAVE_KEY_PREFIX + PLAYER_MAX_HEALTH_KEY, 30);
            
            PlayerHealthManager.Instance.SetMaxHealth(maxHealth);
            PlayerHealthManager.Instance.SetHealth(health);
            Debug.Log($"[SaveSystem] Loaded health: {health}/{maxHealth}");
        }
        else
        {
            Debug.LogError("[SaveSystem] PlayerHealthManager still not ready!");
            return;
        }
        
        // Load deck
        if (PlayerDeckManager.Instance != null)
        {
            int deckCount = PlayerPrefs.GetInt(SAVE_KEY_PREFIX + DECK_COUNT_KEY, 0);
            Debug.Log($"[SaveSystem] Loading deck with {deckCount} cards");
            
            if (deckCount > 0)
            {
                List<CardSO> loadedDeck = new List<CardSO>();
                
                for (int i = 0; i < deckCount; i++)
                {
                    string cardId = PlayerPrefs.GetString(SAVE_KEY_PREFIX + CARD_PREFIX + i, "");
                    if (!string.IsNullOrEmpty(cardId))
                    {
                        // TODO: Load card data from resources or card database
                        // For now, we'll just create a placeholder
                        CardSO card = ScriptableObject.CreateInstance<CardSO>();
                        card.cardName = cardId;
                        loadedDeck.Add(card);
                    }
                }
                
                PlayerDeckManager.Instance.InitializeDeck(loadedDeck);
                Debug.Log($"[SaveSystem] Successfully loaded {loadedDeck.Count} cards into deck");
            }
            else
            {
                Debug.Log("[SaveSystem] No saved deck found, will use default deck");
            }
        }
        else
        {
            Debug.LogError("[SaveSystem] PlayerDeckManager still not ready!");
            return;
        }
        
        Debug.Log("[SaveSystem] Game progress loaded successfully when managers were ready!");
    }
}
