using UnityEngine;

/// <summary>
/// Manages the game state, including chapter progression, save points, and respawn logic.
/// </summary>
public class GameManager : MonoBehaviour {
    public static GameManager Instance { get; private set; }
    
    public int currentChapter { get; private set; } = 1;
    private Vector3 lastSavePoint;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartChapter(int chapter) 
    {
        currentChapter = chapter;
        // TODO: Load chapter-specific content
        Debug.Log($"Starting Chapter {chapter}");
    }
    
    public void OnReachSavePoint() 
    {
        // TODO: Save game state
        Debug.Log("Game saved at checkpoint");
    }
    
    public void RespawnAtStart() 
    {
        // TODO: Implement respawn logic
        Debug.Log("Respawning at start point");
    }
}
