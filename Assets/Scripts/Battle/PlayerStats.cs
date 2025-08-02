using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int MaxHP = 30;
    public int CurrentHP = 30;

    public void TakeDamage(int amount)
    {
        CurrentHP = Mathf.Max(0, CurrentHP - amount);
        Debug.Log($"Player took {amount} damage. HP: {CurrentHP}/{MaxHP}");
    }

    public void Heal(int amount)
    {
        CurrentHP = Mathf.Min(MaxHP, CurrentHP + amount);
        Debug.Log($"Player healed {amount}. HP: {CurrentHP}/{MaxHP}");
    }
} 