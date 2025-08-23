using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public int MaxHP = 20;
    public int CurrentHP = 20;
    public int NextIntentDamage = 6;
    
    [Header("Block System")]
    public int currentBlock = 0; // Current block amount
    public int maxBlock = 10; // Maximum block amount
    
    // Public property to access current block
    public int CurrentBlock => currentBlock;
    
    public void ShowIntent()
    {
        string intentText = $"Enemy intends to deal {NextIntentDamage} damage.";
        if (currentBlock > 0)
        {
            intentText += $" Has {currentBlock} block.";
        }
        Debug.Log(intentText);
    }

    public void TakeTurn(PlayerStats player)
    {
        // Note: Damage is now handled by BattleManager at end of turn
        ShowIntent();
    }

    public void TakeDamage(int amount, int ignoreBlock = 0)
    {
        int actualDamage = amount;
        
        // Handle block ignore
        if (ignoreBlock > 0 && currentBlock > 0)
        {
            int ignoredBlock = Mathf.Min(ignoreBlock, currentBlock);
            currentBlock -= ignoredBlock;
            Debug.Log($"Enemy ignored {ignoredBlock} block due to card effect. Remaining block: {currentBlock}");
        }
        
        // Apply remaining block to damage
        if (currentBlock > 0)
        {
            int blockedDamage = Mathf.Min(currentBlock, actualDamage);
            currentBlock -= blockedDamage;
            actualDamage -= blockedDamage;
            Debug.Log($"Enemy blocked {blockedDamage} damage. Remaining block: {currentBlock}");
        }
        
        // Apply remaining damage
        if (actualDamage > 0)
        {
            CurrentHP = Mathf.Max(0, CurrentHP - actualDamage);
            Debug.Log($"Enemy took {actualDamage} damage. HP: {CurrentHP}/{MaxHP}");
        }
        else
        {
            Debug.Log("Enemy blocked all damage!");
        }
    }
    
    /// <summary>
    /// Add block to the enemy
    /// </summary>
    public void AddBlock(int amount)
    {
        currentBlock = Mathf.Min(maxBlock, currentBlock + amount);
        Debug.Log($"Enemy gained {amount} block. Total block: {currentBlock}");
    }
    
    /// <summary>
    /// Remove all block at the start of enemy turn
    /// </summary>
    public void ClearBlock()
    {
        if (currentBlock > 0)
        {
            Debug.Log($"Enemy lost {currentBlock} block at start of turn");
            currentBlock = 0;
        }
    }
} 