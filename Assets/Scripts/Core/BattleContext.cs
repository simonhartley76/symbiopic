using System.Linq;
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

    public static void Clear()
    {
        pendingReward = new PendingReward { Type = RewardType.None, Name = string.Empty };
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


