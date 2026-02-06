# Symbiopic - Code Cleanup Plan

## Executive Summary

The codebase contains **~1,256 Debug.Log statements** across **36 files**. Many are excessive, redundant, or leftover debugging artifacts. This document outlines a prioritized cleanup plan.

## Severity Levels

| Level | Action | Files |
|-------|--------|-------|
| CRITICAL | Remove/Refactor immediately | 3 files |
| HIGH | Refactor within sprint | 5 files |
| MEDIUM | Clean up when touching | 4 files |
| LOW | Optional optimization | Remaining |

---

## CRITICAL Priority Files

### 1. HomeBaseUI.cs (342 log statements)

**Location:** `Assets/Scripts/UI/HomeBaseUI.cs`

**Issues:**
- Excessive UI validation logging (10+ similar error messages)
- Test-related logs in production code
- Every UI interaction logged

**Examples of Redundant Logging:**
```csharp
// Pattern repeats for every UI field
Debug.LogError("[HomeBaseUI] Deck Container is not assigned!");
Debug.LogError("[HomeBaseUI] Hand Container is not assigned!");
Debug.LogError("[HomeBaseUI] Card Prefab is not assigned!");
// ... 10+ more identical patterns
```

**Recommended Fix:**
```csharp
// Before: 10+ separate error logs
Debug.LogError("[HomeBaseUI] Deck Container is not assigned!");
Debug.LogError("[HomeBaseUI] Hand Container is not assigned!");
// ...

// After: Single validation method
private bool ValidateReferences()
{
    var missing = new List<string>();
    if (deckContainer == null) missing.Add("Deck Container");
    if (handContainer == null) missing.Add("Hand Container");
    // ...
    if (missing.Count > 0)
    {
        Debug.LogError($"[HomeBaseUI] Missing: {string.Join(", ", missing)}");
        return false;
    }
    return true;
}
```

**Test Logs to Remove:**
```csharp
// DELETE these
Debug.LogWarning("[HomeBaseUI] No cards in deck to test selection with!");
Debug.Log("[HomeBaseUI] Card click detection test complete");
Debug.LogWarning("[HomeBaseUI] No cards found in deck to test!");
```

---

### 2. TilemapInteractionManager.cs (270 log statements)

**Location:** `Assets/Scripts/Map/TilemapInteractionManager.cs`

**Issues:**
- Every method call logged with prefix
- Excessive ContextMenu debug methods (30+)
- Component state logged repeatedly

**Examples:**
```csharp
// Every single method logs entry
Debug.Log("[TilemapInteractionManager] Awake called");
Debug.Log("[TilemapInteractionManager] Start called");
Debug.Log("[TilemapInteractionManager] OnEnable called");
Debug.Log("[TilemapInteractionManager] Update called");  // EVERY FRAME!
```

**ContextMenu Methods to Consider Moving:**
```csharp
[ContextMenu("Test Tile Selection")]
[ContextMenu("Test Interaction Setup")]
[ContextMenu("Debug All Interaction Issues")]
[ContextMenu("Debug Event System Issues")]
[ContextMenu("Debug Tilemap Rendering")]
[ContextMenu("Test Selection Positioning")]
[ContextMenu("Fine Tune Selection")]
[ContextMenu("Show Manual Fix Instructions")]
[ContextMenu("Check Why Tilemap Not Visible")]
[ContextMenu("Troubleshoot And Fix")]
// ... 20+ more
```

**Recommended Fix:**
1. Move ContextMenu methods to separate `TilemapDebugHelper.cs`
2. Wrap logs in `#if UNITY_EDITOR` or conditional flag
3. Remove frame-by-frame logging

```csharp
// Before
void Update()
{
    Debug.Log("[TilemapInteractionManager] Update called");
    // ...
}

// After
#if SYMBIOPIC_DEBUG
[System.Diagnostics.Conditional("UNITY_EDITOR")]
private void LogDebug(string message) => Debug.Log(message);
#endif
```

---

### 3. BattleManager.cs (114 log statements)

**Location:** `Assets/Scripts/Battle/BattleManager.cs`

