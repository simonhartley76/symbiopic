using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// Centralized logging utility with runtime toggle and category filtering.
/// Usage: GameLogger.Log(LogCategory.Battle, "Player dealt 5 damage");
/// </summary>
public static class GameLogger
{
    // Master toggle - set via GameLoggerSettings in scene or code
    public static bool EnableLogging = true;

    // Minimum level to display (Verbose shows all, Error shows only errors)
    public static LogLevel MinimumLevel = LogLevel.Info;

    // Category filters - disabled categories won't log
    private static HashSet<LogCategory> _disabledCategories = new HashSet<LogCategory>();

    public enum LogLevel
    {
        Verbose = 0,  // Everything, including spam
        Info = 1,     // General info
        Warning = 2,  // Warnings only
        Error = 3,    // Errors only
        None = 99     // Disable all logging
    }

    [Flags]
    public enum LogCategory
    {
        None = 0,
        Battle = 1 << 0,
        Cards = 1 << 1,
        Deck = 1 << 2,
        Map = 1 << 3,
        UI = 1 << 4,
        Save = 1 << 5,
        Energy = 1 << 6,
        Health = 1 << 7,
        Enemy = 1 << 8,
        Fungus = 1 << 9,
        Scene = 1 << 10,
        All = ~0
    }

    #region Category Management

    public static void EnableCategory(LogCategory category)
    {
        _disabledCategories.Remove(category);
    }

    public static void DisableCategory(LogCategory category)
    {
        _disabledCategories.Add(category);
    }

    public static void EnableAllCategories()
    {
        _disabledCategories.Clear();
    }

    public static void DisableAllCategories()
    {
        foreach (LogCategory cat in Enum.GetValues(typeof(LogCategory)))
        {
            if (cat != LogCategory.None && cat != LogCategory.All)
                _disabledCategories.Add(cat);
        }
    }

    /// <summary>
    /// Enable only specific categories, disable all others
    /// Usage: GameLogger.SetOnlyCategories(LogCategory.Battle, LogCategory.Cards);
    /// </summary>
    public static void SetOnlyCategories(params LogCategory[] categories)
    {
        DisableAllCategories();
        foreach (var cat in categories)
        {
            _disabledCategories.Remove(cat);
        }
    }

    public static bool IsCategoryEnabled(LogCategory category)
    {
        return !_disabledCategories.Contains(category);
    }

    #endregion

    #region Logging Methods

    /// <summary>
    /// Log with category and level. Default level is Info.
    /// </summary>
    public static void Log(LogCategory category, string message, LogLevel level = LogLevel.Info)
    {
        if (!ShouldLog(category, level)) return;

        string prefix = $"[{category}]";
        Debug.Log($"{prefix} {message}");
    }

    /// <summary>
    /// Verbose log - for detailed debugging, usually disabled
    /// </summary>
    public static void LogVerbose(LogCategory category, string message)
    {
        Log(category, message, LogLevel.Verbose);
    }

    /// <summary>
    /// Warning log - always shows unless category disabled
    /// </summary>
    public static void LogWarning(LogCategory category, string message)
    {
        if (!ShouldLog(category, LogLevel.Warning)) return;

        string prefix = $"[{category}]";
        Debug.LogWarning($"{prefix} {message}");
    }

    /// <summary>
    /// Error log - always shows (ignores level filter, respects master toggle)
    /// </summary>
    public static void LogError(LogCategory category, string message)
    {
        if (!EnableLogging) return;
        // Errors always show regardless of category/level

        string prefix = $"[{category}]";
        Debug.LogError($"{prefix} {message}");
    }

    /// <summary>
    /// Quick log without category (uses None category)
    /// </summary>
    public static void Log(string message)
    {
        Log(LogCategory.None, message);
    }

    private static bool ShouldLog(LogCategory category, LogLevel level)
    {
        if (!EnableLogging) return false;
        if (level < MinimumLevel) return false;
        if (_disabledCategories.Contains(category)) return false;
        return true;
    }

    #endregion

    #region Preset Configurations

    /// <summary>
    /// Show all logs (development mode)
    /// </summary>
    public static void SetVerboseMode()
    {
        EnableLogging = true;
        MinimumLevel = LogLevel.Verbose;
        EnableAllCategories();
        Debug.Log("[GameLogger] Verbose mode enabled - showing all logs");
    }

    /// <summary>
    /// Show only important logs (normal development)
    /// </summary>
    public static void SetNormalMode()
    {
        EnableLogging = true;
        MinimumLevel = LogLevel.Info;
        EnableAllCategories();
        Debug.Log("[GameLogger] Normal mode enabled - showing Info and above");
    }

    /// <summary>
    /// Show only warnings and errors (quiet mode)
    /// </summary>
    public static void SetQuietMode()
    {
        EnableLogging = true;
        MinimumLevel = LogLevel.Warning;
        EnableAllCategories();
        Debug.Log("[GameLogger] Quiet mode enabled - showing Warnings and Errors only");
    }

    /// <summary>
    /// Disable all logging
    /// </summary>
    public static void SetSilentMode()
    {
        EnableLogging = false;
        Debug.Log("[GameLogger] Silent mode enabled - all logging disabled");
    }

    /// <summary>
    /// Focus on battle debugging only
    /// </summary>
    public static void SetBattleDebugMode()
    {
        EnableLogging = true;
        MinimumLevel = LogLevel.Verbose;
        SetOnlyCategories(LogCategory.Battle, LogCategory.Cards, LogCategory.Enemy);
        Debug.Log("[GameLogger] Battle debug mode - showing Battle, Cards, Enemy only");
    }

    /// <summary>
    /// Focus on map/exploration debugging only
    /// </summary>
    public static void SetMapDebugMode()
    {
        EnableLogging = true;
        MinimumLevel = LogLevel.Verbose;
        SetOnlyCategories(LogCategory.Map, LogCategory.Energy);
        Debug.Log("[GameLogger] Map debug mode - showing Map, Energy only");
    }

    /// <summary>
    /// Focus on UI debugging only
    /// </summary>
    public static void SetUIDebugMode()
    {
        EnableLogging = true;
        MinimumLevel = LogLevel.Verbose;
        SetOnlyCategories(LogCategory.UI, LogCategory.Cards, LogCategory.Deck);
        Debug.Log("[GameLogger] UI debug mode - showing UI, Cards, Deck only");
    }

    #endregion
}
