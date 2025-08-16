using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Test script for the health system functionality
/// </summary>
public class HealthSystemTest : MonoBehaviour
{
    [Header("Test Controls")]
    [SerializeField] private Button damageButton;
    [SerializeField] private Button healButton;
    [SerializeField] private Button killButton;
    [SerializeField] private Button resetButton;
    [SerializeField] private Button testBattleVictoryButton;
    [SerializeField] private Button testBattleDefeatButton;
    
    [Header("Test Display")]
    [SerializeField] private TextMeshProUGUI healthDisplayText;
    [SerializeField] private TextMeshProUGUI testStatusText;
    
    private void Start()
    {
        SetupTestButtons();
        UpdateHealthDisplay();
    }
    
    private void SetupTestButtons()
    {
        if (damageButton != null)
        {
            damageButton.onClick.AddListener(TestDamage);
        }
        
        if (healButton != null)
        {
            healButton.onClick.AddListener(TestHeal);
        }
        
        if (killButton != null)
        {
            killButton.onClick.AddListener(TestKill);
        }
        
        if (resetButton != null)
        {
            resetButton.onClick.AddListener(TestReset);
        }
        
        if (testBattleVictoryButton != null)
        {
            testBattleVictoryButton.onClick.AddListener(TestBattleVictory);
        }
        
        if (testBattleDefeatButton != null)
        {
            testBattleDefeatButton.onClick.AddListener(TestBattleDefeat);
        }
    }
    
    private void Update()
    {
        // Update health display every frame
        UpdateHealthDisplay();
    }
    
    private void UpdateHealthDisplay()
    {
        if (healthDisplayText != null && PlayerHealthManager.Instance != null)
        {
            healthDisplayText.text = $"Health: {PlayerHealthManager.Instance.CurrentHealth}/{PlayerHealthManager.Instance.MaxHealth}";
        }
    }
    
    private void TestDamage()
    {
        if (PlayerHealthManager.Instance != null)
        {
            PlayerHealthManager.Instance.TakeDamage(5);
            ShowTestStatus("Applied 5 damage");
        }
        else
        {
            ShowTestStatus("PlayerHealthManager not found!");
        }
    }
    
    private void TestHeal()
    {
        if (PlayerHealthManager.Instance != null)
        {
            PlayerHealthManager.Instance.Heal(3);
            ShowTestStatus("Applied 3 healing");
        }
        else
        {
            ShowTestStatus("PlayerHealthManager not found!");
        }
    }
    
    private void TestKill()
    {
        if (PlayerHealthManager.Instance != null)
        {
            PlayerHealthManager.Instance.TakeDamage(999);
            ShowTestStatus("Applied fatal damage");
        }
        else
        {
            ShowTestStatus("PlayerHealthManager not found!");
        }
    }
    
    private void TestReset()
    {
        if (PlayerHealthManager.Instance != null)
        {
            PlayerHealthManager.Instance.ResetToFullHealth();
            ShowTestStatus("Health reset to full");
        }
        else
        {
            ShowTestStatus("PlayerHealthManager not found!");
        }
    }
    
    private void TestBattleVictory()
    {
        if (PlayerHealthManager.Instance != null)
        {
            PlayerHealthManager.Instance.ApplyPostBattleHealing();
            ShowTestStatus("Applied post-battle healing");
        }
        else
        {
            ShowTestStatus("PlayerHealthManager not found!");
        }
    }
    
    private void TestBattleDefeat()
    {
        if (PlayerHealthManager.Instance != null)
        {
            // Simulate battle defeat by taking heavy damage
            PlayerHealthManager.Instance.TakeDamage(PlayerHealthManager.Instance.CurrentHealth);
            ShowTestStatus("Simulated battle defeat");
        }
        else
        {
            ShowTestStatus("PlayerHealthManager not found!");
        }
    }
    
    private void ShowTestStatus(string message)
    {
        if (testStatusText != null)
        {
            testStatusText.text = $"Test: {message}";
        }
        
        Debug.Log($"[HealthSystemTest] {message}");
    }
    
    /// <summary>
    /// Test health persistence across scenes
    /// </summary>
    [ContextMenu("Test Health Persistence")]
    public void TestHealthPersistence()
    {
        if (PlayerHealthManager.Instance != null)
        {
            int currentHealth = PlayerHealthManager.Instance.CurrentHealth;
            ShowTestStatus($"Current health: {currentHealth} - This should persist across scenes");
        }
        else
        {
            ShowTestStatus("PlayerHealthManager not found!");
        }
    }
    
    /// <summary>
    /// Test save system integration
    /// </summary>
    [ContextMenu("Test Save System")]
    public void TestSaveSystem()
    {
        if (PlayerHealthManager.Instance != null)
        {
            SaveSystem.SaveProgress();
            ShowTestStatus("Game saved - Health should be preserved");
        }
        else
        {
            ShowTestStatus("PlayerHealthManager not found!");
        }
    }
    
    /// <summary>
    /// Test load system integration
    /// </summary>
    [ContextMenu("Test Load System")]
    public void TestLoadSystem()
    {
        SaveSystem.LoadProgress();
        ShowTestStatus("Game loaded - Health should be restored");
    }
}
