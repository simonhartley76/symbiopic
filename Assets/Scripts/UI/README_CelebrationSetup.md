# Battle Celebration UI Setup Guide

## Overview
The `BattleCelebrationUI` component provides a celebration overlay that appears when a battle ends (victory or defeat).

## Setup Instructions

### 1. Create the Celebration UI GameObject
1. In your battle scene, create a new GameObject named "BattleCelebrationUI"
2. Add the `BattleCelebrationUI` script component to it

### 2. Create the UI Hierarchy
Create the following UI hierarchy under the BattleCelebrationUI GameObject:

```
BattleCelebrationUI (BattleCelebrationUI script)
├── CelebrationPanel (GameObject)
│   ├── BackgroundOverlay (Image)
│   ├── CelebrationText (TextMeshProUGUI)
│   ├── ContinueButton (Button)
│   │   └── Text (TextMeshProUGUI)
│   ├── VictoryParticles (GameObject - optional)
│   └── DefeatParticles (GameObject - optional)
```

### 3. Configure the Components

#### BackgroundOverlay (Image)
- Set the color to black with alpha 0.8
- Set the RectTransform to stretch and fill the entire screen
- Set the Image type to "Simple"

#### CelebrationText (TextMeshProUGUI)
- Set font size to 72 or larger
- Set text alignment to center
- Set text to "VICTORY!" or "DEFEAT!" (will be overridden by script)
- Position in the center of the screen

#### ContinueButton (Button)
- Set the button text to "Continue"
- Position below the celebration text
- Initially set to inactive (script will activate it)

#### VictoryParticles / DefeatParticles (Optional)
- Add Particle System components for visual effects
- Set to inactive by default
- Script will activate the appropriate one

### 4. Connect to BattleManager
1. Select the BattleManager GameObject in your scene
2. In the inspector, find the "Celebration UI" field under the "Celebration UI" header
3. Drag the BattleCelebrationUI GameObject to this field

### 5. Customization
You can customize the following in the BattleCelebrationUI inspector:
- **Fade In Duration**: How long the overlay takes to fade in (default: 0.5s)
- **Celebration Duration**: How long to show the celebration before showing continue button (default: 2s)
- **Fade Out Duration**: How long the overlay takes to fade out (default: 0.5s)
- **Victory Message**: Text shown on victory (default: "VICTORY!")
- **Defeat Message**: Text shown on defeat (default: "DEFEAT!")
- **Victory Color**: Color of victory text (default: Green)
- **Defeat Color**: Color of defeat text (default: Red)

## How It Works
1. When a battle ends, the BattleManager calls `ShowVictory()` or `ShowDefeat()`
2. The celebration overlay fades in with the appropriate message
3. After the celebration duration, a continue button appears
4. When clicked, the overlay fades out and calls `OnCelebrationComplete`
5. You can handle the completion event in BattleManager to transition to the next scene

## Example Scene Transition
In the `OnCelebrationComplete()` method in BattleManager, you can add:
```csharp
private void OnCelebrationComplete()
{
    // Example: Return to map scene
    UnityEngine.SceneManagement.SceneManager.LoadScene("05_ExploreMap");
}
``` 