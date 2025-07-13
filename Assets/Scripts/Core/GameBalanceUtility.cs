using UnityEngine;

public enum TileType { Road, Forest, Ruins, Mountain, SporeZone }
public enum Biome { Urban, Wilderness, Mountain, SporeNest }
public enum CardType { Explore, Fight, Flee, Water, Energy }

public static class GameBalanceUtility
{
    // Tile movement energy cost scaling by chapter
    public static int GetTileEnergyCost(TileType type, int chapter)
    {
        int baseCost = type switch
        {
            TileType.Road => 1,
            TileType.Forest => 2,
            TileType.Ruins => 2,
            TileType.Mountain => 3,
            TileType.SporeZone => 3,
            _ => 1
        };

        float multiplier = 1f + (chapter - 1) * 0.1f; // 10% increase per chapter
        return Mathf.CeilToInt(baseCost * multiplier);
    }

    // Per-turn energy regeneration logic
    public static int GetEnergyPerTurn(int chapter, bool hasEnergyUpgrade)
    {
        int baseRegen = 3;
        int bonus = hasEnergyUpgrade ? 1 : 0;
        int regenPenalty = Mathf.Max(0, chapter - 2); // Penalty starts at chapter 3
        return Mathf.Max(2, baseRegen + bonus - regenPenalty);
    }

    // Encounter difficulty level scaling by biome and chapter
    public static int GetEncounterLevel(int chapter, Biome biome)
    {
        int biomeMod = biome switch
        {
            Biome.SporeNest => 2,
            Biome.Mountain => 1,
            _ => 0
        };
        return chapter + biomeMod;
    }

    // Fight/Flee card success chance vs encounter
    public static float CalculateSuccessChance(int cardPower, int encounterLevel)
    {
        float baseChance = 0.7f;
        float diffMod = (cardPower - encounterLevel) * 0.05f;
        return Mathf.Clamp(baseChance + diffMod, 0.1f, 0.95f);
    }
}
