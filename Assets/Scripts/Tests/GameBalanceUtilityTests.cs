using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

[TestFixture]
public class GameBalanceUtilityTests
{
    [Test]
    public void GetTileEnergyCost_ReturnsCorrectBaseCosts()
    {
        // Test base costs for each tile type in chapter 1 - Option A values
        Assert.AreEqual(1, GameBalanceUtility.GetTileEnergyCost(TileType.Road, 1));
        Assert.AreEqual(2, GameBalanceUtility.GetTileEnergyCost(TileType.Forest, 1));
        Assert.AreEqual(2, GameBalanceUtility.GetTileEnergyCost(TileType.Ruins, 1));
        Assert.AreEqual(4, GameBalanceUtility.GetTileEnergyCost(TileType.Mountain, 1)); // Increased from 3
        Assert.AreEqual(4, GameBalanceUtility.GetTileEnergyCost(TileType.SporeZone, 1)); // Increased from 3
    }

    [Test]
    public void GetTileEnergyCost_ScalesWithChapter()
    {
        // Test scaling for Road tile across chapters - Option A: 20% scaling
        Assert.AreEqual(1, GameBalanceUtility.GetTileEnergyCost(TileType.Road, 1));
        Assert.AreEqual(2, GameBalanceUtility.GetTileEnergyCost(TileType.Road, 2)); // 1 * 1.2 = 1.2, rounded up to 2
        Assert.AreEqual(2, GameBalanceUtility.GetTileEnergyCost(TileType.Road, 3)); // 1 * 1.4 = 1.4, rounded up to 2
        Assert.AreEqual(3, GameBalanceUtility.GetTileEnergyCost(TileType.Road, 4)); // 1 * 1.6 = 1.6, rounded up to 3
    }

    [Test]
    public void GetTileEnergyCost_WithBiome_ReturnsCorrectCosts()
    {
        // Test biome-based energy costs - Option A: Strategic biome costs
        Assert.AreEqual(1, GameBalanceUtility.GetTileEnergyCost(TileType.Forest, 1, Biome.Wilderness)); // Cheaper in wilderness
        Assert.AreEqual(2, GameBalanceUtility.GetTileEnergyCost(TileType.Forest, 1, Biome.Urban)); // More expensive in urban
        
        Assert.AreEqual(1, GameBalanceUtility.GetTileEnergyCost(TileType.Ruins, 1, Biome.Urban)); // Cheaper in urban
        Assert.AreEqual(3, GameBalanceUtility.GetTileEnergyCost(TileType.Ruins, 1, Biome.Wilderness)); // More expensive in wilderness
        
        Assert.AreEqual(2, GameBalanceUtility.GetTileEnergyCost(TileType.Mountain, 1, Biome.Mountain)); // Cheaper in mountains
        Assert.AreEqual(4, GameBalanceUtility.GetTileEnergyCost(TileType.Mountain, 1, Biome.Urban)); // More expensive in urban
        
        Assert.AreEqual(2, GameBalanceUtility.GetTileEnergyCost(TileType.SporeZone, 1, Biome.SporeNest)); // Cheaper in spore nests
        Assert.AreEqual(5, GameBalanceUtility.GetTileEnergyCost(TileType.SporeZone, 1, Biome.Urban)); // More expensive in urban
    }

    [Test]
    public void GetEnergyPerTurn_ReturnsCorrectBaseRegen()
    {
        // Test base regeneration without upgrade - Option A: Increased from 3 to 4
        Assert.AreEqual(4, GameBalanceUtility.GetEnergyPerTurn(1, false)); // Increased from 3
        Assert.AreEqual(4, GameBalanceUtility.GetEnergyPerTurn(2, false)); // Increased from 3
        Assert.AreEqual(3, GameBalanceUtility.GetEnergyPerTurn(3, false)); // Penalty starts
    }

