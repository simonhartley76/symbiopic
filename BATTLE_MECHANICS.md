# Symbiopic - Battle Mechanics

## Battle Flow Overview

```
┌─────────────────────────────────────────────────────────┐
│                    BATTLE START                         │
├─────────────────────────────────────────────────────────┤
│ 1. Load selected hand from BattleContext                │
│ 2. Deduct tile energy cost from player HP               │
│ 3. Initialize enemy (random HP 15-22)                   │
│ 4. Create battle UI                                     │
│ 5. Start Round 1                                        │
└─────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────┐
│                    PLAYER TURN                          │
├─────────────────────────────────────────────────────────┤
│ • Refresh energy to 5 (+ carryover up to 2)            │
│ • Draw cards if needed                                  │
│ • Clear enemy block                                     │
│ • Play up to 2 cards                                    │
│ • End Turn button advances                              │
└─────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────┐
│                    CARD RESOLUTION                      │
├─────────────────────────────────────────────────────────┤
│ • Fight: Queue damage (power × hitCount)               │
│ • Water: Queue player healing                           │
│ • Energy: Add energy immediately                        │
│ • Universal: energyGain, healingAmount, drawCards       │
└─────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────┐
│                    END OF TURN                          │
├─────────────────────────────────────────────────────────┤
│ 1. Apply all pending damage to enemy                    │
│ 2. Apply all pending healing to player                  │
│ 3. Enemy deals intent damage to player                  │
│ 4. Draw queued cards                                    │
│ 5. Check battle end conditions                          │
│ 6. Next round begins                                    │
└─────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────┐
│                    BATTLE END                           │
├─────────────────────────────────────────────────────────┤
│ Victory: Enemy HP ≤ 0                                   │
│   → Grant reward (card/fungus)                          │
│   → Mark tile conquered                                 │
│   → +5 HP healing                                       │
│   → Return to ExploreMap                                │
│                                                         │
│ Defeat: Player HP ≤ 0                                   │
│   → Show death message                                  │
│   → Return to HomeBase                                  │
│                                                         │
│ Draw: No energy + No cards + No deck                    │
│   → Show return button                                  │
│   → Return to ExploreMap                                │
└─────────────────────────────────────────────────────────┘
```

## Battle Manager

**File:** `Assets/Scripts/Battle/BattleManager.cs`

### Configuration
```csharp
maxEnergy = 5           // Energy per turn
maxCardsPerRound = 2    // Card play limit
postBattleHealing = 5   // HP restored on victory
```

### Key State Variables
```csharp
int currentEnergy           // Current battle energy
int cardsPlayedThisRound    // Tracks card limit
int currentRound            // Round counter

List<CardSO> battleDeck     // Cards to draw from
List<CardSO> discardPile    // Played cards
List<CardUI> currentHand    // UI cards in hand

int pendingEnemyDamage      // Queued damage
int pendingEnemyBlockIgnore // Queued block ignore
int pendingPlayerHealing    // Queued healing
int pendingCardDraw         // Queued draws
```

### Key Methods
```csharp
StartPlayerTurn()           // Begin player phase
EndPlayerTurn()             // End player phase, resolve damage
TryPlayCard(CardSO)         // Attempt to play a card
ResolveCard(CardSO)         // Process card effects
ResolvePendingHPChanges()   // Apply all queued changes
CheckForBattleEnd()         // Check victory/defeat/draw
```

## Damage System

### Damage Calculation Flow

```
Card Played (Fight type)
    ↓
totalDamage = basePower × hitCount
pendingEnemyDamage += totalDamage
pendingEnemyBlockIgnore = ignoreBlock
    ↓
End of Turn: ResolvePendingHPChanges()
    ↓
┌─────────────────────────────────────┐
│ 1. Apply ignoreBlock:               │
│    enemy.block -= ignoreBlock       │
│    enemy.block = max(0, block)      │
├─────────────────────────────────────┤
│ 2. Apply remaining damage to block: │
│    absorbed = min(damage, block)    │
│    damage -= absorbed               │
│    block -= absorbed                │
├─────────────────────────────────────┤
│ 3. Apply remaining damage to HP:    │
│    enemy.HP -= damage               │
└─────────────────────────────────────┘
```

### Example: Multi-Hit with Block Ignore

```
Card: Double Attack
  basePower: 8
  hitCount: 2
  ignoreBlock: 3

Enemy State:
  HP: 20
  Block: 10

Calculation:
  totalDamage = 8 × 2 = 16

  Step 1: ignoreBlock removes 3 from block
    Block: 10 → 7

  Step 2: 7 block absorbs 7 damage
    Damage: 16 → 9
    Block: 7 → 0

  Step 3: 9 damage to HP
    HP: 20 → 11

Result: Enemy takes 9 HP damage, block depleted
```

## Enemy AI

**File:** `Assets/Scripts/Battle/EnemyAI.cs`

### Configuration
```csharp
// Randomized per battle
HP: Random.Range(15, 23)      // 15-22 HP
IntentDamage: Random.Range(3, 8)  // 3-7 damage

// Block system
currentBlock = 0
maxBlock = 10
```

### Enemy Turn Behavior
1. Intent damage shown to player at start of round
2. At end of player turn, intent damage applied to player
3. Enemy block clears at start of player turn
4. New intent generated for next round

