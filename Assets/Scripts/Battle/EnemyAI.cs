using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public int MaxHP = 20;
    public int CurrentHP = 20;
    public int NextIntentDamage = 6;

    public void ShowIntent()
    {
        Debug.Log($"Enemy intends to deal {NextIntentDamage} damage.");
    }

    public void TakeTurn(PlayerStats player)
    {
        // Note: Damage is now handled by BattleManager at end of turn
        ShowIntent();
    }

    public void TakeDamage(int amount)
    {
        CurrentHP = Mathf.Max(0, CurrentHP - amount);
        Debug.Log($"Enemy took {amount} damage. HP: {CurrentHP}/{MaxHP}");
    }
} 