# Player Health System Implementation

This document describes the implementation of the player health system that persists across scenes and handles battle outcomes.

## Overview

The health system provides:
- **Health Persistence**: Player health is maintained across scene transitions
- **Battle Integration**: Health changes during battles are tracked and persisted
- **Post-Battle Healing**: Automatic healing after successful battles
- **Death Handling**: Automatic return to home base with health reset when player dies
- **Save System Integration**: Health is saved and loaded with game progress

## Components

### 1. PlayerHealthManager
- **Location**: `Assets/Scripts/Core/PlayerHealthManager.cs`
- **Purpose**: Central manager for player health across all scenes
- **Features**:
  - Health persistence across scenes
  - Post-battle healing
  - Death sequence handling
  - Health change events
  - Save/load integration

### 2. PlayerStats (Updated)
- **Location**: `Assets/Scripts/Battle/PlayerStats.cs`
- **Purpose**: Battle-specific health interface that integrates with PlayerHealthManager
- **Features**:
  - Delegates health operations to PlayerHealthManager
  - Maintains battle-specific health display
  - Automatic health manager creation if needed

### 3. BattleManager (Updated)
- **Location**: `Assets/Scripts/Battle/BattleManager.cs`
- **Purpose**: Handles battle outcomes and scene transitions
- **Features**:
  - Returns to explore map on enemy defeat
  - Applies post-battle healing
  - Checks for player death after battle
  - Automatic scene transitions

### 4. DeathMessageUI
- **Location**: `Assets/Scripts/UI/DeathMessageUI.cs`
- **Purpose**: Displays death message overlay when player dies
- **Features**:
  - Death message display
  - Countdown timer
  - Automatic hiding
  - Customizable appearance

## Setup Instructions

### Step 1: Automatic Setup (Recommended)
1. Ensure `SceneSetupHelper` is present in your scenes
2. The helper will automatically create `PlayerHealthManager` if it doesn't exist
3. No additional setup required

### Step 2: Manual Setup (Alternative)
1. Create an empty GameObject named "PlayerHealthManager"
2. Add the `PlayerHealthManager` component
3. The GameObject will persist across scenes (DontDestroyOnLoad)

### Step 3: UI Setup
1. **ExploreMap Scene**: Add a `TextMeshProUGUI` component for player health display
   - Assign it to the `playerHealthText` field in `ExploreMapUI`
   - Health will be displayed as "Health: X/Y" with color coding

2. **Death Message UI** (Optional):
   - Create a UI panel for death messages
   - Add `DeathMessageUI` component to a GameObject
   - Assign the death panel and text elements
   - Customize message text and duration in inspector

## How It Works

### Battle Victory Flow
1. Enemy health reaches 0
2. BattleManager calls `ApplyPostBattleHealing()`
3. PlayerHealthManager applies healing (default: +5 HP)
4. If player survives, return to explore map scene
5. If player dies after healing, death sequence begins

### Battle Defeat Flow
1. Player health reaches 0 during battle
2. BattleManager shows defeat celebration
3. After celebration, return to home base scene
4. PlayerHealthManager resets health to full

### Death Sequence
1. Player health reaches 0
2. PlayerHealthManager triggers death event
3. DeathMessageUI shows death message (if available)
4. After message duration, automatically return to home base
5. Health is reset to full in home base scene

### Health Persistence
1. Health is saved to PlayerPrefs when using Save & Quit
2. Health is loaded when starting a saved game
3. Health persists across scene transitions
4. Health is only reset to full after death or new game

## Configuration

### PlayerHealthManager Settings
- **Max Health**: Default maximum health (default: 30)
- **Post Battle Healing**: Amount healed after successful battles (default: 5)
- **Death Message**: Text shown when player dies
- **Death Message Duration**: How long to show death message (default: 3 seconds)

### DeathMessageUI Settings
- **Death Message**: Main death message text
- **Return Message**: Countdown message format
- **Message Duration**: How long to show the message
- **Death Text Color**: Color of death message (default: Red)
- **Countdown Text Color**: Color of countdown text (default: White)

## Events

### PlayerHealthManager Events
- `OnHealthChanged(int currentHealth, int maxHealth)`: Fired when health changes
- `OnPlayerDied`: Fired when player dies
- `OnPlayerResurrected`: Fired when health is reset to full

### Usage Example
```csharp
// Subscribe to health changes
PlayerHealthManager.Instance.OnHealthChanged += (current, max) => {
    Debug.Log($"Health changed to {current}/{max}");
};

// Subscribe to death events
PlayerHealthManager.Instance.OnPlayerDied += () => {
    Debug.Log("Player died!");
};
```

## Scene Flow

```
Battle Scene (Victory)
├── Enemy defeated
├── Apply post-battle healing
├── Check if player survived
├── If alive: Return to ExploreMap
└── If dead: Death sequence → HomeBase

Battle Scene (Defeat)
├── Player defeated
├── Show defeat celebration
├── Return to HomeBase
└── Health reset to full

Death Sequence
├── Player health reaches 0
├── Show death message
├── Wait for message duration
├── Return to HomeBase
└── Health reset to full
```

## Testing

### Test Health Persistence
1. Start a battle and take damage
2. Return to explore map
3. Verify health is maintained
4. Start another battle
5. Verify health continues from previous value

### Test Post-Battle Healing
1. Win a battle with low health
2. Verify healing is applied
3. Check that health increased by post-battle healing amount

### Test Death Sequence
1. Lose a battle or take fatal damage
2. Verify death message appears
3. Verify automatic return to home base
4. Verify health is reset to full

### Test Save/Load
1. Take damage and save game
2. Quit and reload
3. Verify health is restored to saved value

## Troubleshooting

### PlayerHealthManager Not Found
- Ensure SceneSetupHelper is creating it
- Check that it's not being destroyed
- Verify DontDestroyOnLoad is set

### Health Not Persisting
- Check that PlayerHealthManager exists
- Verify health is being set correctly
- Check SaveSystem integration

### Death Sequence Not Working
- Ensure DeathMessageUI is set up correctly
- Check that death events are firing
- Verify scene transition logic

### Battle Outcomes Not Working
- Check BattleManager integration
- Verify enemy health checking
- Ensure scene names are correct

## Integration Notes

- The system automatically integrates with existing battle mechanics
- No changes required to card effects or damage calculations
- Health display is optional and can be added to any scene
- Death message UI is optional and falls back to console messages
- The system is designed to work with or without UI elements

## Future Enhancements

- Health potions and healing items
- Different healing amounts based on battle difficulty
- Health regeneration over time
- Health-based difficulty scaling
- Achievement system integration
