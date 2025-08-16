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

        // Option A: Weaker but stackable modifiers
        switch (fungus.modType) {
            case FungusModType.Buff:
                mod.powerModifier = 1.15f; // 15% power increase (reduced from 20%)
                mod.energyCostModifier = 0.95f; // 5% energy cost reduction (reduced from 10%)
                break;
            case FungusModType.Debuff:
                mod.powerModifier = 0.85f; // 15% power decrease (reduced from 20%)
                mod.energyCostModifier = 1.05f; // 5% energy cost increase (reduced from 10%)
                break;
            case FungusModType.Heal:
                mod.healingModifier = 1.3f; // 30% healing increase (reduced from 50%)
                break;
            case FungusModType.Utility:
                mod.energyCostModifier = 0.9f; // 10% energy cost reduction (reduced from 20%)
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
