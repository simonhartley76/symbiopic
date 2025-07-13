using UnityEngine;
using Cards;

[CreateAssetMenu(fileName = "New Card", menuName = "Cards/Card")]
public class CardSO : ScriptableObject
{
    [Header("Basic Info")]
    public string cardName;
    public Sprite icon;
    [TextArea(3, 5)]
    public string description;
    public CardType cardType;
    public Rarity rarity;
    
    [Header("Card Stats")]
    public int energyCost;
    public int basePower;
    public int baseHealing;
    public bool isConsumable;
    public bool canBeModified = true;
    
    [Header("Card Effects")]
    public int healingAmount;
    public int energyGain;
    public int damageAmount;
    
    [Header("Visual Effects")]
    public GameObject cardEffectPrefab;
    public AudioClip cardSound;
} 