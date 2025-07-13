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
            LoadCardImagesFromResources();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void LoadCardImagesFromResources()
    {
        // Load card images from Resources folder if not set in inspector
        if (commonCardImage == null)
        {
            commonCardImage = Resources.Load<Sprite>("card_common");
            Debug.Log("[CardImageManager] Loaded common card image from Resources");
        }
        
        if (uncommonCardImage == null)
        {
            uncommonCardImage = Resources.Load<Sprite>("card_uncommon");
            Debug.Log("[CardImageManager] Loaded uncommon card image from Resources");
        }
        
        if (rareCardImage == null)
        {
            rareCardImage = Resources.Load<Sprite>("card_rare");
            Debug.Log("[CardImageManager] Loaded rare card image from Resources");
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
        
        // Only assign image if card doesn't already have one
        if (card.icon == null)
        {
            card.icon = GetCardImageByRarity(card.rarity);
            Debug.Log($"[CardImageManager] Assigned {card.rarity} image to card: {card.cardName}");
        }
    }
    
    public void AssignCardImagesToDeck(List<CardSO> cards)
    {
        if (cards == null) return;
        
        foreach (var card in cards)
        {
            AssignCardImage(card);
        }
        
        Debug.Log($"[CardImageManager] Assigned images to {cards.Count} cards");
    }
} 