    [Test]
    public void GetEnergyPerTurn_IncludesUpgradeBonus()
    {
        // Test regeneration with upgrade - Option A: Increased base from 3 to 4
        Assert.AreEqual(5, GameBalanceUtility.GetEnergyPerTurn(1, true)); // Increased from 4
        Assert.AreEqual(5, GameBalanceUtility.GetEnergyPerTurn(2, true)); // Increased from 4
        Assert.AreEqual(4, GameBalanceUtility.GetEnergyPerTurn(3, true)); // Penalty starts
    }

    [Test]
    public void GetStartingEnergy_ReturnsCorrectValues()
    {
        // Test chapter-based starting energy - Option A: Lower starting energy
        Assert.AreEqual(60, GameBalanceUtility.GetStartingEnergy(1)); // Reduced from 100
        Assert.AreEqual(70, GameBalanceUtility.GetStartingEnergy(2)); // +10 per chapter
        Assert.AreEqual(80, GameBalanceUtility.GetStartingEnergy(3)); // +10 per chapter
        Assert.AreEqual(90, GameBalanceUtility.GetStartingEnergy(4)); // +10 per chapter
        Assert.AreEqual(100, GameBalanceUtility.GetStartingEnergy(5)); // Capped at 100
    }

    [Test]
    public void GetMapSize_ReturnsCorrectSizes()
    {
        // Test map size progression - Option A: Smaller maps for early chapters
        var (width1, height1, distance1) = GameBalanceUtility.GetMapSize(1);
        Assert.AreEqual(8, width1);
        Assert.AreEqual(8, height1);
        Assert.AreEqual(6, distance1);

        var (width2, height2, distance2) = GameBalanceUtility.GetMapSize(2);
        Assert.AreEqual(10, width2);
        Assert.AreEqual(10, height2);
        Assert.AreEqual(8, distance2);

        var (width3, height3, distance3) = GameBalanceUtility.GetMapSize(3);
        Assert.AreEqual(12, width3);
        Assert.AreEqual(12, height3);
        Assert.AreEqual(10, distance3);
    }

    [Test]
    public void GetRequiredEnergy_ReturnsCorrectEstimates()
    {
        // Test energy requirement estimates
        Assert.AreEqual(17, GameBalanceUtility.GetRequiredEnergy(1, 6)); // 6*2 + 1*5 = 12 + 5 = 17
        Assert.AreEqual(21, GameBalanceUtility.GetRequiredEnergy(2, 8)); // 8*2 + 2*5 = 16 + 10 = 26
        Assert.AreEqual(25, GameBalanceUtility.GetRequiredEnergy(3, 10)); // 10*2 + 3*5 = 20 + 15 = 35
    }

    [Test]
    public void GetEncounterLevel_ScalesWithBiomeAndChapter()
    {
        // Test encounter difficulty scaling
        Assert.AreEqual(1, GameBalanceUtility.GetEncounterLevel(1, Biome.Urban));
        Assert.AreEqual(2, GameBalanceUtility.GetEncounterLevel(1, Biome.SporeNest));
        Assert.AreEqual(3, GameBalanceUtility.GetEncounterLevel(2, Biome.Mountain));
    }

    [Test]
    public void CalculateSuccessChance_ReturnsCorrectChances()
    {
        // Test success chance calculations
        Assert.AreEqual(0.7f, GameBalanceUtility.CalculateSuccessChance(5, 5)); // Base chance
        Assert.AreEqual(0.75f, GameBalanceUtility.CalculateSuccessChance(6, 5)); // +5% for +1 power
        Assert.AreEqual(0.65f, GameBalanceUtility.CalculateSuccessChance(4, 5)); // -5% for -1 power
        Assert.AreEqual(0.1f, GameBalanceUtility.CalculateSuccessChance(1, 10)); // Minimum 10%
        Assert.AreEqual(0.95f, GameBalanceUtility.CalculateSuccessChance(10, 1)); // Maximum 95%
    }
} 