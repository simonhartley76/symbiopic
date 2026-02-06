# Symbiopic - Game Mechanics

## Core Gameplay Loop

```
HomeBase → Select Hand → Explore Map → Enter Tile → Battle → Rewards → Repeat
```

## Energy Systems

The game has **two separate energy pools**:

### 1. Exploration Energy (EnergyManager)

| Property | Value |
|----------|-------|
| Starting Energy | 60 per chapter |
| Scaling | +10 per chapter (cap: 100) |
| Per Turn Regen | 4 energy |
| Purpose | Movement on hex map |

**Tile Movement Costs:**
| Tile Type | Base Cost |
|-----------|-----------|
| Road | 1 |
| Forest | 2 |
| Ruins | 2 |
| Mountain | 4 |
| SporeZone | 4 |

*Costs scale +20% per chapter.*

### 2. Battle Energy (BattleManager)

| Property | Value |
|----------|-------|
| Per Turn | 5 energy |
| Max | 5 energy |
| Carryover | Up to 2 unused |
| Purpose | Playing cards in combat |

## Health System

### PlayerHealthManager
| Property | Value |
|----------|-------|
| Starting HP | 30 |
| Max HP | Upgradeable |
| Post-Battle Healing | +5 HP on victory |
| Persistence | Across all scenes |

### Health Cost Mechanic
When entering a tile for battle:
- Tile's energy cost is deducted as HP damage
- Example: 2-energy tile costs 2 HP to enter
- Applied via `BattleContext.SetTileEnergyCost()`

### Death Handling
1. HP reaches 0
2. Death sequence triggers
3. `DeathMessageUI` displays
4. Return to HomeBase
5. Health resets to full

## Chapter Progression

### GameManager Controls:
- Current chapter tracking
- Checkpoint management
- Energy scaling per chapter

### Map Size Scaling (GameBalanceUtility):
| Chapter | Map Size | Target Distance |
|---------|----------|-----------------|
| 1 | 8×8 | 6 tiles |
| 2 | 10×10 | 8 tiles |
| 3 | 12×12 | 10 tiles |
| 4+ | 15×15 | 12 tiles |

## Hex Map Exploration

### TileType System
```csharp
Road      // Easy movement (1 energy)
Forest    // Standard terrain (2 energy)
Ruins     // Encounter locations (2 energy)
Mountain  // Difficult terrain (4 energy)
SporeZone // Fungus encounters (4 energy)
```

### Biome System
```csharp
Urban      // City areas
Wilderness // Natural areas
Mountain   // High altitude
SporeNest  // Fungus territory
```

### Conquered Tiles (ConqueredTileManager)
- Tracked in `HashSet<Vector3Int>`
- Prevents re-battling same tiles
- Visual red overlay indicator
- Persisted to PlayerPrefs as JSON

## Deck Management

### PlayerDeckManager Configuration
| Property | Value |
|----------|-------|
| Starting Deck | 12 cards |
| Max Deck Size | 25 cards |
| Hand Size | 5 cards |
| Draw Per Turn | 3 cards |

### Deck Generation Balance
When creating a balanced deck:
- 60% Attack cards
- 25% Defensive cards
- 15% Utility cards

### Deck Progression
- Deck size increases every 3 completed games
- +2 cards per threshold
- Capped at max deck size (25)

## Reward System

### Battle Rewards
After victory, player receives one of:
- **Card Reward** - New card added to available cards
- **Fungus Reward** - Modification for existing cards

### RewardType Enum
```csharp
None   // No reward
Card   // New card
Fungus // Card modification
```

### Reward Flow
1. Battle victory triggers
2. `BattleContext.pendingReward` checked
3. `GrantPendingRewardToPlayer()` called
4. Card/Fungus added to `PlayerDeckManager`
5. Tile marked as conquered

## Fungus Modification System

### FungusModSO Properties
| Property | Description |
|----------|-------------|
| modName | Display name |
| modType | Buff/Debuff/Heal/Utility |
| energyCostModifier | Multiplier (1.0 = no change) |
| powerModifier | Damage multiplier |
| healingModifier | Healing multiplier |
| isPermanent | Lasts forever or expires |
| duration | Turns until expiry |

### Fungus Effects by Type
| Type | Power | Energy Cost | Healing |
|------|-------|-------------|---------|
| Buff | 1.15× | 0.95× | - |
| Debuff | 0.85× | 1.05× | - |
| Heal | - | - | 1.3× |
| Utility | - | 0.9× | - |

### Application
- Fungus mods stack multiplicatively
- Applied via `CardRuntime.AddModification()`
- Tracked per card instance
- Can have multiple mods per card

## Save/Load System

### SaveSystem Methods
```csharp
SaveProgress()        // Save current state
LoadSavedGame()       // Load and go to HomeBase
ContinueGame()        // Resume from last save
StartNewGame()        // Clear all data, reset
```

### Persisted Data
- Current chapter
- Player health (current + max)
- Explore energy remaining
- Deck composition (card names)
- Conquered tile positions

### Storage
- Uses PlayerPrefs
- Complex data (conquered tiles) JSON serialized
- Key format: `"Symbiopic_Save_" + keyName`

## UI Interactions

### HomeBase
- View full deck (left panel)
- Select 5 cards for hand (right panel)
- Drag cards between containers
- Confirm hand before exploration

### Explore Map
- Click tiles to see info
- Click to enter battle (if not conquered)
- Energy display updates on movement
- Camera pan/zoom controls

### Battle
- Drag cards to play area
- Max 2 cards per turn
- End Turn button advances round
- Enemy intent shows next damage
