using UnityEngine;
using UnityEngine.UI;

public class IntroStartUI : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button newGameButton; // NEW: Button to start a completely fresh game
    [SerializeField] private Button quitButton;
    [SerializeField] private Button loadGameButton; // Optional: for loading saved games

    private void Start()
    {
        Debug.Log("[IntroStartUI] Initializing...");
        
        if (startButton == null)
        {
            Debug.LogError("[IntroStartUI] Start button reference is missing!");
            return;
        }
        
        if (newGameButton == null)
        {
            Debug.LogError("[IntroStartUI] New Game button reference is missing!");
            return;
        }
        
        if (quitButton == null)
        {
            Debug.LogError("[IntroStartUI] Quit button reference is missing!");
            return;
        }

        startButton.onClick.AddListener(OnStartGame);
        newGameButton.onClick.AddListener(OnNewGame); // NEW: Wire up New Game button
        quitButton.onClick.AddListener(OnQuit);
        
        // Set up load game button if it exists
        if (loadGameButton != null)
        {
            loadGameButton.onClick.AddListener(OnLoadGame);
        }
        
        Debug.Log("[IntroStartUI] Initialization complete.");
    }

    private void OnStartGame()
    {
        Debug.Log("[IntroStartUI] Start game button clicked - continuing last game.");
        if (SceneController.Instance != null)
        {
            SceneController.Instance.ContinueGame(); // NEW: Continue last game instead of starting new
        }
        else
        {
            Debug.LogError("[IntroStartUI] SceneController not found!");
        }
    }

    // NEW: Method for starting a completely fresh game
    private void OnNewGame()
    {
        Debug.Log("[IntroStartUI] New Game button clicked - starting brand new game.");
        if (SceneController.Instance != null)
        {
            SceneController.Instance.StartNewGame(); // This will clear all save data
        }
        else
        {
            Debug.LogError("[IntroStartUI] SceneController not found!");
        }
    }

    private void OnLoadGame()
    {
        Debug.Log("[IntroStartUI] Load game button clicked.");
        if (SceneController.Instance != null)
        {
            SceneController.Instance.LoadSavedGame();
        }
        else
        {
            Debug.LogError("[IntroStartUI] SceneController not found!");
        }
    }

    private void OnQuit()
    {
        Debug.Log("[IntroStartUI] Quit button clicked.");
        if (SceneController.Instance != null)
        {
            SceneController.Instance.QuitWithoutSaving();
        }
        else
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}
