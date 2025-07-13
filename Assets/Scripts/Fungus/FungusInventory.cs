using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages the player's fungus inventory, including applying mods to cards and removing single-use mods.
/// </summary>
public class FungusInventory : MonoBehaviour {
    public List<FungusModSO> ownedMods = new List<FungusModSO>();
    
    public void ApplyModToCard(CardRuntime card, FungusModSO mod)
    {
        if (card == null || mod == null)
        {
            Debug.LogError("Cannot apply mod: Card or mod is null");
            return;
        }

        if (!ownedMods.Contains(mod))
        {
            Debug.LogError($"Cannot apply mod {mod.modName}: Not owned by player");
            return;
        }

        card.AddModification(mod);
        Debug.Log($"Applied mod {mod.modName} to card {card.baseData.cardName}");

        // Remove single-use mods from inventory
        if (!mod.isPermanent)
        {
            ownedMods.Remove(mod);
            Debug.Log($"Removed single-use mod {mod.modName} from inventory");
        }
    }
    
    public void RemoveSingleUseMods()
    {
        ownedMods.RemoveAll(mod => !mod.isPermanent);
        Debug.Log("Removed all single-use mods from inventory");
    }

    public void AddModToInventory(FungusModSO mod)
    {
        if (mod != null)
        {
            ownedMods.Add(mod);
            Debug.Log($"Added mod {mod.modName} to inventory");
        }
    }

    public bool HasMod(FungusModSO mod)
    {
        return mod != null && ownedMods.Contains(mod);
    }

    public int GetModCount(FungusModSO mod)
    {
        return mod != null ? ownedMods.FindAll(m => m == mod).Count : 0;
    }
}
