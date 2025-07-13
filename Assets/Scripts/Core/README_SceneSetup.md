# Scene Management Setup Guide

This guide will help you set up the scene management system for your Unity game with the three scenes: IntroStart, HomeBase, and ExploreMap.

## Overview

The scene management system provides:
- **IntroStart** → **HomeBase**: Start new game
- **HomeBase** → **ExploreMap**: Go exploring
- **ExploreMap** → **HomeBase**: Return to base
- **Any Scene** → **Quit**: Save and quit or quit without saving
- **Any Scene** → **IntroStart**: Restart game (clears save data)

## Required Scripts

The following scripts have been created/updated:

1. **SceneController.cs** - Central scene management
2. **IntroStartUI.cs** - Updated with new navigation
3. **HomeBaseUI.cs** - Updated with navigation buttons
4. **ExploreMapUI.cs** - New UI controller for ExploreMap
5. **SceneSetupHelper.cs** - Helper for automatic manager setup

## Setup Instructions

### Step 1: Add SceneController to Your Scenes

For each scene (IntroStart, HomeBase, ExploreMap), you need to ensure the SceneController exists:

**Option A: Automatic Setup (Recommended)**
1. Create an empty GameObject in each scene
2. Add the `SceneSetupHelper` component to it
3. The helper will automatically create the SceneController and other required managers

**Option B: Manual Setup**
1. Create an empty GameObject named "SceneController"
2. Add the `SceneController` component to it
3. The GameObject will persist across scenes (DontDestroyOnLoad)

### Step 2: Set Up IntroStart Scene

1. Ensure your IntroStart scene has:
   - Start Game button (assigned to `startButton` in IntroStartUI)
   - Quit button (assigned to `quitButton` in IntroStartUI)
   - Optional: Load Game button (assigned to `loadGameButton` in IntroStartUI)

2. The IntroStartUI script will handle:
   - Starting a new game (goes to HomeBase)
   - Loading a saved game (goes to HomeBase)
   - Quitting the game

### Step 3: Set Up HomeBase Scene

1. Ensure your HomeBase scene has the existing UI elements plus:
   - **Explore Map** button (assign to `exploreMapButton` in HomeBaseUI)
   - **Save & Quit** button (assign to `saveAndQuitButton` in HomeBaseUI)
   - **Restart** button (assign to `restartButton` in HomeBaseUI)

2. The HomeBaseUI script will handle:
   - Going to ExploreMap
   - Saving and quitting
   - Restarting the game (goes back to IntroStart)

### Step 4: Set Up ExploreMap Scene

1. Create UI elements for the ExploreMap scene:
   - **Return to HomeBase** button (assign to `returnToHomeBaseButton` in ExploreMapUI)
   - **Save & Quit** button (assign to `saveAndQuitButton` in ExploreMapUI)
   - **Restart** button (assign to `restartButton` in ExploreMapUI)
   - Optional: Energy display text (assign to `energyText`)
   - Optional: Chapter display text (assign to `chapterText`)
   - Optional: Location display text (assign to `locationText`)
   - Optional: Status display text (assign to `statusText`)

2. Add the `ExploreMapUI` component to a GameObject in the scene

### Step 5: Verify Build Settings

Ensure all three scenes are in the Build Settings:
1. File → Build Settings
2. Add all three scenes:
   - Assets/Scenes/IntroStart.unity
   - Assets/Scenes/HomeBase.unity
   - Assets/Scenes/ExploreMap.unity
3. Make sure IntroStart is set as the first scene (index 0)

## Scene Flow

```
IntroStart
├── Start Game → HomeBase
├── Load Game → HomeBase (with saved data)
└── Quit → Exit Game

HomeBase
├── Explore Map → ExploreMap
├── Save & Quit → Save + Exit Game
└── Restart → IntroStart (clear save data)

ExploreMap
├── Return to HomeBase → HomeBase
├── Save & Quit → Save + Exit Game
└── Restart → IntroStart (clear save data)
```

## Save System Integration

The scene management system integrates with your existing SaveSystem:
- **Save & Quit**: Saves current progress before exiting
- **Restart**: Clears all save data before returning to IntroStart
- **Load Game**: Loads saved progress when starting from IntroStart

## Testing the Setup

1. Start the game from IntroStart scene
2. Click "Start Game" → should go to HomeBase
3. Click "Explore Map" → should go to ExploreMap
4. Click "Return to HomeBase" → should go back to HomeBase
5. Click "Save & Quit" → should save and exit
6. Restart the game and test "Load Game" functionality

## Troubleshooting

### SceneController Not Found
- Ensure SceneController exists in the scene
- Check that SceneSetupHelper is creating it properly
- Verify the SceneController has DontDestroyOnLoad set

### Buttons Not Working
- Check that button references are assigned in the inspector
- Verify the UI scripts are attached to GameObjects
- Check the console for error messages

### Save/Load Issues
- Ensure SaveSystem is working properly
- Check that GameManager, EnergyManager, and PlayerDeckManager exist
- Verify PlayerPrefs permissions

## Additional Features

The system supports:
- Transition delays for smooth scene changes
- Loading state management (prevents multiple scene loads)
- Comprehensive logging for debugging
- Optional UI elements for game status display

## Customization

You can customize:
- Transition delay time in SceneController
- Scene names in SceneController inspector
- UI layout and styling
- Additional navigation options

## Notes

- The SceneController uses DontDestroyOnLoad to persist across scenes
- All managers (GameManager, EnergyManager, etc.) should also use DontDestroyOnLoad
- The system prevents multiple scene loads simultaneously
- Save data is automatically cleared when restarting the game 