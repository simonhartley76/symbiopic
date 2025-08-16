using UnityEngine;
using Cards;
using System.Collections.Generic; // Added for List

public class CardImageManager : MonoBehaviour
{
    [Header("Rarity Card Images")]
    [SerializeField] private Sprite commonCardImage;
    [SerializeField] private Sprite uncommonCardImage;
    [SerializeField] private Sprite rareCardImage;
    
    private static CardImageManager instance;
    public static CardImageManager Instance => instance;
    
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            LoadCardImages();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void LoadCardImages()
    {
        // Load common card image
        commonCardImage = Resources.Load<Sprite>("card_common");
        if (commonCardImage != null)
        {
            // Image loaded successfully
        }
        
        // Load uncommon card image
        uncommonCardImage = Resources.Load<Sprite>("card_uncommon");
        if (uncommonCardImage != null)
        {
            // Image loaded successfully
        }
        
        // Load rare card image
        rareCardImage = Resources.Load<Sprite>("card_rare");
        if (rareCardImage != null)
        {
            // Image loaded successfully
        }
    }
    
    public Sprite GetCardImageByRarity(Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Common:
                return commonCardImage;
            case Rarity.Uncommon:
                return uncommonCardImage;
            case Rarity.Rare:
                return rareCardImage;
            case Rarity.Epic:
                return rareCardImage; // Use rare image for epic as fallback
            case Rarity.Mythic:
                return rareCardImage; // Use rare image for mythic as fallback
            default:
                return commonCardImage; // Default fallback
        }
    }
    
    public void AssignCardImage(CardSO card)
    {
        if (card == null) return;
        
        // Clear any existing image first
        card.icon = null;
        
        // Assign image based on rarity
        switch (card.rarity)
        {
            case Rarity.Common:
                card.icon = commonCardImage;
                break;
            case Rarity.Uncommon:
                card.icon = uncommonCardImage;
                break;
            case Rarity.Rare:
                card.icon = rareCardImage;
                break;
            case Rarity.Epic:
                card.icon = rareCardImage; // Use rare image for epic as fallback
                break;
            case Rarity.Mythic:
                card.icon = rareCardImage; // Use rare image for mythic as fallback
                break;
            default:
                card.icon = commonCardImage; // Default fallback
                break;
        }
        
        Debug.Log($"[CardImageManager] Assigned {card.rarity} background to {card.cardName}");
    }
    
    public void AssignCardImagesToDeck(List<CardSO> cards)
    {
        if (cards == null) return;
        
        foreach (var card in cards)
        {
            AssignCardImage(card);
        }
    }
} 