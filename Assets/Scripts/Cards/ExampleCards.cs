using UnityEngine;
using Cards;

[CreateAssetMenu(fileName = "Example Cards", menuName = "Cards/Example Cards")]
public class ExampleCards : ScriptableObject
{
    [Header("Basic Cards")]
    public CardSO basicAttack;
    public CardSO basicDefend;
    public CardSO basicHeal;
    public CardSO basicEnergy;

    [Header("Special Cards")]
    public CardSO doubleAttack;
    public CardSO shieldBlock;
    public CardSO massHeal;
    public CardSO energyBurst;

    private void OnValidate()
    {
        // Basic Attack
        if (basicAttack == null)
        {
            basicAttack = CreateInstance<CardSO>();
            basicAttack.cardName = "Basic Attack";
            basicAttack.description = "Deal 5 damage to target";
            basicAttack.cardType = CardType.Fight;
            basicAttack.rarity = Rarity.Common;
            basicAttack.energyCost = 1;
            basicAttack.basePower = 5;
            basicAttack.baseHealing = 0;
            basicAttack.isConsumable = false;
            basicAttack.canBeModified = true;
        }

        // Basic Defend
        if (basicDefend == null)
        {
            basicDefend = CreateInstance<CardSO>();
            basicDefend.cardName = "Basic Defend";
            basicDefend.description = "Gain 5 block";
            basicDefend.cardType = CardType.Fight;
            basicDefend.rarity = Rarity.Common;
            basicDefend.energyCost = 1;
            basicDefend.basePower = 0;
            basicDefend.baseHealing = 5;
            basicDefend.isConsumable = false;
            basicDefend.canBeModified = true;
        }

        // Basic Heal
        if (basicHeal == null)
        {
            basicHeal = CreateInstance<CardSO>();
            basicHeal.cardName = "Basic Heal";
            basicHeal.description = "Heal 3 HP";
            basicHeal.cardType = CardType.Water;
            basicHeal.rarity = Rarity.Common;
            basicHeal.energyCost = 1;
            basicHeal.basePower = 0;
            basicHeal.baseHealing = 3;
            basicHeal.isConsumable = false;
            basicHeal.canBeModified = true;
        }

        // Basic Energy
        if (basicEnergy == null)
        {
            basicEnergy = CreateInstance<CardSO>();
            basicEnergy.cardName = "Basic Energy";
            basicEnergy.description = "Gain 2 energy";
            basicEnergy.cardType = CardType.Energy;
            basicEnergy.rarity = Rarity.Common;
            basicEnergy.energyCost = 0;
            basicEnergy.basePower = 0;
            basicEnergy.baseHealing = 0;
            basicEnergy.isConsumable = true;
            basicEnergy.canBeModified = true;
        }

        // Double Attack
        if (doubleAttack == null)
        {
            doubleAttack = CreateInstance<CardSO>();
            doubleAttack.cardName = "Double Attack";
            doubleAttack.description = "Deal 8 damage twice";
            doubleAttack.cardType = CardType.Fight;
            doubleAttack.rarity = Rarity.Uncommon;
            doubleAttack.energyCost = 2;
            doubleAttack.basePower = 8;
            doubleAttack.baseHealing = 0;
            doubleAttack.isConsumable = false;
            doubleAttack.canBeModified = true;
            doubleAttack.hitCount = 2; // Deal damage twice
        }

        // Shield Block
        if (shieldBlock == null)
        {
            shieldBlock = CreateInstance<CardSO>();
            shieldBlock.cardName = "Shield Block";
            shieldBlock.description = "Gain 10 block and 2 energy";
            shieldBlock.cardType = CardType.Fight;
            shieldBlock.rarity = Rarity.Uncommon;
            shieldBlock.energyCost = 1;
            shieldBlock.basePower = 0;
            shieldBlock.baseHealing = 10;
            shieldBlock.isConsumable = false;
            shieldBlock.canBeModified = true;
            shieldBlock.energyGain = 2; // Gain 2 energy
        }

        // Mass Heal
        if (massHeal == null)
        {
            massHeal = CreateInstance<CardSO>();
            massHeal.cardName = "Mass Heal";
            massHeal.description = "Heal 5 HP to all allies";
            massHeal.cardType = CardType.Water;
            massHeal.rarity = Rarity.Rare;
            massHeal.energyCost = 2;
            massHeal.basePower = 0;
            massHeal.baseHealing = 5;
            massHeal.isConsumable = false;
            massHeal.canBeModified = true;
        }

        // Energy Burst
        if (energyBurst == null)
        {
            energyBurst = CreateInstance<CardSO>();
            energyBurst.cardName = "Energy Burst";
            energyBurst.description = "Gain 4 energy and draw 2 cards";
            energyBurst.cardType = CardType.Energy;
            energyBurst.rarity = Rarity.Rare;
            energyBurst.energyCost = 0;
            energyBurst.basePower = 0;
            energyBurst.baseHealing = 0;
            energyBurst.isConsumable = true;
            energyBurst.canBeModified = true;
            energyBurst.energyGain = 4; // Gain 4 energy
            energyBurst.drawCards = 2; // Draw 2 cards
        }
    }
    
    /// <summary>
    /// Ensure all card data is properly set (call this at runtime if needed)
    /// </summary>
    public void EnsureCardData()
    {
        // Force OnValidate to run to ensure all card data is set
        #if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
        #endif
    }
} 