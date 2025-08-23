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

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        try
        {
            InitializePrefabs();
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[CardUIManager] Error in Awake: {e.Message}\n{e.StackTrace}");
        }
    }
    
    private void InitializePrefabs()
    {
        // Load card prefab from Resources
        if (cardPrefab == null)
        {
            cardPrefab = Resources.Load<GameObject>("Prefabs/Cards/CardPrefab");
            if (cardPrefab == null)
            {
                Debug.LogError("[CardUIManager] Card prefab not found in Resources/Prefabs/Cards/CardPrefab");
                return;
            }
        }
        
        // Load fungus prefab from Resources
        if (fungusPrefab == null)
        {
            fungusPrefab = Resources.Load<GameObject>("Prefabs/Cards/FungusPrefab");
            if (fungusPrefab == null)
            {
                Debug.LogError("[CardUIManager] Fungus prefab not found in Resources/Prefabs/Cards/FungusPrefab");
                return;
            }
        }
    }

    /// <summary>
    /// Reset to new game state
    /// </summary>
    public void ResetToNewGame()
    {
        // Clear any cached data or state
        Debug.Log("[CardUIManager] Reset to new game completed.");
    }
    
    public CardUI CreateCardUI(CardSO cardData, Transform parent)
    {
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
            return null;
        }
        
        cardUI.Initialize(cardData);
        return cardUI;
    }

    public FungusUI CreateFungusUI(FungusData fungusData, Transform parent)
    {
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
            return null;
        }
        
        fungusUI.Initialize(fungusData);
        return fungusUI;
    }
} 