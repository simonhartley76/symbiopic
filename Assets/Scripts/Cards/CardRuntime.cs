using UnityEngine;
using System.Collections.Generic;
using Cards;

/// <summary>
/// Manages the runtime state of a card, including its effective energy cost and power.
/// </summary>
public class CardRuntime {
    public CardSO baseData;
    private List<FungusModSO> appliedMods = new List<FungusModSO>();
    private int remainingUses = 1;

    public int CurrentEnergyCost
    {
        get
        {
            float totalModifier = 1f;
            foreach (var mod in appliedMods)
            {
                totalModifier *= mod.energyCostModifier;
            }
            return Mathf.RoundToInt(baseData.energyCost * totalModifier);
        }
    }

    public int CurrentPower
    {
        get
        {
            float totalModifier = 1f;
            foreach (var mod in appliedMods)
            {
                totalModifier *= mod.powerModifier;
            }
            return Mathf.RoundToInt(baseData.basePower * totalModifier);
        }
    }

    public int CurrentHealing
    {
        get
        {
            float totalModifier = 1f;
            foreach (var mod in appliedMods)
            {
                totalModifier *= mod.healingModifier;
            }
            return Mathf.RoundToInt(baseData.baseHealing * totalModifier);
        }
    }

    public void UseCard()
    {
        if (baseData.isConsumable)
        {
            remainingUses--;
        }
        
        // Check for temporary mods that should be removed after use
        appliedMods.RemoveAll(mod => !mod.isPermanent && --mod.duration <= 0);
    }
    
    public bool CanBeUsed()
    {
        return remainingUses > 0;
    }
    
    public void AddModification(FungusModSO mod)
    {
        if (mod != null)
        {
            appliedMods.Add(mod);
            Debug.Log($"Added modification {mod.modName} to card {baseData.cardName}");
        }
    }

    public void RemoveModification(FungusModSO mod)
    {
        if (mod != null)
        {
            appliedMods.Remove(mod);
            Debug.Log($"Removed modification {mod.modName} from card {baseData.cardName}");
        }
    }

    public void ClearModifications()
    {
        appliedMods.Clear();
        Debug.Log($"Cleared all modifications from card {baseData.cardName}");
    }

    public List<FungusModSO> GetAppliedModifications()
    {
        return new List<FungusModSO>(appliedMods);
    }
}
