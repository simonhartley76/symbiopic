using UnityEngine;
using System;

public class EnergyManager : MonoBehaviour
{
    public static EnergyManager Instance { get; private set; }
    
    [SerializeField] private int currentEnergy = 100;
    [SerializeField] private int maxEnergy = 100;
    [SerializeField] private int energyPerTurn = 3;
    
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
        CurrentEnergy = maxEnergy;
    }
    
    public void RegenerateEnergy()
    {
        AddEnergy(energyPerTurn);
    }
    
    public float GetEnergyPercentage()
    {
        return (float)CurrentEnergy / maxEnergy;
    }
    
    public bool HasEnoughEnergy(int amount)
    {
        return CurrentEnergy >= amount;
    }
} 