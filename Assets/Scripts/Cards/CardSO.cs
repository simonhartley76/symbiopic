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
    public int hitCount = 1; // Number of times to hit (for multi-hit attacks)
    public int ignoreBlock = 0; // Amount of block to ignore
    public int drawCards = 0; // Number of cards to draw
    
    [Header("Visual Effects")]
    public GameObject cardEffectPrefab;
    public AudioClip cardSound;
} 