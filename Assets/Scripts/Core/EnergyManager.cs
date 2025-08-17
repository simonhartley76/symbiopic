using UnityEngine;
using System;

public class EnergyManager : MonoBehaviour
{
    public static EnergyManager Instance { get; private set; }
    
    [SerializeField] private int currentEnergy = 60; // Option A: Reduced from 100
    [SerializeField] private int maxEnergy = 60;     // Option A: Reduced from 100
    [SerializeField] private int energyPerTurn = 4;  // Option A: Increased from 3
    
    // Option A: Energy carryover system
    private int energyCarryover = 0;
    private int maxCarryover = 2;
    
    public event Action<int> OnEnergyChanged;
    public event Action OnEnergyDepleted;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Debug.Log($"[EnergyManager] Start() called. Current energy: {currentEnergy}, Max energy: {maxEnergy}");
        
        // Only initialize if there's no saved energy data
        if (PlayerPrefs.HasKey("Symbiopic_Save_PlayerEnergy"))
        {
            // Load saved energy instead of initializing
            int savedEnergy = PlayerPrefs.GetInt("Symbiopic_Save_PlayerEnergy", maxEnergy);
            SetEnergy(savedEnergy);
            Debug.Log($"[EnergyManager] Loaded saved energy: {savedEnergy}");
        }
        else
        {
            // Initialize with chapter-based energy if GameManager exists
            if (GameManager.Instance != null)
            {
                int chapterEnergy = GameBalanceUtility.GetStartingEnergy(GameManager.Instance.currentChapter);
                SetMaxEnergy(chapterEnergy);
                ResetEnergy();
                Debug.Log($"[EnergyManager] Initialized with chapter energy: {chapterEnergy}");
            }
        }
    }
    
    public int CurrentEnergy
    {
        get => currentEnergy;
        private set
        {
            if (currentEnergy != value)
            {
                currentEnergy = value;
                OnEnergyChanged?.Invoke(currentEnergy);
                
                if (currentEnergy <= 0)
                {
                    OnEnergyDepleted?.Invoke();
                }
            }
        }
    }
    
    public int MaxEnergy => maxEnergy;
    public int EnergyPerTurn => energyPerTurn;
    public int EnergyCarryover => energyCarryover;
    public int MaxCarryover => maxCarryover;
    
    public void SetEnergy(int amount)
    {
        Debug.Log($"[EnergyManager] SetEnergy called with {amount}. Current: {currentEnergy}, Max: {maxEnergy}");
        CurrentEnergy = Mathf.Clamp(amount, 0, maxEnergy);
    }
    
    public void AddEnergy(int amount)
    {
        CurrentEnergy = Mathf.Min(CurrentEnergy + amount, maxEnergy);
    }
    
    public bool UseEnergy(int amount)
    {
        if (CurrentEnergy >= amount)
        {
            CurrentEnergy -= amount;
            return true;
        }
        return false;
    }
    
    public void ResetEnergy()
    {
        Debug.Log($"[EnergyManager] ResetEnergy called. Setting energy from {currentEnergy} to {maxEnergy}");
        CurrentEnergy = maxEnergy;
        energyCarryover = 0; // Reset carryover when energy is reset
    }
    
    public void RegenerateEnergy()
    {
        AddEnergy(energyPerTurn);
    }

    // Option A: Energy regeneration between battles
    public void RegenerateEnergyBetweenBattles()
    {
        int regenAmount = Mathf.Min(20, maxEnergy - currentEnergy); // Heal 20 or to max
        AddEnergy(regenAmount);
    }
    
    // Option A: Set max energy (for chapter progression)
    public void SetMaxEnergy(int newMax)
    {
        maxEnergy = newMax;
        if (currentEnergy > maxEnergy)
        {
            currentEnergy = maxEnergy;
        }
    }
    
    // Option A: Energy carryover system for battle turns
    public void SetEnergyCarryover(int carryover)
    {
        energyCarryover = Mathf.Clamp(carryover, 0, maxCarryover);
    }
    
    public void AddEnergyCarryover(int amount)
    {
        energyCarryover = Mathf.Min(energyCarryover + amount, maxCarryover);
    }
    
    public void ClearEnergyCarryover()
    {
        energyCarryover = 0;
    }
    
    /// <summary>
    /// Refresh energy display and notify UI components
    /// Useful when returning to a scene to ensure UI is up to date
    /// </summary>
    public void RefreshEnergyDisplay()
    {
        // Notify all listeners of current energy state
        OnEnergyChanged?.Invoke(currentEnergy);
        Debug.Log($"[EnergyManager] Energy display refreshed: {currentEnergy}/{maxEnergy}");
    }
    
    public float GetEnergyPercentage()
    {
        return (float)CurrentEnergy / maxEnergy;
    }
    
    public bool HasEnoughEnergy(int amount)
    {
        return CurrentEnergy >= amount;
    }
    
    public void ResetToNewGame()
    {
        currentEnergy = maxEnergy;
        energyCarryover = 0;
        OnEnergyChanged?.Invoke(currentEnergy);
        Debug.Log("[EnergyManager] Reset to new game completed.");
    }
} 