using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Cards;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Simple cross-scene context for passing info from Explore Map to Battle.
/// Stores the pending reward and any other small bits of state.
/// </summary>
public static class BattleContext
{
    public enum RewardType { None, Card, Fungus }

    public struct PendingReward
    {
        public RewardType Type;
        public string Name; // Card or fungus name
    }

    private static PendingReward pendingReward;
    
    // NEW: Add hand persistence
    private static List<CardSO> selectedHand = new List<CardSO>();
    
    // NEW: Add tile energy cost that should be deducted from player health
    private static int tileEnergyCost = 0;
    
    // NEW: Add tile position for marking as conquered
    private static Vector3Int tilePosition = Vector3Int.zero;

    public static void Clear()
    {
        pendingReward = new PendingReward { Type = RewardType.None, Name = string.Empty };
        selectedHand.Clear();
        tileEnergyCost = 0;
        tilePosition = Vector3Int.zero;
    }

    // NEW: Store the selected hand
    public static void SetSelectedHand(List<CardSO> hand)
    {
        selectedHand.Clear();
        if (hand != null)
        {
            selectedHand.AddRange(hand);
        }
        Debug.Log($"[BattleContext] Selected hand stored: {selectedHand.Count} cards");
    }

    // NEW: Get the selected hand
    public static List<CardSO> GetSelectedHand()
    {
        return new List<CardSO>(selectedHand);
    }

    // NEW: Check if hand is available
    public static bool HasSelectedHand()
    {
        return selectedHand.Count > 0;
    }

    // NEW: Set the tile energy cost that should be deducted from player health
    public static void SetTileEnergyCost(int cost)
    {
        tileEnergyCost = cost;
        Debug.Log($"[BattleContext] Tile energy cost set: {cost}");
    }

    // NEW: Get the tile energy cost
    public static int GetTileEnergyCost()
    {
        return tileEnergyCost;
    }
    
    // NEW: Set the tile position
    public static void SetTilePosition(Vector3Int position)
    {
        tilePosition = position;
        Debug.Log($"[BattleContext] Tile position set: {position}");
    }
    
    // NEW: Get the tile position
    public static Vector3Int GetTilePosition()
    {
        return tilePosition;
    }

    public static void SetCardReward(string cardName)
    {
        pendingReward = new PendingReward { Type = RewardType.Card, Name = cardName };
        Debug.Log($"[BattleContext] Pending reward set: Card '{cardName}'");
    }

    public static void SetFungusReward(string modName)
    {
        pendingReward = new PendingReward { Type = RewardType.Fungus, Name = modName };
        Debug.Log($"[BattleContext] Pending reward set: Fungus '{modName}'");
    }

    public static PendingReward GetPendingReward() => pendingReward;

    public static CardSO TryResolveCardByName(string cardName)
    {
        if (string.IsNullOrEmpty(cardName)) return null;

        // Try PlayerDeckManager's available cards first
        if (PlayerDeckManager.Instance != null)
        {
            var match = PlayerDeckManager.Instance.AllAvailableCards.FirstOrDefault(c => c != null && c.cardName == cardName);
            if (match != null) return match;
        }

#if UNITY_EDITOR
        // Try to load by known asset path patterns in the editor
        string[] searchInFolders = { "Assets/ScriptableObjects/Cards" };
        string[] guids = AssetDatabase.FindAssets($"t:{nameof(CardSO)} {cardName}", searchInFolders);
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var card = AssetDatabase.LoadAssetAtPath<CardSO>(path);
            if (card != null && card.cardName == cardName) return card;
        }
#endif
        Debug.LogWarning($"[BattleContext] Could not resolve CardSO by name '{cardName}'.");
        return null;
    }
}


