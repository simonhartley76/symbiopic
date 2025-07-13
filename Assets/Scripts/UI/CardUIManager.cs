using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Cards;

public class CardUIManager : MonoBehaviour
{
    private static CardUIManager instance;
    public static CardUIManager Instance => instance;

    [Header("Prefab References")]
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private GameObject fungusPrefab;

    private bool isInitialized = false;

    private void Awake()
    {
        try
        {
            Debug.Log("[CardUIManager] Awake called.");
            
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
                Debug.Log("[CardUIManager] Instance initialized.");
            }
            else
            {
                Debug.Log("[CardUIManager] Instance already exists, destroying duplicate.");
                Destroy(gameObject);
                return;
            }

            // Initialize prefabs before anything else
            if (!InitializePrefabs())
            {
                Debug.LogError("[CardUIManager] Failed to initialize prefabs!");
                return;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[CardUIManager] Error in Awake: {e.Message}\n{e.StackTrace}");
        }
    }

    private bool InitializePrefabs()
    {
        try
        {
            if (isInitialized) return true;

            Debug.Log("[CardUIManager] Initializing prefabs...");

            // Load prefabs from Resources if not set in inspector
            if (cardPrefab == null)
            {
                Debug.Log("[CardUIManager] Attempting to load card prefab from Resources...");
                cardPrefab = Resources.Load<GameObject>("Prefabs/Cards/CardPrefab");
                if (cardPrefab == null)
                {
                    Debug.LogError("[CardUIManager] Card prefab not found in Resources/Prefabs/Cards/CardPrefab");
                    return false;
                }
                Debug.Log("[CardUIManager] Card prefab loaded successfully.");
            }

            if (fungusPrefab == null)
            {
                Debug.Log("[CardUIManager] Attempting to load fungus prefab from Resources...");
                fungusPrefab = Resources.Load<GameObject>("Prefabs/Cards/FungusPrefab");
                if (fungusPrefab == null)
                {
                    Debug.LogError("[CardUIManager] Fungus prefab not found in Resources/Prefabs/Cards/FungusPrefab");
                    return false;
                }
                Debug.Log("[CardUIManager] Fungus prefab loaded successfully.");
            }

            isInitialized = true;
            Debug.Log("[CardUIManager] Prefabs initialized successfully.");
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[CardUIManager] Error in InitializePrefabs: {e.Message}\n{e.StackTrace}");
            return false;
        }
    }

    public GameObject CreateCardUI(CardSO cardData, Transform parent)
    {
        if (!isInitialized)
        {
            Debug.LogError("[CardUIManager] Manager not initialized!");
            return null;
        }

        if (cardPrefab == null)
        {
            Debug.LogError("[CardUIManager] Card prefab is not set!");
            return null;
        }

        if (cardData == null)
        {
            Debug.LogError("[CardUIManager] Card data is null!");
            return null;
        }

        if (parent == null)
        {
            Debug.LogError("[CardUIManager] Parent transform is null!");
            return null;
        }

        GameObject cardObj = Instantiate(cardPrefab, parent);
        if (cardObj == null)
        {
            Debug.LogError("[CardUIManager] Failed to instantiate card prefab!");
            return null;
        }

        CardUI cardUI = cardObj.GetComponent<CardUI>();
        if (cardUI == null)
        {
            Debug.LogError("[CardUIManager] CardUI component not found on prefab!");
            Destroy(cardObj);
            return null;
        }

        cardUI.Initialize(cardData);
        return cardObj;
    }

    public GameObject CreateFungusUI(FungusModSO fungusMod, Transform parent)
    {
        if (!isInitialized)
        {
            Debug.LogError("[CardUIManager] Manager not initialized!");
            return null;
        }

        if (fungusMod == null)
        {
            Debug.LogError("[CardUIManager] Fungus mod data is null!");
            return null;
        }

        return CreateFungusUI(fungusMod.ToFungusData(), parent);
    }

    public GameObject CreateFungusUI(FungusData fungusData, Transform parent)
    {
        if (!isInitialized)
        {
            Debug.LogError("[CardUIManager] Manager not initialized!");
            return null;
        }

        if (fungusPrefab == null)
        {
            Debug.LogError("[CardUIManager] Fungus prefab is not set!");
            return null;
        }

        if (fungusData == null)
        {
            Debug.LogError("[CardUIManager] Fungus data is null!");
            return null;
        }

        if (parent == null)
        {
            Debug.LogError("[CardUIManager] Parent transform is null!");
            return null;
        }

        GameObject fungusObj = Instantiate(fungusPrefab, parent);
        if (fungusObj == null)
        {
            Debug.LogError("[CardUIManager] Failed to instantiate fungus prefab!");
            return null;
        }

        FungusUI fungusUI = fungusObj.GetComponent<FungusUI>();
        if (fungusUI == null)
        {
            Debug.LogError("[CardUIManager] FungusUI component not found on prefab!");
            Destroy(fungusObj);
            return null;
        }

        fungusUI.Initialize(fungusData);
        return fungusObj;
    }
} 