# Symbiopic - Card System

## Card Data Structure

### CardSO (ScriptableObject)
**File:** `Assets/Scripts/Cards/CardSO.cs`

```csharp
// Identity
string cardName
string description
Sprite icon

// Classification
CardType cardType    // Explore, Fight, Flee, Water, Energy
Rarity rarity        // Common, Uncommon, Rare, Epic, Mythic

// Costs
int energyCost       // Energy to play

// Combat Stats
int basePower        // Damage amount
int baseHealing      // Healing amount
int hitCount         // Multi-hit (1 = single hit, 2+ = multiple)
int ignoreBlock      // Bypass enemy block amount

// Bonus Effects
int drawCards        // Cards to draw on play
int energyGain       // Energy gained on play
int healingAmount    // Universal healing (any card type)

// Flags
bool isConsumable    // Single-use card
bool canBeModified   // Allows fungus modifications

// Effects
GameObject cardEffectPrefab
AudioClip cardSound
```

## Card Types

### Fight (Attack Cards)
- Deal damage to enemies
- Can have multi-hit (`hitCount`)
- Can ignore block (`ignoreBlock`)
- Primary damage dealers

### Water (Heal Cards)
- Restore player HP
- Uses `baseHealing` property
- Support cards

### Energy (Utility Cards)
- Generate extra battle energy
- Uses `energyGain` property
- Can draw additional cards

### Explore (Movement Cards)
- Currently placeholder
- Intended for map exploration bonuses

### Flee (Escape Cards)
- Currently placeholder
- Intended for battle escape mechanics

## Rarity Tiers

| Rarity | Drop Rate | Power Level |
|--------|-----------|-------------|
| Common | High | Basic effects |
| Uncommon | Medium | Enhanced stats |
| Rare | Low | Strong effects |
| Epic | Very Low | Powerful combos |
| Mythic | Extremely Rare | Game-changing |

## Example Cards

### Common Cards

**Basic Attack**
```
Type: Fight
Cost: 1 energy
Power: 5
Effect: Deal 5 damage
```

**Basic Defend**
```
Type: Fight
Cost: 1 energy
Block: 5
Effect: Gain 5 block (if player block implemented)
```

**Basic Heal**
```
Type: Water
Cost: 1 energy
Healing: 3
Effect: Restore 3 HP
```

**Basic Energy**
```
Type: Energy
Cost: 0 energy
Energy Gain: 2
Effect: Gain 2 energy
```

### Uncommon Cards

**Double Attack**
```
Type: Fight
Cost: 2 energy
Power: 8
Hit Count: 2
Effect: Deal 8 damage twice (16 total)
```

**Shield Block**
```
Type: Fight
Cost: 1 energy
Block: 10
Energy Gain: 2
Effect: Gain 10 block + 2 energy
```

### Rare Cards

**Mass Heal**
```
Type: Water
Cost: 2 energy
Healing: 5
Effect: Restore 5 HP
```

**Energy Burst**
```
Type: Energy
Cost: 0 energy
Energy Gain: 4
Draw Cards: 2
Consumable: Yes
Effect: Gain 4 energy + draw 2 cards (single use)
```

## Card Runtime System

### CardRuntime
**File:** `Assets/Scripts/Cards/CardRuntime.cs`

Manages individual card instance state:

```csharp
// Calculated Properties (with fungus mods)
CurrentEnergyCost = baseCost × (Σ energyCostModifiers)
CurrentPower = basePower × (Σ powerModifiers)
CurrentHealing = baseHealing × (Σ healingModifiers)

// State
remainingUses    // For consumable cards
appliedMods      // List of FungusModSO
```

### Key Methods
```csharp
UseCard()                    // Mark as used, remove expired mods
CanBeUsed()                  // Check if playable
AddModification(FungusModSO) // Apply fungus mod
RemoveModification()         // Remove specific mod
ClearModifications()         // Remove all mods
GetAppliedModifications()    // Get current mods list
```

## Fungus Modifications

### FungusModSO
**File:** `Assets/Scripts/Cards/FungusModSO.cs`

```csharp
string modName
string description
FungusModType modType  // Buff, Debuff, Heal, Utility
float energyCostModifier = 1.0
float powerModifier = 1.0
float healingModifier = 1.0
bool isPermanent
int duration           // Turns if not permanent
```

### Modification Effects

| Mod Type | Power | Energy Cost | Healing |
|----------|-------|-------------|---------|
| Buff | ×1.15 | ×0.95 | - |
| Debuff | ×0.85 | ×1.05 | - |
| Heal | - | - | ×1.30 |
| Utility | - | ×0.90 | - |

### Stacking
- Multiple mods stack **multiplicatively**
- Example: Two Buffs = 1.15 × 1.15 = 1.32× power

## Card Synergies & Combos

### Multi-Hit + Buff
```
Double Attack (8×2 hits) + Buff Fungus (1.15×)
= 9.2 damage × 2 = 18.4 total (rounded)
```

### Block Ignore + High Damage
```
Card with ignoreBlock: 5 vs Enemy with 10 block
1. Remove 5 from block (5 remaining)
2. Apply damage - 5 absorbed by block
3. Remaining damage hits HP
```

### Energy Generation Chain
```
Turn: Energy Burst (0 cost, +4 energy, +2 draw)
→ Draw Double Attack (2 cost)
→ Draw Shield Block (1 cost, +2 energy)
→ 4 + 2 = 6 energy available
→ Play both cards
```

### Healing + Utility Fungus
```
Mass Heal (5 HP) + Heal Fungus (1.3×) + Utility Fungus (0.9× cost)
= 6.5 HP healed at reduced energy cost
```

## Deck Building Strategies

### Aggressive (High Damage)
- 70% Fight cards (multi-hit, high power)
- 20% Energy cards (fuel attacks)
- 10% Water cards (sustain)
- Apply Buff fungus to attacks

### Defensive (Sustain)
- 40% Fight cards
- 30% Water cards
- 30% Energy/Block cards
- Apply Heal fungus to Water cards

### Combo (Energy Generation)
- 40% Energy cards
- 40% High-cost Fight cards
- 20% Draw cards
- Chain energy generation → big attacks

## Card Resolution Order

When playing a card:

1. Check player turn active
2. Check card limit (max 2/round)
3. Check energy cost
4. Deduct energy
5. Queue primary effect:
   - Fight → Queue enemy damage
   - Water → Queue player healing
   - Energy → Add energy immediately
6. Apply `ignoreBlock` to pending damage
7. Apply `energyGain` (any card type)
8. Apply `healingAmount` (any card type)
9. Queue `drawCards` for end of turn
10. Move card to play area
11. Add to discard pile

## Card Persistence

### Saving
Cards saved by name string in PlayerPrefs:
```csharp
string[] cardNames = deck.Select(c => c.cardName).ToArray();
```

### Loading
Resolved via `BattleContext.TryResolveCardByName()`:
```csharp
CardSO card = BattleContext.TryResolveCardByName("Double Attack");
```

### Deck Expansion
- Deck grows every 3 completed games
- New cards added from battle rewards
- Cards persist across sessions
