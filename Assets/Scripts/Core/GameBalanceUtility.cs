using UnityEngine;

public enum TileType { Road, Forest, Ruins, Mountain, SporeZone }
public enum Biome { Urban, Wilderness, Mountain, SporeNest }
public enum CardType { Explore, Fight, Flee, Water, Energy }

public static class GameBalanceUtility
{
    // Tile movement energy cost scaling by chapter - Option A: More aggressive scaling
    public static int GetTileEnergyCost(TileType type, int chapter)
    {
        int baseCost = type switch
        {
            TileType.Road => 1,
            TileType.Forest => 2,
            TileType.Ruins => 2,
            TileType.Mountain => 4,    // Increased from 3
            TileType.SporeZone => 4,   // Increased from 3
            _ => 1
        };

        // More aggressive chapter scaling - 20% instead of 10%
        float multiplier = 1f + (chapter - 1) * 0.2f;
        return Mathf.CeilToInt(baseCost * multiplier);
    }

    // Biome-based energy costs for more strategic decisions
    public static int GetTileEnergyCost(TileType type, int chapter, Biome biome)
    {
        int baseCost = type switch
        {
            TileType.Road => 1,
            TileType.Forest => biome == Biome.Wilderness ? 1 : 2, // Cheaper in wilderness
            TileType.Ruins => biome == Biome.Urban ? 1 : 3,        // Cheaper in urban
            TileType.Mountain => biome == Biome.Mountain ? 2 : 4,  // Cheaper in mountains
            TileType.SporeZone => biome == Biome.SporeNest ? 2 : 5, // Cheaper in spore nests
            _ => 1
        };

        float multiplier = 1f + (chapter - 1) * 0.2f; // 20% scaling
        return Mathf.CeilToInt(baseCost * multiplier);
    }

    // Per-turn energy regeneration logic - Option A: Lower starting energy
    public static int GetEnergyPerTurn(int chapter, bool hasEnergyUpgrade)
    {
        int baseRegen = 4; // Increased from 3
        int bonus = hasEnergyUpgrade ? 1 : 0;
        int regenPenalty = Mathf.Max(0, chapter - 2); // Penalty starts at chapter 3
        return Mathf.Max(3, baseRegen + bonus - regenPenalty); // Minimum 3 energy
    }

    // Chapter-based starting energy - Option A: Lower starting energy
    public static int GetStartingEnergy(int chapter)
    {
        int baseEnergy = 60; // Reduced from 100
        int chapterBonus = (chapter - 1) * 10; // +10 energy per chapter
        return Mathf.Min(baseEnergy + chapterBonus, 100); // Cap at 100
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

    // Map size progression - Option A: Smaller maps for early chapters
    public static (int width, int height, int targetDistance) GetMapSize(int chapter)
    {
        return chapter switch
        {
            1 => (8, 8, 6),    // Small map, short distance
            2 => (10, 10, 8),  // Medium map, medium distance
            3 => (12, 12, 10), // Larger map, longer distance
            4 => (15, 15, 12), // Large map, long distance
            _ => (15, 15, 12)  // Cap at chapter 4 size
        };
    }

    // Estimate minimum energy needed to reach end of map
    public static int GetRequiredEnergy(int chapter, int distance)
    {
        int baseCost = distance * 2; // Assume average 2 energy per tile
        int safetyMargin = chapter * 5; // Extra energy for battles/exploration
        return baseCost + safetyMargin;
    }
}