### EnemyAI Methods
```csharp
InitializeEnemy()            // Set random HP
GenerateIntent()             // Random damage 3-7
TakeDamage(damage, ignore)   // Damage with block ignore
AddBlock(amount)             // Gain block (capped at 10)
ClearBlock()                 // Reset block to 0
```

## Player Stats

**File:** `Assets/Scripts/Battle/PlayerStats.cs`

References `PlayerHealthManager` singleton for persistent HP.

### Health Events
```csharp
OnHealthChanged(int current, int max)
OnPlayerDied()
OnPlayerResurrected()
```

## Energy Management

### Battle Energy Rules
| Rule | Value |
|------|-------|
| Starting Energy | 5 |
| Max Energy | 5 |
| Carryover | Up to 2 unused |
| Card costs | 0-3 typically |

### Energy Flow Per Turn
```
Turn Start:
  carryover = min(currentEnergy, 2)
  currentEnergy = 5 + carryover

During Turn:
  Play card → currentEnergy -= card.energyCost
  Energy card → currentEnergy += card.energyGain

Turn End:
  (energy carries to next turn, max 2)
```

## Card Playing Rules

### Restrictions
- Max 2 cards per round
- Must have sufficient energy
- Must be player's turn
- Cannot play during celebration

### TryPlayCard() Validation
```csharp
if (!isPlayerTurn) return false;
if (isCelebrating) return false;
if (cardsPlayedThisRound >= maxCardsPerRound) return false;
if (currentEnergy < card.energyCost) return false;

// Play card
currentEnergy -= card.energyCost;
cardsPlayedThisRound++;
ResolveCard(card);
```

## Card Effect Resolution

### ResolveCard() by CardType

**Fight Cards:**
```csharp
pendingEnemyDamage += card.basePower * card.hitCount;
pendingEnemyBlockIgnore = card.ignoreBlock;
```

**Water Cards:**
```csharp
pendingPlayerHealing += card.baseHealing;
```

**Energy Cards:**
```csharp
currentEnergy += card.energyGain;
// Applied immediately, not queued
```

**Universal Effects (any card type):**
```csharp
currentEnergy += card.energyGain;      // Immediate
pendingPlayerHealing += card.healingAmount;  // Queued
pendingCardDraw += card.drawCards;     // End of turn
```

## Deck & Discard System

### Battle Deck Flow
```
Selected Hand (from HomeBase via BattleContext)
            ↓
        BattleDeck
            ↓
    ┌───────┴───────┐
    ↓               ↓
CurrentHand    (Shuffle when empty)
    ↓               ↑
DiscardPile ────────┘
```

### Drawing Cards
```csharp
DrawCard():
  if (battleDeck.Count == 0)
    Shuffle(discardPile → battleDeck)

  card = battleDeck[0]
  battleDeck.RemoveAt(0)
  CreateCardUI(card) → currentHand
```

### Discard Flow
```csharp
PlayCard(card):
  // ... resolve effects
  currentHand.Remove(cardUI)
  discardPile.Add(card)
```

## Win/Lose/Draw Conditions

### Victory
```csharp
if (enemy.currentHP <= 0)
  → isCelebrating = true
  → ShowVictoryCelebration()
  → GrantPendingRewardToPlayer()
  → ConqueredTileManager.MarkAsConquered()
  → PlayerHealthManager.ApplyPostBattleHealing()
  → Return to ExploreMap
```

### Defeat
```csharp
if (PlayerHealthManager.currentHealth <= 0)
  → isCelebrating = true
  → ShowDefeatCelebration()
  → Return to HomeBase
```

### Draw (Stalemate)
```csharp
if (currentEnergy == 0 &&
    currentHand.Count == 0 &&
    battleDeck.Count == 0 &&
    discardPile.Count == 0)
  → ShowReturnToMapButton()
  → Return to ExploreMap (no reward)
```

## Post-Battle Effects

### Victory Rewards
1. Check `BattleContext.pendingReward`
2. If Card: Add to `PlayerDeckManager.allAvailableCards`
3. If Fungus: Add to player's fungus inventory
4. Heal player +5 HP
5. Mark tile as conquered (visual overlay)
6. Save progress

### Defeat Consequences
- Health persists (stays at 0 or reset)
- Return to HomeBase
- Can retry from last save

## UI Elements

### Battle Display
- **Top Bar:** Player HP, Enemy HP, Round, Energy
- **Hand Area:** Draggable card UI elements
- **Play Area:** Cards played this turn
- **Enemy Area:** Intent damage, block counter
- **Buttons:** End Turn, Draw (if available), Info

### BattleCelebrationUI
**File:** `Assets/Scripts/UI/BattleCelebrationUI.cs`
- Victory animation
- Defeat animation
- Reward display
- Return button

### BattleEndUI
**File:** `Assets/Scripts/UI/BattleEndUI.cs`
- Draw condition handling
- Return to map button

## Battle Context

**File:** `Assets/Scripts/Core/BattleContext.cs`

### Data Passed to Battle
```csharp
List<CardSO> selectedHand    // Hand from HomeBase
int tileEnergyCost           // HP cost to enter
Vector3Int tilePosition      // Grid position
PendingReward pendingReward  // Card/Fungus reward
```

### Methods
```csharp
SetSelectedHand(List<CardSO>)
GetSelectedHand() → List<CardSO>
HasSelectedHand() → bool
SetTileEnergyCost(int)
GetTileEnergyCost() → int
SetTilePosition(Vector3Int)
SetCardReward(string cardName)
SetFungusReward(string fungusName)
ClearReward()
```
