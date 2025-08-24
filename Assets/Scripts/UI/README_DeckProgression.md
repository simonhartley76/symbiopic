# Deck Progression System & UI Fixes

## Overview
This update implements a progressive deck size system and fixes several UI issues in the HomeBase scene.

## New Features

### 1. Progressive Deck Size System
- **Starting Deck Size**: 12 cards (reduced from 25)
- **Maximum Deck Size**: 25 cards
- **Progression**: Deck size increases by 2 cards every 3 games completed
- **Benefits**: 
  - Easier to manage starting deck
  - Sense of progression as player improves
  - Prevents overwhelming new players

### 2. Improved Deck Display
- **Scroll View**: Horizontal scrolling for decks larger than 6 cards
- **Better Layout**: Cards arranged in rows with proper spacing
- **Visual Feedback**: Clear indication of deck size and progression

### 3. Enhanced Card Selection
- **Fixed Dragging**: Improved drag detection and state management
- **Better Selection**: Single card selection with visual feedback
- **Consistent Behavior**: Cards respond reliably to clicks and drags

## Technical Changes

### PlayerDeckManager.cs
- Added `startingDeckSize`, `maxDeckSize`, `currentDeckSize` fields
- Added `gamesPlayed`, `deckSizeIncreaseThreshold`, `deckSizeIncreaseAmount` fields
- New methods:
  - `MarkGameCompleted()`: Increments game counter and potentially increases deck size
  - `AddMoreCardsToDeck()`: Adds cards when deck size increases
  - `ResetDeckSize()`: Resets to starting size for new games

### HomeBaseUI.cs
- Added scroll view support for deck container
- Improved card selection and dragging logic
- Added deck progression display
- Better error handling and logging

### CardUI.cs
- Simplified pointer event handling
- Fixed `isDragging` flag logic
- Improved drag state management

## Usage

### For Players
1. **Starting**: Begin with 12 cards (manageable size)
2. **Progression**: Complete 3 games to increase deck size by 2
3. **Maximum**: Reach 25 cards after several successful game sessions
4. **Navigation**: Use horizontal scroll to view all cards in large decks

### For Developers
1. **Testing**: Use the test button to simulate game completion
2. **Customization**: Adjust progression values in PlayerDeckManager inspector
3. **Integration**: Call `MarkGameCompleted()` when a game session ends

## Configuration
Adjust these values in the PlayerDeckManager inspector:
- `startingDeckSize`: Initial deck size (default: 12)
- `maxDeckSize`: Maximum deck size (default: 25)
- `deckSizeIncreaseThreshold`: Games needed for increase (default: 3)
- `deckSizeIncreaseAmount`: Cards added per increase (default: 2)

## Scene Setup
To use the scroll view functionality:
1. Add a ScrollRect component to the deck container
2. Create a content container inside the scroll view
3. Assign references in HomeBaseUI inspector:
   - `deckScrollView`: The ScrollRect component
   - `deckContentContainer`: The content transform
   - `deckProgressionText`: Text component to show progression

## Benefits
- **Better UX**: Manageable starting deck size
- **Progression**: Sense of advancement and growth
- **Performance**: Efficient card rendering and layout
- **Reliability**: Consistent card interaction behavior
- **Scalability**: System grows with player skill
