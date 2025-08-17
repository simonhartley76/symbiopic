using UnityEngine;
using System;

/// <summary>
/// Manages player health across scenes, including persistence, healing, and death handling
/// </summary>
public class PlayerHealthManager : MonoBehaviour
{
    public static PlayerHealthManager Instance { get; private set; }
    
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 30;
    [SerializeField] private int postBattleHealing = 5; // Amount of healing after each battle
    
    [Header("Death Handling")]
    [SerializeField] private string deathMessage = "You died! Returning to home base...";
    [SerializeField] private float deathMessageDuration = 3f;
    
    private int currentHealth;
    private bool isDead = false;
    
    public event Action<int, int> OnHealthChanged; // currentHealth, maxHealth
    public event Action OnPlayerDied;
    public event Action OnPlayerResurrected;
    
    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public bool IsDead => isDead;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("[PlayerHealthManager] Initialized as singleton");
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        // Try to load saved health first
        LoadSavedHealth();
        
        // Initialize health if not already set
        if (currentHealth <= 0)
        {
            ResetToFullHealth();
        }
        
        Debug.Log($"[PlayerHealthManager] Player health initialized: {currentHealth}/{maxHealth}");
    }
    
    /// <summary>
    /// Load saved health from PlayerPrefs if available
    /// </summary>
    private void LoadSavedHealth()
    {
        try
        {
            // Check if there's saved health data
            if (PlayerPrefs.HasKey("Symbiopic_Save_PlayerHealth") && PlayerPrefs.HasKey("Symbiopic_Save_PlayerMaxHealth"))
            {
                int savedHealth = PlayerPrefs.GetInt("Symbiopic_Save_PlayerHealth", maxHealth);
                int savedMaxHealth = PlayerPrefs.GetInt("Symbiopic_Save_PlayerMaxHealth", maxHealth);
                
                // Only load if the saved values are valid
                if (savedHealth > 0 && savedMaxHealth > 0)
                {
                    maxHealth = savedMaxHealth;
                    currentHealth = Mathf.Min(savedHealth, savedMaxHealth);
                    Debug.Log($"[PlayerHealthManager] Loaded saved health: {currentHealth}/{maxHealth}");
                    return;
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[PlayerHealthManager] Error loading saved health: {e.Message}");
        }
        
        // If no saved data or error, use default values
        Debug.Log($"[PlayerHealthManager] Using default health values: {currentHealth}/{maxHealth}");
    }
    
    /// <summary>
    /// Set the player's current health
    /// </summary>
    public void SetHealth(int health)
    {
        int oldHealth = currentHealth;
        currentHealth = Mathf.Clamp(health, 0, maxHealth);
        
        if (currentHealth != oldHealth)
        {
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            Debug.Log($"[PlayerHealthManager] Health changed from {oldHealth} to {currentHealth}");
        }
        
        // Check for death
        if (currentHealth <= 0 && !isDead)
        {
            OnPlayerDeath();
        }
    }
    
    /// <summary>
    /// Take damage and reduce health
    /// </summary>
    public void TakeDamage(int amount)
    {
        if (isDead) return;
        
        int oldHealth = currentHealth;
        currentHealth = Mathf.Max(0, currentHealth - amount);
        
        if (currentHealth != oldHealth)
        {
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            Debug.Log($"[PlayerHealthManager] Player took {amount} damage. Health: {currentHealth}/{maxHealth}");
        }
        
        // Check for death
        if (currentHealth <= 0 && !isDead)
        {
            OnPlayerDeath();
        }
    }
    
    /// <summary>
    /// Heal the player
    /// </summary>
    public void Heal(int amount)
    {
        if (isDead) return;
        
        int oldHealth = currentHealth;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        
        if (currentHealth != oldHealth)
        {
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            Debug.Log($"[PlayerHealthManager] Player healed {amount}. Health: {currentHealth}/{maxHealth}");
        }
    }
    
    /// <summary>
    /// Apply post-battle healing
    /// </summary>
    public void ApplyPostBattleHealing()
    {
        if (isDead) return;
        
        int oldHealth = currentHealth;
        currentHealth = Mathf.Min(maxHealth, currentHealth + postBattleHealing);
        
        if (currentHealth != oldHealth)
        {
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            Debug.Log($"[PlayerHealthManager] Applied post-battle healing: +{postBattleHealing}. Health: {currentHealth}/{maxHealth}");
        }
    }
    
    /// <summary>
    /// Reset player health to maximum
    /// </summary>
    public void ResetToFullHealth()
    {
        int oldHealth = currentHealth;
        currentHealth = maxHealth;
        isDead = false;
        
        if (currentHealth != oldHealth)
        {
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            OnPlayerResurrected?.Invoke();
            Debug.Log($"[PlayerHealthManager] Health reset to full: {currentHealth}/{maxHealth}");
        }
    }
    
    /// <summary>
    /// Set maximum health (for progression)
    /// </summary>
    public void SetMaxHealth(int newMaxHealth)
    {
        maxHealth = Mathf.Max(1, newMaxHealth);
        
        // Adjust current health proportionally if it would exceed new max
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        Debug.Log($"[PlayerHealthManager] Max health set to {maxHealth}");
    }
    
    /// <summary>
    /// Handle player death
    /// </summary>
    private void OnPlayerDeath()
    {
        isDead = true;
        OnPlayerDied?.Invoke();
        Debug.Log("[PlayerHealthManager] Player has died!");
        
        // Show death message and handle scene transition
        StartCoroutine(HandleDeathSequence());
    }
    
    /// <summary>
    /// Handle the death sequence: show message, then return to home base
    /// </summary>
    private System.Collections.IEnumerator HandleDeathSequence()
    {
        // Show death message
        Debug.Log($"[PlayerHealthManager] {deathMessage}");
        
        // Try to find DeathMessageUI in the scene
        DeathMessageUI deathUI = FindFirstObjectByType<DeathMessageUI>();
        if (deathUI != null)
        {
            Debug.Log("[PlayerHealthManager] Found DeathMessageUI, showing death message...");
            deathUI.ShowDeathMessage();
            
            // Wait for the death message to complete
            yield return new WaitForSeconds(deathMessageDuration);
        }
        else
        {
            Debug.Log("[PlayerHealthManager] No DeathMessageUI found, using console message only.");
            yield return new WaitForSeconds(deathMessageDuration);
        }
        
        // Return to home base and reset health
        if (SceneController.Instance != null)
        {
            Debug.Log("[PlayerHealthManager] Returning to home base after death...");
            SceneController.Instance.GoToHomeBase();
        }
        else
        {
            Debug.LogError("[PlayerHealthManager] SceneController not found! Cannot return to home base.");
        }
    }
    
    /// <summary>
    /// Get health percentage (0.0 to 1.0)
    /// </summary>
    public float GetHealthPercentage()
    {
        return (float)currentHealth / maxHealth;
    }
    
    /// <summary>
    /// Check if player is at full health
    /// </summary>
    public bool IsAtFullHealth()
    {
        return currentHealth >= maxHealth;
    }
    
    /// <summary>
    /// Check if player is at low health (below 25%)
    /// </summary>
    public bool IsAtLowHealth()
    {
        return GetHealthPercentage() <= 0.25f;
    }
    
    /// <summary>
    /// Reset to new game state
    /// </summary>
    public void ResetToNewGame()
    {
        currentHealth = maxHealth;
        isDead = false;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        Debug.Log("[PlayerHealthManager] Reset to new game completed.");
    }
    
    /// <summary>
    /// Refresh health display and notify UI components
    /// Useful when returning to a scene to ensure UI is up to date
    /// </summary>
    public void RefreshHealthDisplay()
    {
        // Notify all listeners of current health state
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        Debug.Log($"[PlayerHealthManager] Health display refreshed: {currentHealth}/{maxHealth}");
    }
}