**Issues:**
- Hardcoded test values with logging
- Every card action logged verbosely
- State changes over-documented

**Test Artifacts to Remove:**
```csharp
// DELETE - Hardcoded test values
Debug.Log("[BattleManager] Gave enemy 5 block for testing");
Debug.Log("[BattleManager] Cleared enemy block for testing");
```

**Verbose Action Logging:**
```csharp
// Before: Multiple logs per card play
Debug.Log($"[BattleManager] TryPlayCard called for {card.cardName}");
Debug.Log($"[BattleManager] Energy check: {currentEnergy} >= {card.energyCost}");
Debug.Log($"[BattleManager] Card limit check: {cardsPlayedThisRound} < {maxCardsPerRound}");
Debug.Log($"[BattleManager] Playing card: {card.cardName}");
Debug.Log($"[BattleManager] Energy deducted: {currentEnergy}");

// After: Single meaningful log
Debug.Log($"[Battle] Played {card.cardName} (Cost:{card.energyCost}, Energy:{currentEnergy})");
```

---

## HIGH Priority Files

### 4. PlayerDeckManager.cs (68 log statements)

**Location:** `Assets/Scripts/Managers/PlayerDeckManager.cs`

**Issues:**
- Deck operations over-logged
- Initialization details excessive

**Consolidation Example:**
```csharp
// Before
Debug.Log($"[PlayerDeckManager] Adding card to deck: {card.cardName}");
Debug.Log($"[PlayerDeckManager] Deck size is now: {currentDeck.Count}");
Debug.Log($"[PlayerDeckManager] Card successfully added");

// After
Debug.Log($"[Deck] +{card.cardName} (Total: {currentDeck.Count})");
```

---

### 5. CardUI.cs (45 log statements)

**Location:** `Assets/Scripts/UI/CardUI.cs`

**Issues:**
- Multiple logs per UI update
- Logging both before and after states

**Example:**
```csharp
// Before: 6 logs for one UpdateUI call
Debug.Log($"[CardUI] UpdateUI: Setting name text to: {cardData.cardName}");
Debug.Log($"[CardUI] UpdateUI: Setting description text to: {cardData.description}");
Debug.Log($"[CardUI] UpdateUI: Setting energy cost text to: {cardData.energyCost}");
Debug.Log($"[CardUI] UpdateUI: Setting power text to: {cardData.basePower}");
Debug.Log($"[CardUI] UpdateUI: Current icon: {cardData.icon != null}");
Debug.Log($"[CardUI] UpdateUI: Setting sprite to cardImage: {cardData.icon.name}");

// After: None in production, or single summary
#if UNITY_EDITOR
Debug.Log($"[CardUI] Updated: {cardData.cardName}");
#endif
```

---

### 6. ConqueredTileManager.cs (45 log statements)

**Location:** `Assets/Scripts/Map/ConqueredTileManager.cs`

**Issues:**
- State changes over-logged
- Save/load operations verbose

---

### 7. MapSetupOptimizer.cs (113 log statements)

**Location:** `Assets/Scripts/Map/MapSetupOptimizer.cs`

**Issues:**
- Many logs in ContextMenu debug methods
- Should be moved to editor-only script

---

### 8. MapTileInfoUI.cs (42 log statements)

**Location:** `Assets/Scripts/UI/MapTileInfoUI.cs`

**Issues:**
- Repetitive info display logs

---

## MEDIUM Priority Files

| File | Count | Issue |
|------|-------|-------|
| ExploreMapUI.cs | 24 | Warning spam for optionals |
| IntroStartUI.cs | 12 | Initialization verbose |
| PlayerHealthManager.cs | 19 | Every health change logged |
| SceneController.cs | ~15 | Scene transition logs |

---

## Recommended Cleanup Strategy

### Phase 1: Immediate (CRITICAL)

1. **Remove test artifacts** from BattleManager.cs
2. **Consolidate validation** in HomeBaseUI.cs
3. **Extract debug methods** from TilemapInteractionManager.cs to separate file

### Phase 2: Short-term (HIGH)

