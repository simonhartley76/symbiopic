using UnityEngine;

/// <summary>
/// Helper script to automatically set up required managers and controllers in scenes
/// </summary>
public class SceneSetupHelper : MonoBehaviour
{
    [Header("Manager Creation")]
    [SerializeField] private bool createSceneController = true;
    [SerializeField] private bool createGameManager = true;
    [SerializeField] private bool createEnergyManager = true;
    [SerializeField] private bool createPlayerDeckManager = true;
    [SerializeField] private bool createCardUIManager = true;
    [SerializeField] private bool createCardSetupManager = true;
    [SerializeField] private bool createPlayerHealthManager = true;
    
    [Header("Manager Prefabs")]
    [SerializeField] private GameObject sceneControllerPrefab;
    [SerializeField] private GameObject gameManagerPrefab;
    [SerializeField] private GameObject energyManagerPrefab;
    [SerializeField] private GameObject playerDeckManagerPrefab;
    [SerializeField] private GameObject cardUIManagerPrefab;
    [SerializeField] private GameObject cardSetupManagerPrefab;
    [SerializeField] private GameObject playerHealthManagerPrefab;
    
    private void Awake()
    {
        // Check and create SceneController
        if (createSceneController && SceneController.Instance == null)
        {
            CreateManager("SceneController", sceneControllerPrefab, "Prefabs/Managers/SceneController");
        }
        
        // Check and create GameManager
        if (createGameManager && GameManager.Instance == null)
        {
            CreateManager("GameManager", gameManagerPrefab, "Prefabs/Managers/GameManager");
        }
        
        // Check and create EnergyManager
        if (createEnergyManager && EnergyManager.Instance == null)
        {
            CreateManager("EnergyManager", energyManagerPrefab, "Prefabs/Managers/EnergyManager");
        }
        
        // Check and create PlayerDeckManager
        if (createPlayerDeckManager && !PlayerDeckManager.HasInstance)
        {
            Debug.Log("[SceneSetupHelper] Creating PlayerDeckManager instance");
            CreateManager("PlayerDeckManager", playerDeckManagerPrefab, "Prefabs/Managers/PlayerDeckManager");
        }
        else if (createPlayerDeckManager && PlayerDeckManager.HasInstance)
        {
            Debug.Log("[SceneSetupHelper] PlayerDeckManager instance already exists, skipping creation");
        }
        
        // Check and create CardUIManager
        if (createCardUIManager && CardUIManager.Instance == null)
        {
            CreateManager("CardUIManager", cardUIManagerPrefab, "Prefabs/Managers/CardUIManager");
        }
        
        // Check and create CardSetupManager
        if (createCardSetupManager && FindFirstObjectByType<CardSetupManager>() == null)
        {
            CreateManager("CardSetupManager", cardSetupManagerPrefab, "Prefabs/Managers/CardSetupManager");
        }
        
        // Check and create PlayerHealthManager
        if (createPlayerHealthManager && PlayerHealthManager.Instance == null)
        {
            CreateManager("PlayerHealthManager", playerHealthManagerPrefab, "Prefabs/Managers/PlayerHealthManager");
        }
    }
    
    private void CreateManager(string managerName, GameObject prefab, string resourcePath)
    {
        GameObject managerObj = null;
        
        // Try to use assigned prefab first
        if (prefab != null)
        {
            managerObj = Instantiate(prefab);
        }
        else
        {
            // Try to load from Resources
            GameObject resourcePrefab = Resources.Load<GameObject>(resourcePath);
            if (resourcePrefab != null)
            {
                managerObj = Instantiate(resourcePrefab);
            }
            else
            {
                // Create a basic GameObject with the required component
                managerObj = new GameObject(managerName);
                
                // Add the appropriate component based on manager name
                switch (managerName)
                {
                    case "SceneController":
                        managerObj.AddComponent<SceneController>();
                        break;
                    case "GameManager":
                        managerObj.AddComponent<GameManager>();
                        break;
                    case "EnergyManager":
                        managerObj.AddComponent<EnergyManager>();
                        break;
                    case "PlayerDeckManager":
                        managerObj.AddComponent<PlayerDeckManager>();
                        break;
                    case "CardUIManager":
                        managerObj.AddComponent<CardUIManager>();
                        break;
                    case "CardSetupManager":
                        managerObj.AddComponent<CardSetupManager>();
                        break;
                    case "PlayerHealthManager":
                        managerObj.AddComponent<PlayerHealthManager>();
                        break;
                    default:
                        Debug.LogError($"[SceneSetupHelper] Unknown manager type: {managerName}");
                        Destroy(managerObj);
                        return;
                }
            }
        }
        
        if (managerObj != null)
        {
            // Ensure the manager persists across scenes if it's a singleton
            if (managerName == "SceneController" || 
                managerName == "GameManager" || 
                managerName == "EnergyManager" || 
                managerName == "PlayerDeckManager" ||
                managerName == "PlayerHealthManager")
            {
                DontDestroyOnLoad(managerObj);
            }
        }
        else
        {
            Debug.LogError($"[SceneSetupHelper] Failed to create {managerName}!");
        }
    }
    
    /// <summary>
    /// Manually trigger manager creation (useful for testing)
    /// </summary>
    [ContextMenu("Create All Managers")]
    public void CreateAllManagers()
    {
        if (SceneController.Instance == null)
            CreateManager("SceneController", sceneControllerPrefab, "Prefabs/Managers/SceneController");
            
        if (GameManager.Instance == null)
            CreateManager("GameManager", gameManagerPrefab, "Prefabs/Managers/GameManager");
            
        if (EnergyManager.Instance == null)
            CreateManager("EnergyManager", energyManagerPrefab, "Prefabs/Managers/EnergyManager");
            
        if (PlayerDeckManager.Instance == null)
            CreateManager("PlayerDeckManager", playerDeckManagerPrefab, "Prefabs/Managers/PlayerDeckManager");
            
        if (CardUIManager.Instance == null)
            CreateManager("CardUIManager", cardUIManagerPrefab, "Prefabs/Managers/CardUIManager");
            
        if (FindFirstObjectByType<CardSetupManager>() == null)
            CreateManager("CardSetupManager", cardSetupManagerPrefab, "Prefabs/Managers/CardSetupManager");
    }
} 