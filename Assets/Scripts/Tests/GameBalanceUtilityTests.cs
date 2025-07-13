using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

[TestFixture]
public class GameBalanceUtilityTests
{
    [Test]
    public void GetTileEnergyCost_ReturnsCorrectBaseCosts()
    {
        // Test base costs for each tile type in chapter 1
        Assert.AreEqual(1, GameBalanceUtility.GetTileEnergyCost(TileType.Road, 1));
        Assert.AreEqual(2, GameBalanceUtility.GetTileEnergyCost(TileType.Forest, 1));
        Assert.AreEqual(2, GameBalanceUtility.GetTileEnergyCost(TileType.Ruins, 1));
        Assert.AreEqual(3, GameBalanceUtility.GetTileEnergyCost(TileType.Mountain, 1));
        Assert.AreEqual(3, GameBalanceUtility.GetTileEnergyCost(TileType.SporeZone, 1));
    }

    [Test]
    public void GetTileEnergyCost_ScalesWithChapter()
    {
        // Test scaling for Road tile across chapters
        Assert.AreEqual(1, GameBalanceUtility.GetTileEnergyCost(TileType.Road, 1));
        Assert.AreEqual(2, GameBalanceUtility.GetTileEnergyCost(TileType.Road, 2)); // 1 * 1.1 = 1.1, rounded up to 2
        Assert.AreEqual(2, GameBalanceUtility.GetTileEnergyCost(TileType.Road, 3)); // 1 * 1.2 = 1.2, rounded up to 2
    }

    [Test]
    public void GetEnergyPerTurn_ReturnsCorrectBaseRegen()
    {
        // Test base regeneration without upgrade
        Assert.AreEqual(3, GameBalanceUtility.GetEnergyPerTurn(1, false));
        Assert.AreEqual(3, GameBalanceUtility.GetEnergyPerTurn(2, false));
        Assert.AreEqual(2, GameBalanceUtility.GetEnergyPerTurn(3, false)); // Penalty starts
    }

    [Test]
    public void GetEnergyPerTurn_IncludesUpgradeBonus()
    {
        // Test regeneration with upgrade
        Assert.AreEqual(4, GameBalanceUtility.GetEnergyPerTurn(1, true));
        Assert.AreEqual(4, GameBalanceUtility.GetEnergyPerTurn(2, true));
        Assert.AreEqual(3, GameBalanceUtility.GetEnergyPerTurn(3, true)); // Penalty starts
    }

    [Test]
    public void GetEncounterLevel_ScalesWithBiomeAndChapter()
    {
        // Test base biomes
        Assert.AreEqual(1, GameBalanceUtility.GetEncounterLevel(1, Biome.Urban));
        Assert.AreEqual(1, GameBalanceUtility.GetEncounterLevel(1, Biome.Wilderness));

        // Test Mountain biome bonus
        Assert.AreEqual(2, GameBalanceUtility.GetEncounterLevel(1, Biome.Mountain));

        // Test SporeNest biome bonus
        Assert.AreEqual(3, GameBalanceUtility.GetEncounterLevel(1, Biome.SporeNest));

        // Test chapter scaling
        Assert.AreEqual(2, GameBalanceUtility.GetEncounterLevel(2, Biome.Urban));
        Assert.AreEqual(4, GameBalanceUtility.GetEncounterLevel(2, Biome.SporeNest));
    }

    [Test]
    public void CalculateSuccessChance_ReturnsCorrectProbabilities()
    {
        const float tolerance = 0.0001f; // Small tolerance for floating-point comparisons

        // Test base chance
        Assert.That(GameBalanceUtility.CalculateSuccessChance(1, 1), Is.EqualTo(0.7f).Within(tolerance));

        // Test advantage case
        Assert.That(GameBalanceUtility.CalculateSuccessChance(3, 1), Is.EqualTo(0.8f).Within(tolerance));

        // Test disadvantage case
        Assert.That(GameBalanceUtility.CalculateSuccessChance(1, 3), Is.EqualTo(0.6f).Within(tolerance));

        // Test minimum bound
        Assert.That(GameBalanceUtility.CalculateSuccessChance(1, 20), Is.EqualTo(0.1f).Within(tolerance));

        // Test maximum bound
        Assert.That(GameBalanceUtility.CalculateSuccessChance(20, 1), Is.EqualTo(0.95f).Within(tolerance));
    }
} 