1. **Create logging utility** with conditional compilation:
```csharp
public static class GameLogger
{
    [System.Diagnostics.Conditional("UNITY_EDITOR")]
    public static void Log(string message) => Debug.Log(message);

    [System.Diagnostics.Conditional("UNITY_EDITOR")]
    public static void LogWarning(string message) => Debug.LogWarning(message);

    // Always log errors
    public static void LogError(string message) => Debug.LogError(message);
}
```

2. **Replace Debug.Log with GameLogger** across codebase

### Phase 3: Medium-term

1. **Add log levels** (Verbose, Info, Warning, Error)
2. **Add category filters** (Battle, Cards, Map, UI)
3. **Create editor window** for runtime log filtering

---

## Redundant Code Patterns Found

### 1. Duplicate Manager References

Some scripts cache the same singleton multiple times:
```csharp
// Found in multiple files
private PlayerDeckManager deckManager;
void Start() {
    deckManager = PlayerDeckManager.Instance;
}
// Later in same file
PlayerDeckManager.Instance.SomeMethod(); // Doesn't use cached reference
```

**Fix:** Consistently use cached reference or remove caching.

### 2. Duplicate Null Checks

```csharp
// Pattern found repeatedly
if (cardUI != null)
{
    if (cardUI.cardData != null)
    {
        if (cardUI.cardData.icon != null)
        {
            // actual logic
        }
    }
}
```

**Fix:** Use null-conditional operator:
```csharp
if (cardUI?.cardData?.icon != null)
{
    // actual logic
}
```

### 3. Legacy Code Coexistence

Found both old and new systems:
- `CardData.cs` (legacy) and `CardSO.cs` (current)
- `DeckManager.cs` (legacy) and `PlayerDeckManager.cs` (current)

**Recommendation:** Remove legacy systems if not used, or clearly mark as deprecated.

---

## Files to Review for Removal

| File | Reason |
|------|--------|
| `CardData.cs` | Superseded by CardSO |
| `DeckManager.cs` | Superseded by PlayerDeckManager |
| `CARD_DRAGGING_FIXES_SUMMARY.md` | Development notes, consider archiving |

---

## Estimated Effort

| Phase | Files | Est. Time |
|-------|-------|-----------|
| Phase 1 (Critical) | 3 | 2-3 hours |
| Phase 2 (High) | 5 | 3-4 hours |
| Phase 3 (Medium) | 4 | 2-3 hours |
| Logging Utility | 1 new | 1-2 hours |
| **Total** | **12+** | **8-12 hours** |

---

## Implementation Checklist

- [x] Remove test logs from BattleManager.cs ✓
- [x] Consolidate HomeBaseUI.cs validation ✓
- [x] Clean up CardUI.cs verbose logging ✓
- [ ] Extract TilemapInteractionManager debug methods
- [x] Create GameLogger utility class ✓ (Assets/Scripts/Core/GameLogger.cs)
- [x] Create GameLoggerSettings component ✓ (Assets/Scripts/Core/GameLoggerSettings.cs)
- [x] Replace Debug.Log calls with GameLogger (BattleManager, HomeBaseUI, CardUI) ✓
- [ ] Remove or deprecate legacy card systems
- [ ] Review and remove duplicate null checks
- [ ] Standardize singleton reference patterns

---

## GameLogger Migration Guide

The `GameLogger` system is now available at `Assets/Scripts/Core/GameLogger.cs`.

### Quick Start

1. **Add settings to your scene:**
   - Create empty GameObject named "LoggerSettings"
   - Add `GameLoggerSettings` component
   - Choose preset (Normal, Quiet, BattleDebug, etc.)

2. **Or configure via code:**
   ```csharp
   // In any script's Start() or Awake()
   GameLogger.SetNormalMode();     // Standard logging
   GameLogger.SetQuietMode();      // Warnings/errors only
   GameLogger.SetSilentMode();     // Disable all logs
   GameLogger.SetBattleDebugMode(); // Focus on battle
   ```

### Migration Examples

**Before → After conversions:**

