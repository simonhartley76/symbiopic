using UnityEngine;

/// <summary>
/// Add this component to any scene to configure GameLogger via Inspector.
/// Place on a GameObject that persists (or in each scene).
/// </summary>
public class GameLoggerSettings : MonoBehaviour
{
    [Header("Master Controls")]
    [Tooltip("Master toggle - disable to silence all logs")]
    public bool enableLogging = true;

    [Tooltip("Minimum log level to display")]
    public GameLogger.LogLevel minimumLevel = GameLogger.LogLevel.Info;

    [Header("Quick Presets")]
    [Tooltip("Apply a preset configuration on start")]
    public LogPreset preset = LogPreset.Normal;

    public enum LogPreset
    {
        Custom,      // Use manual settings below
        Verbose,     // Show everything
        Normal,      // Info and above
        Quiet,       // Warnings and errors only
        Silent,      // No logs
        BattleDebug, // Battle/Cards/Enemy only
        MapDebug,    // Map/Energy only
        UIDebug      // UI/Cards/Deck only
    }

    [Header("Category Filters (Custom preset only)")]
    public bool logBattle = true;
    public bool logCards = true;
    public bool logDeck = true;
    public bool logMap = true;
    public bool logUI = true;
    public bool logSave = true;
    public bool logEnergy = true;
    public bool logHealth = true;
    public bool logEnemy = true;
    public bool logFungus = true;
    public bool logScene = true;

    [Header("Runtime Controls")]
    [Tooltip("Apply changes at runtime by clicking this")]
    public bool applyChanges = false;

    private void Awake()
    {
        ApplySettings();
    }

    private void OnValidate()
    {
        // Apply changes when toggled in inspector during play mode
        if (applyChanges && Application.isPlaying)
        {
            ApplySettings();
            applyChanges = false;
        }
    }

    [ContextMenu("Apply Settings Now")]
    public void ApplySettings()
    {
        // Apply preset first
        switch (preset)
        {
            case LogPreset.Verbose:
                GameLogger.SetVerboseMode();
                return;
            case LogPreset.Normal:
                GameLogger.SetNormalMode();
                return;
            case LogPreset.Quiet:
                GameLogger.SetQuietMode();
                return;
            case LogPreset.Silent:
                GameLogger.SetSilentMode();
                return;
            case LogPreset.BattleDebug:
                GameLogger.SetBattleDebugMode();
                return;
            case LogPreset.MapDebug:
                GameLogger.SetMapDebugMode();
                return;
            case LogPreset.UIDebug:
                GameLogger.SetUIDebugMode();
                return;
            case LogPreset.Custom:
            default:
                // Apply custom settings
                break;
        }

        // Custom settings
        GameLogger.EnableLogging = enableLogging;
        GameLogger.MinimumLevel = minimumLevel;

        // Apply category filters
        SetCategory(GameLogger.LogCategory.Battle, logBattle);
        SetCategory(GameLogger.LogCategory.Cards, logCards);
        SetCategory(GameLogger.LogCategory.Deck, logDeck);
        SetCategory(GameLogger.LogCategory.Map, logMap);
        SetCategory(GameLogger.LogCategory.UI, logUI);
        SetCategory(GameLogger.LogCategory.Save, logSave);
        SetCategory(GameLogger.LogCategory.Energy, logEnergy);
        SetCategory(GameLogger.LogCategory.Health, logHealth);
        SetCategory(GameLogger.LogCategory.Enemy, logEnemy);
        SetCategory(GameLogger.LogCategory.Fungus, logFungus);
        SetCategory(GameLogger.LogCategory.Scene, logScene);

        Debug.Log($"[GameLogger] Custom settings applied - Logging: {enableLogging}, Level: {minimumLevel}");
    }

    private void SetCategory(GameLogger.LogCategory category, bool enabled)
    {
        if (enabled)
            GameLogger.EnableCategory(category);
        else
            GameLogger.DisableCategory(category);
    }

    #region Context Menu Shortcuts

    [ContextMenu("Preset: Verbose (All Logs)")]
    private void SetVerbose() { preset = LogPreset.Verbose; ApplySettings(); }

    [ContextMenu("Preset: Normal")]
    private void SetNormal() { preset = LogPreset.Normal; ApplySettings(); }

    [ContextMenu("Preset: Quiet (Warnings Only)")]
    private void SetQuiet() { preset = LogPreset.Quiet; ApplySettings(); }

    [ContextMenu("Preset: Silent (No Logs)")]
    private void SetSilent() { preset = LogPreset.Silent; ApplySettings(); }

    [ContextMenu("Preset: Battle Debug")]
    private void SetBattleDebug() { preset = LogPreset.BattleDebug; ApplySettings(); }

    [ContextMenu("Preset: Map Debug")]
    private void SetMapDebug() { preset = LogPreset.MapDebug; ApplySettings(); }

    [ContextMenu("Preset: UI Debug")]
    private void SetUIDebug() { preset = LogPreset.UIDebug; ApplySettings(); }

    #endregion
}
