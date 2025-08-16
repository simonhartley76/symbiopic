# Option A Balance Changes - Implementation Summary

This document summarizes all the balance changes implemented under "Option A" for testing tighter resource management and more strategic gameplay.

## 🎯 **Overview of Option A Changes**

Option A focuses on creating **tighter resource management**, **more strategic decisions**, and **increased tension** throughout the gameplay loop.

## ⚡ **Energy Management Changes**

### **Starting Energy**
- **Before**: 100 energy
- **After**: 60 energy (reduced by 40%)
- **Progression**: +10 energy per chapter, capped at 100

### **Battle Energy Per Turn**
- **Before**: 3 energy per turn
- **After**: 4 energy per turn (increased by 33%)
- **Reasoning**: More energy per turn but fewer total turns due to lower starting energy

### **Energy Carryover System**
- **New Feature**: Up to 2 energy can carry over between battle turns
- **Implementation**: `EnergyManager.EnergyCarryover` system
- **Benefit**: Rewards efficient energy usage and strategic planning

### **Energy Regeneration Between Battles**
- **New Feature**: Heal 20 energy (or to max) between battles
- **Implementation**: `EnergyManager.RegenerateEnergyBetweenBattles()`
- **Benefit**: Prevents complete energy depletion from exploration

## 🗺️ **Map Movement Changes**

### **Tile Energy Costs (More Aggressive)**
- **Road**: 1 energy (unchanged)
- **Forest/Ruins**: 2 energy (unchanged)
- **Mountain/SporeZone**: 4 energy (increased from 3)
- **Chapter Scaling**: 20% increase per chapter (increased from 10%)

### **Biome-Based Energy Costs (New Strategic Layer)**
- **Forest**: 1 energy in Wilderness, 2 energy in Urban
- **Ruins**: 1 energy in Urban, 3 energy in Wilderness
- **Mountain**: 2 energy in Mountain biome, 4 energy in Urban
- **SporeZone**: 2 energy in SporeNest, 5 energy in Urban

### **Map Size Progression**
- **Chapter 1**: 8x8 grid, 6 tiles to goal
- **Chapter 2**: 10x10 grid, 8 tiles to goal
- **Chapter 3**: 12x12 grid, 10 tiles to goal
- **Chapter 4+**: 15x15 grid, 12 tiles to goal

## 🃏 **Deck & Hand Management Changes**

### **Deck Size**
- **Before**: 20 cards
- **After**: 15 cards (reduced by 25%)
- **Benefit**: More consistent card draws, less variance

### **Hand Size**
- **Before**: 5 cards
- **After**: 4 cards (reduced by 20%)
- **Benefit**: More strategic decisions, less overwhelming choices

### **Initial Hand**
- **Before**: 3 cards
- **After**: 2 cards (reduced by 33%)
- **Benefit**: Tighter starting conditions

### **Progressive Drawing System**
- **New Feature**: Draw 2 new cards per turn instead of full hand
- **Implementation**: `PlayerDeckManager.DrawCardsForTurn()`
- **Benefit**: More strategic card management across turns

## 🍄 **Fungus Modifier Changes**

### **Power Modifiers (Weaker but Stackable)**
- **Buff**: +15% power (reduced from +20%)
- **Debuff**: -15% power (reduced from -20%)
- **Benefit**: Multiple fungi can stack for stronger effects

### **Energy Cost Modifiers**
- **Buff**: -5% energy cost (reduced from -10%)
- **Debuff**: +5% energy cost (reduced from +10%)
- **Utility**: -10% energy cost (reduced from -20%)

### **Healing Modifiers**
- **Heal**: +30% healing (reduced from +50%)
- **Benefit**: More balanced healing, less overpowered

## ⚔️ **Battle System Changes**

### **Energy Carryover Integration**
- **Battle Start**: Inherit carryover energy from previous turn
- **Battle End**: Save unused energy (up to 2) for next turn
- **Benefit**: Rewards efficient energy usage

### **Hand Drawing in Battle**
- **Before**: Full hand (5 cards) drawn each turn
- **After**: Progressive drawing (2 cards per turn) with 4-card hand limit
- **Benefit**: More strategic card management

## 📊 **Mathematical Impact Analysis**

### **Energy Efficiency**
- **Before**: 100 energy / 6-10 tiles = 10-16 energy per tile
- **After**: 60 energy / 6-10 tiles = 6-10 energy per tile
- **Result**: 40% tighter resource management

### **Card Consistency**
- **Before**: 5 cards from 20-card deck = 25% of deck visible
- **After**: 4 cards from 15-card deck = 27% of deck visible
- **Result**: Slightly more consistent draws

### **Battle Pacing**
- **Before**: 3 energy per turn, 4-9 enemy damage = 2-3 turns to death
- **After**: 4 energy per turn, 4-9 enemy damage = 2-3 turns to death
- **Result**: Same tension, more strategic options per turn

## 🧪 **Testing Recommendations**

### **Phase 1: Energy Balance (Critical)**
1. Test with 60 starting energy vs 100
2. Test aggressive chapter scaling (20% vs 10%)
3. Test energy carryover system

### **Phase 2: Deck & Hand Management**
1. Test 15-card deck vs 20-card deck
2. Test 4-card hand vs 5-card hand
3. Test progressive drawing system

### **Phase 3: Map & Progression**
1. Test smaller maps for early chapters
2. Test biome-based energy costs
3. Test energy regeneration between battles

### **Phase 4: Battle Balance**
1. Test 4 energy per turn vs 3
2. Test weaker fungus modifiers
3. Test energy carryover in battles

## 🔧 **Files Modified**

- `Assets/Scripts/Core/GameBalanceUtility.cs` - Core balance calculations
- `Assets/Scripts/Core/EnergyManager.cs` - Energy management system
- `Assets/Scripts/Managers/PlayerDeckManager.cs` - Deck and hand management
- `Assets/Scripts/Battle/BattleManager.cs` - Battle system integration
- `Assets/Scripts/Cards/CardDataExtensions.cs` - Fungus modifier balance
- `Assets/Scripts/UI/CardCraftingUI.cs` - UI updates for new hand size
- `Assets/Scripts/UI/HomeBaseUI.cs` - UI updates for new hand size
- `Assets/Scripts/Tests/GameBalanceUtilityTests.cs` - Updated test suite

## 🎮 **Expected Gameplay Impact**

### **Positive Changes**
- More strategic decision-making required
- Tighter resource management creates tension
- Consistent card draws reduce frustration
- Energy carryover rewards efficiency

### **Potential Challenges**
- May feel too restrictive for new players
- Energy management requires more planning
- Smaller hand size limits options per turn

### **Mitigation Strategies**
- Energy regeneration between battles
- Progressive card drawing system
- Biome-based cost variations for strategic depth

## 📈 **Next Steps for Testing**

1. **Playtest the new balance** with the current values
2. **Identify pain points** where the game feels too restrictive
3. **Adjust specific values** based on feedback
4. **Test different player skill levels** to ensure accessibility
5. **Iterate on the balance** until optimal gameplay is achieved

---

**Note**: These changes are designed to be easily adjustable. All values are exposed as serialized fields or can be modified in the `GameBalanceUtility` class for quick iteration during testing.
