using UnityEngine;

/// <summary>
/// Simple setup script to initialize the ConqueredTileManager
/// Attach this to any GameObject in your Explore Map scene
/// </summary>
public class ConqueredTileManagerSetup : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private bool createManagerOnStart = true;
    
    private void Start()
    {
        if (createManagerOnStart)
        {
            // Ensure ConqueredTileManager exists
            if (ConqueredTileManager.Instance == null)
            {
                GameObject managerObj = new GameObject("ConqueredTileManager");
                managerObj.AddComponent<ConqueredTileManager>();
                Debug.Log("[ConqueredTileManagerSetup] Created ConqueredTileManager");
            }
            else
            {
                Debug.Log("[ConqueredTileManagerSetup] ConqueredTileManager already exists");
                
                // If the manager already exists, it means we're returning to a scene
                // Trigger a refresh to re-initialize for the new scene
                StartCoroutine(RefreshManagerOnSceneReturn());
            }
        }
    }
    
    /// <summary>
    /// Coroutine to refresh the manager when returning to a scene
    /// This ensures conquered tiles are properly displayed
    /// </summary>
    private System.Collections.IEnumerator RefreshManagerOnSceneReturn()
    {
        // Wait for the scene to fully load
        yield return new WaitForEndOfFrame();
        yield return new WaitForSeconds(0.1f); // Small delay for good measure
        
        Debug.Log("[ConqueredTileManagerSetup] Triggering manager refresh for scene return...");
        
        // Trigger the force refresh on the existing manager
        if (ConqueredTileManager.Instance != null)
        {
            ConqueredTileManager.Instance.ForceRefreshOnSceneReturn();
        }
        else
        {
            Debug.LogWarning("[ConqueredTileManagerSetup] Manager instance is null during refresh!");
        }
    }
}
