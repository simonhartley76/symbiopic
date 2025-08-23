using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Central controller for managing scene transitions and game flow
/// </summary>
public class SceneController : MonoBehaviour
{
    public static SceneController Instance { get; private set; }
    
    [Header("Scene Names")]
    [SerializeField] private string introStartSceneName = "01_IntroStart";
    [SerializeField] private string homeBaseSceneName = "02_HomeBase";
    [SerializeField] private string exploreMapSceneName = "05_ExploreMap";
    
    [Header("Transition Settings")]
    [SerializeField] private float transitionDelay = 0.5f;
    
    private bool isLoadingScene = false;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("[SceneController] Initialized as singleton");
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    /// <summary>
    /// Start a new game from IntroStart
    /// </summary>
    public void StartNewGame()
    {
        if (isLoadingScene) return;
        
        Debug.Log("[SceneController] Starting new game...");
        
        // Clear all save data first
        SaveSystem.ClearSaveData();
        
        // Reset all managers to their initial state
        ResetAllManagersToNewGame();
        
        LoadScene(homeBaseSceneName);
    }
    
    /// <summary>
    /// Continue the last game (load saved progress)
    /// </summary>
    public void ContinueGame()
    {
        if (isLoadingScene) return;
        
        Debug.Log("[SceneController] Continuing last game...");
        
        // Check if there's saved progress
        if (SaveSystem.HasSavedProgress())
        {
            int savedChapter = SaveSystem.GetSavedChapter();
            Debug.Log($"[SceneController] Found saved progress for chapter {savedChapter}");
        }
        else
        {
            Debug.Log("[SceneController] No saved progress found, will start fresh");
        }
        
        // Don't try to load progress here - the scene will handle it when managers are ready
        // Just load the scene and let HomeBaseUI.LoadSavedProgress() handle the actual loading
        
        LoadScene(homeBaseSceneName);
    }
    
    /// <summary>
    /// Load a saved game
    /// </summary>
    public void LoadSavedGame()
    {
        if (isLoadingScene) return;
        
        Debug.Log("[SceneController] Loading saved game...");
        
        // Check if there's saved progress
        if (SaveSystem.HasSavedProgress())
        {
            int savedChapter = SaveSystem.GetSavedChapter();
            Debug.Log($"[SceneController] Found saved progress for chapter {savedChapter}");
        }
        else
        {
            Debug.Log("[SceneController] No saved progress found, will start fresh");
        }
        
        // Don't try to load progress here - the scene will handle it when managers are ready
        // Just load the scene and let HomeBaseUI.LoadSavedProgress() handle the actual loading
        
        LoadScene(homeBaseSceneName);
    }
    
    /// <summary>
    /// Go to HomeBase from any scene
    /// </summary>
    public void GoToHomeBase()
    {
        if (isLoadingScene) return;
        
        Debug.Log("[SceneController] Going to HomeBase...");
        LoadScene(homeBaseSceneName);
    }
    
    /// <summary>
    /// Go to ExploreMap from HomeBase
    /// </summary>
    public void GoToExploreMap()
    {
        if (isLoadingScene) return;
        
        Debug.Log("[SceneController] Going to ExploreMap...");
        
        // Save progress before transitioning to preserve current game state
        SaveSystem.SaveProgress();
        
        LoadScene(exploreMapSceneName);
    }
    
    /// <summary>
    /// Return to IntroStart (for restart functionality)
    /// </summary>
    public void ReturnToIntroStart()
    {
        if (isLoadingScene) return;
        
        Debug.Log("[SceneController] Returning to IntroStart...");
        SaveSystem.ClearSaveData(); // Clear save data when restarting
        LoadScene(introStartSceneName);
    }
    
    /// <summary>
    /// Save and quit the game
    /// </summary>
    public void SaveAndQuit()
    {
        if (isLoadingScene) return;
        
        Debug.Log("[SceneController] Saving and quitting...");
        SaveSystem.SaveProgress();
        QuitGame();
    }
    
    /// <summary>
    /// Quit without saving
    /// </summary>
    public void QuitWithoutSaving()
    {
        if (isLoadingScene) return;
        
        Debug.Log("[SceneController] Quitting without saving...");
        QuitGame();
    }
    
    /// <summary>
    /// Restart the game (clear save data and go to intro)
    /// </summary>
    public void RestartGame()
    {
        if (isLoadingScene) return;
        
        Debug.Log("[SceneController] Restarting game...");
        SaveSystem.ClearSaveData();
        LoadScene(introStartSceneName);
    }
    
    /// <summary>
    /// Load a specific scene with transition
    /// </summary>
    private void LoadScene(string sceneName)
    {
        if (isLoadingScene) return;
        
        isLoadingScene = true;
        Debug.Log($"[SceneController] Loading scene: {sceneName}");
        
        // Store the scene to load and add a small delay for transition effect
        sceneToLoad = sceneName;
        Invoke(nameof(PerformSceneLoad), transitionDelay);
    }
    
    private string sceneToLoad = "";
    
    private void PerformSceneLoad()
    {
        if (string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.LogError("[SceneController] No scene to load specified!");
            isLoadingScene = false;
            return;
        }
        
        Debug.Log($"[SceneController] Loading scene: {sceneToLoad}");
        SceneManager.LoadScene(sceneToLoad);
        sceneToLoad = "";
        isLoadingScene = false;
    }
    
    /// <summary>
    /// Quit the game
    /// </summary>
    private void QuitGame()
    {
        Debug.Log("[SceneController] Quitting game...");
        
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    
    /// <summary>
    /// Check if a scene is currently loading
    /// </summary>
    public bool IsLoadingScene => isLoadingScene;
    
    /// <summary>
    /// Get the current scene name
    /// </summary>
    public string GetCurrentSceneName()
    {
        return SceneManager.GetActiveScene().name;
    }

    /// <summary>
    /// Reset all managers to their initial state for a new game
    /// </summary>
    private void ResetAllManagersToNewGame()
    {
        Debug.Log("[SceneController] Resetting all managers to new game state...");
        
        // Reset PlayerDeckManager
        if (PlayerDeckManager.Instance != null)
        {
            PlayerDeckManager.Instance.ResetToNewGame();
        }
        
        // Reset EnergyManager
        if (EnergyManager.Instance != null)
        {
            EnergyManager.Instance.ResetToNewGame();
        }
        
        // Reset PlayerHealthManager
        if (PlayerHealthManager.Instance != null)
        {
            PlayerHealthManager.Instance.ResetToNewGame();
        }
        
        // Reset GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartChapter(1); // Start from chapter 1
        }
        
        // Reset CardUIManager
        if (CardUIManager.Instance != null)
        {
            CardUIManager.Instance.ResetToNewGame();
        }
        
        // Reset CardSetupManager
        var cardSetupManager = FindFirstObjectByType<CardSetupManager>();
        if (cardSetupManager != null)
        {
            cardSetupManager.ResetToNewGame();
        }
        
        // Clear conquered tiles
        if (ConqueredTileManager.Instance != null)
        {
            ConqueredTileManager.Instance.ClearConqueredTiles();
        }
        
        // Clear BattleContext
        BattleContext.Clear();
        
        Debug.Log("[SceneController] All managers reset to new game state.");
    }
} 