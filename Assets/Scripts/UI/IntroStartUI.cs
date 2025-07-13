using UnityEngine;
using UnityEngine.UI;

public class IntroStartUI : MonoBehaviour
{
    [SerializeField] private Button startButton;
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
        
        if (quitButton == null)
        {
            Debug.LogError("[IntroStartUI] Quit button reference is missing!");
            return;
        }

        startButton.onClick.AddListener(OnStartGame);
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
        Debug.Log("[IntroStartUI] Start game button clicked.");
        if (SceneController.Instance != null)
        {
            SceneController.Instance.StartNewGame();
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