```csharp
// BATTLE LOGS
// Before:
Debug.Log("[BattleManager] TryPlayCard called");
Debug.Log($"[BattleManager] Playing card: {card.cardName}");

// After:
GameLogger.Log(LogCategory.Battle, "TryPlayCard called");
GameLogger.Log(LogCategory.Battle, $"Playing: {card.cardName}");

// CARD LOGS
// Before:
Debug.Log($"[CardUI] UpdateUI: Setting name to {cardData.cardName}");

// After:
GameLogger.LogVerbose(LogCategory.Cards, $"Updated: {cardData.cardName}");

// MAP LOGS
// Before:
Debug.Log("[TilemapInteractionManager] Awake called");

// After:
GameLogger.LogVerbose(LogCategory.Map, "TilemapInteractionManager initialized");

// UI LOGS
// Before:
Debug.LogError("[HomeBaseUI] Deck Container is not assigned!");

// After:
GameLogger.LogError(LogCategory.UI, "Deck Container is not assigned!");

// HEALTH LOGS
// Before:
Debug.Log($"[PlayerHealthManager] Health: {current}/{max}");

// After:
GameLogger.Log(LogCategory.Health, $"HP: {current}/{max}");

// DECK LOGS
// Before:
Debug.Log($"[PlayerDeckManager] Added {card.cardName} to deck");

// After:
GameLogger.Log(LogCategory.Deck, $"+{card.cardName}");
```

### Log Levels

| Level | Use For | Example |
|-------|---------|---------|
| `Verbose` | Detailed debugging (usually disabled) | Method entry/exit, state dumps |
| `Info` | Normal operations | Card played, battle started |
| `Warning` | Potential issues | Missing optional component |
| `Error` | Actual problems | Required component missing |

```csharp
// Verbose - only shows when MinimumLevel = Verbose
GameLogger.LogVerbose(LogCategory.Battle, "Entering ResolveCard()");

// Info - default level, shows in Normal mode
GameLogger.Log(LogCategory.Battle, $"Played {card.cardName}");

// Warning - shows in Quiet mode and above
GameLogger.LogWarning(LogCategory.Battle, "No cards in hand");

// Error - always shows (unless master toggle off)
GameLogger.LogError(LogCategory.Battle, "Enemy reference is null!");
```

### Category Reference

| Category | Use For |
|----------|---------|
| `Battle` | Combat flow, damage, turns |
| `Cards` | Card display, effects |
| `Deck` | Deck operations, draws |
| `Map` | Tilemap, movement |
| `UI` | UI updates, interactions |
| `Save` | Save/load operations |
| `Energy` | Energy changes |
| `Health` | HP changes |
| `Enemy` | Enemy AI, intent |
| `Fungus` | Fungus modifications |
| `Scene` | Scene transitions |

### Runtime Filtering

```csharp
// Focus on specific categories
GameLogger.SetOnlyCategories(LogCategory.Battle, LogCategory.Cards);

// Disable noisy categories
GameLogger.DisableCategory(LogCategory.UI);

// Re-enable a category
GameLogger.EnableCategory(LogCategory.UI);

// Toggle all logging
GameLogger.EnableLogging = false;  // Silence everything
GameLogger.EnableLogging = true;   // Re-enable
```

### Bulk Migration Tips

Use Find & Replace in your IDE:

| Find | Replace |
|------|---------|
| `Debug.Log("[BattleManager]` | `GameLogger.Log(LogCategory.Battle,` |
| `Debug.Log("[CardUI]` | `GameLogger.LogVerbose(LogCategory.Cards,` |
| `Debug.Log("[PlayerDeckManager]` | `GameLogger.Log(LogCategory.Deck,` |
| `Debug.Log("[TilemapInteractionManager]` | `GameLogger.LogVerbose(LogCategory.Map,` |
| `Debug.Log("[HomeBaseUI]` | `GameLogger.LogVerbose(LogCategory.UI,` |
| `Debug.LogWarning(` | `GameLogger.LogWarning(LogCategory.None,` |
| `Debug.LogError(` | `GameLogger.LogError(LogCategory.None,` |

After replacing, add appropriate categories manually where `LogCategory.None` was used.
