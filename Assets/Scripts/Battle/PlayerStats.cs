using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHP = 30;
    
    private PlayerHealthManager healthManager;
    
    public int MaxHP => healthManager != null ? healthManager.MaxHealth : maxHP;
    public int CurrentHP => healthManager != null ? healthManager.CurrentHealth : maxHP;
    
    private void Awake()
    {
        // Find or create PlayerHealthManager
        if (PlayerHealthManager.Instance == null)
        {
            GameObject healthManagerObj = new GameObject("PlayerHealthManager");
            healthManager = healthManagerObj.AddComponent<PlayerHealthManager>();
            DontDestroyOnLoad(healthManagerObj);
        }
        else
        {
            healthManager = PlayerHealthManager.Instance;
        }
        
        // Only set max health if the PlayerHealthManager doesn't have a valid max health
        if (healthManager.MaxHealth <= 0)
        {
            healthManager.SetMaxHealth(maxHP);
        }
        else
        {
            // Use the existing max health from PlayerHealthManager
            maxHP = healthManager.MaxHealth;
        }
    }
    
    private void Start()
    {
        // Subscribe to health changes
        if (healthManager != null)
        {
            healthManager.OnHealthChanged += OnHealthChanged;
        }
        
        Debug.Log($"[PlayerStats] Initialized with health: {CurrentHP}/{MaxHP}");
    }
    
    private void OnDestroy()
    {
        // Unsubscribe from events
        if (healthManager != null)
        {
            healthManager.OnHealthChanged -= OnHealthChanged;
        }
    }
    
    public void TakeDamage(int amount)
    {
        if (healthManager != null)
        {
            healthManager.TakeDamage(amount);
        }
        else
        {
            Debug.LogWarning("[PlayerStats] PlayerHealthManager not found!");
        }
    }

    public void Heal(int amount)
    {
        if (healthManager != null)
        {
            healthManager.Heal(amount);
        }
        else
        {
            Debug.LogWarning("[PlayerStats] PlayerHealthManager not found!");
        }
    }
    
    /// <summary>
    /// Called when health changes in the PlayerHealthManager
    /// </summary>
    private void OnHealthChanged(int currentHealth, int maxHealth)
    {
        Debug.Log($"[PlayerStats] Health updated: {currentHealth}/{maxHealth}");
        
        // Update maxHP to match the PlayerHealthManager
        maxHP = maxHealth;
    }
    
    /// <summary>
    /// Reset health to maximum (for new game or respawn)
    /// </summary>
    public void ResetHealth()
    {
        if (healthManager != null)
        {
            healthManager.ResetToFullHealth();
        }
    }
    
    /// <summary>
    /// Set maximum health
    /// </summary>
    public void SetMaxHealth(int newMaxHP)
    {
        maxHP = newMaxHP;
        if (healthManager != null)
        {
            healthManager.SetMaxHealth(newMaxHP);
        }
    }
} 