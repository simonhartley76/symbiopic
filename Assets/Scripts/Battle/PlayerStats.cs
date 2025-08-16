using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHP = 30;
    
    private PlayerHealthManager healthManager;
    
    public int MaxHP => maxHP;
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
        
        // Set max health if different
        if (healthManager.MaxHealth != maxHP)
        {
            healthManager.SetMaxHealth(maxHP);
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
        
        // Update maxHP if it changed
        if (maxHP != maxHealth)
        {
            maxHP = maxHealth;
        }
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