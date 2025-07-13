using System.Collections.Generic;
using UnityEngine;
using Cards;

public enum CardUseType { Consumable, Persistent }

[CreateAssetMenu(fileName = "CardData", menuName = "Cards/New Card")]
public class CardData : ScriptableObject {
    public string cardName;
    public Sprite icon;
    [TextArea] public string description;
    public CardUseType useType;
    public int baseEffectValue; // e.g., energy gain, attack power
    public List<FungusData> appliedFungi;
    public CardType cardType;
    public Rarity rarity;
    public int energyCost;
    public int powerCost;
    public int healingCost;
}
