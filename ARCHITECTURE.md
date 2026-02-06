# Symbiopic - Architecture Overview

A turn-based roguelike deck-building card game built in Unity with C#.

## Project Structure

```
Assets/
├── Editor/                     # Editor-only utilities
├── Resources/                  # Runtime-loadable assets
│   ├── Enemies/               # Enemy definitions
│   └── Prefabs/
│       ├── Cards/             # Card UI prefabs
│       └── MapTiles/          # Tile prefabs
├── Scenes/
│   ├── 01_IntroStart.unity    # Main menu/intro
│   ├── 02_HomeBase.unity      # Hub/deck management
│   ├── 05_ExploreMap.unity    # Hex map exploration
│   └── 09_CardBattle.unity    # Turn-based combat
├── ScriptableObjects/
│   ├── Cards/                 # Card data assets
│   ├── Enemies/               # Enemy configurations
│   ├── Fungus/                # Fungus mod data
│   ├── Player/                # Player progression
│   └── Tiles/                 # Tile configurations
├── Scripts/
│   ├── Battle/                # Combat system
│   ├── Cards/                 # Card mechanics
│   ├── Core/                  # Managers & infrastructure
│   ├── Fungus/                # Fungus modification system
│   ├── Managers/              # High-level managers
│   ├── Map/                   # Hex map & movement
│   ├── Systems/               # Game systems
│   └── UI/                    # UI controllers
└── Sprites/                   # Visual assets
```

## Scene Flow

```
[01_IntroStart] → New/Continue/Load selection
       ↓
[02_HomeBase] → Deck management, hand selection
       ↓
[05_ExploreMap] → Hex-based tile navigation (energy-gated)
       ↓
[09_CardBattle] → Turn-based card combat
       ↓
Victory → Return to ExploreMap (tile conquered)
Defeat → Return to HomeBase
```

## Core Singleton Managers

| Manager | File | Purpose |
|---------|------|---------|
| **GameManager** | `Core/GameManager.cs` | Chapter progression, checkpoint management |
| **SceneController** | `Core/SceneController.cs` | Scene transitions, save/load flow |
| **PlayerDeckManager** | `Managers/PlayerDeckManager.cs` | Deck composition, card availability |
| **EnergyManager** | `Core/EnergyManager.cs` | Exploration energy pool |
| **PlayerHealthManager** | `Core/PlayerHealthManager.cs` | Player HP tracking, death handling |
| **CardUIManager** | `UI/CardUIManager.cs` | Card UI lifecycle |
| **ConqueredTileManager** | `Map/ConqueredTileManager.cs` | Tracks conquered tiles |

## Cross-Scene Data Flow

### BattleContext (Static Helper)
Located at `Scripts/Core/BattleContext.cs`

Passes data between HomeBase and CardBattle scenes:
- `selectedHand` - Pre-selected cards for battle
- `tileEnergyCost` - Movement cost deducted as HP at battle start
- `tilePosition` - Grid position for conquest marking
- `pendingReward` - Card/fungus reward structure

### Data Flow Example: Starting a Battle

```
HomeBaseUI (Select 5 cards)
       ↓
BattleContext.SetSelectedHand(hand)
BattleContext.SetTileEnergyCost(cost)
BattleContext.SetTilePosition(gridPos)
       ↓
SceneController.LoadScene("09_CardBattle")
       ↓
BattleManager.Start()
  - Gets hand from BattleContext
  - Deducts tile energy cost from HP
  - Creates battle hand UI
  - Initializes enemy
       ↓
Battle proceeds...
       ↓
Victory → GrantReward() → ConqueredTileManager.MarkAsConquered()
       ↓
SaveSystem.SaveProgress() → Return to ExploreMap
```

## Key Enums

```csharp
// Card classification
enum CardType { Explore, Fight, Flee, Water, Energy }
enum Rarity { Common, Uncommon, Rare, Epic, Mythic }

// Map system
enum TileType { Road, Forest, Ruins, Mountain, SporeZone }
enum Biome { Urban, Wilderness, Mountain, SporeNest }

// Modifications
enum FungusModType { Buff, Debuff, Heal, Utility }

// Rewards
enum RewardType { None, Card, Fungus }
```

## Save System

**File:** `Scripts/Core/SaveSystem.cs`

### Saved Data:
- Current chapter
- Player health (current + max)
- Explore energy
- Deck composition (by card name)
- Conquered tiles (JSON serialized)

### Storage:
- Uses `PlayerPrefs`
- Key format: `"Symbiopic_Save_" + keyName`

### Save Triggers:
- Manual save via `SceneController.SaveAndQuit()`
- Auto-save before scene transitions
- Save when leaving ExploreMap

## Configuration Constants

### Game Balance (GameBalanceUtility.cs)
```csharp
// Map Size by Chapter
Chapter 1: 8×8, target distance 6
Chapter 2: 10×10, target distance 8
Chapter 3: 12×12, target distance 10
Chapter 4+: 15×15, target distance 12

// Energy scaling: +20% per chapter
```

### Deck Limits (PlayerDeckManager.cs)
```csharp
startingDeckSize = 12
maxDeckSize = 25
handSize = 5
cardsPerTurn = 3
```

### Battle Limits (BattleManager.cs)
```csharp
maxEnergy = 5
maxCardsPerRound = 2
postBattleHealing = 5
```

## ScriptableObject Types

| Type | Location | Purpose |
|------|----------|---------|
| **CardSO** | `Cards/CardSO.cs` | Card definitions |
| **FungusModSO** | `Cards/FungusModSO.cs` | Fungus modifications |
| **ExampleCards** | `Cards/ExampleCards.cs` | Card database container |

## UI Architecture

### Main UI Controllers:
- **HomeBaseUI** - Deck/hand management with drag-and-drop
- **ExploreMapUI** - Tile interaction, energy display
- **BattleManager** - Also handles battle UI (should be separated)
- **CardUI** - Individual card display and interaction

### Drag-and-Drop System:
Cards implement `IBeginDragHandler`, `IDragHandler`, `IEndDragHandler` for selection and playing.

## Important Patterns

### 1. DontDestroyOnLoad Singletons
Most managers persist across scenes using the singleton pattern with `DontDestroyOnLoad()`.

### 2. Event-Driven Health System
`PlayerHealthManager` fires events:
- `OnHealthChanged`
- `OnPlayerDied`
- `OnPlayerResurrected`

### 3. Queued Damage Resolution
Battle damage/healing is queued during the turn and applied at end via `ResolvePendingHPChanges()`.

### 4. Card Name-Based Persistence
Cards are saved/loaded by name string, resolved via `BattleContext.TryResolveCardByName()`.
