using UnityEngine;
using System.Collections.Generic;
using Cards;

public static class CardDataExtensions {
    public static void ApplyFungus(this CardRuntime card, FungusData fungus) {
        if (card == null) {
            Debug.LogError("Cannot apply fungus: Card is null");
            return;
        }
        if (fungus == null) {
            Debug.LogError("Cannot apply fungus: Fungus is null");
            return;
        }

        // Create a FungusModSO from the FungusData
        FungusModSO mod = ScriptableObject.CreateInstance<FungusModSO>();
        mod.modName = fungus.modName;
        mod.icon = fungus.icon;
        mod.description = fungus.description;
        mod.isPermanent = fungus.isPermanent;
        mod.duration = fungus.duration;
        mod.modEffectPrefab = fungus.modEffectPrefab;
        mod.modSound = fungus.modSound;

        // Apply the appropriate modifier based on fungus type
        switch (fungus.modType) {
            case FungusModType.Buff:
                mod.powerModifier = 1.2f; // 20% power increase
                mod.energyCostModifier = 0.9f; // 10% energy cost reduction
                break;
            case FungusModType.Debuff:
                mod.powerModifier = 0.8f; // 20% power decrease
                mod.energyCostModifier = 1.1f; // 10% energy cost increase
                break;
            case FungusModType.Heal:
                mod.healingModifier = 1.5f; // 50% healing increase
                break;
            case FungusModType.Utility:
                mod.energyCostModifier = 0.8f; // 20% energy cost reduction
                break;
        }

        // Add the modification to the card
        card.AddModification(mod);
        Debug.Log($"Applied fungus {fungus.modName} to card {card.baseData.cardName}");
    }
}

public enum Rarity {
    Common, Uncommon, Rare, Epic, Mythic
}
