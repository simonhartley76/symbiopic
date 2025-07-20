using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using UnityEngine.EventSystems;

public class CardUI : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Card Display")]
    [SerializeField] private Image cardImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI energyCostText;
    [SerializeField] private TextMeshProUGUI powerText;
    [SerializeField] private Image typeIcon;
    
    [Header("Selection")]
    [SerializeField] private Image selectionHighlight;
    
    [Header("Drag Settings")]
    [SerializeField] private Color selectedColor = Color.yellow;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private float dragScale = 1.1f;
    
    public event Action<CardSO> OnCardSelected;
    public event Action<CardUI> OnCardDragStarted;
    public event Action<CardUI> OnCardDragEnded;
    
    private CardSO cardData;
    private bool isSelected = false;
    private Vector3 originalScale;
    private CanvasGroup canvasGroup;
    
    public CardSO CardData => cardData;
    public bool IsSelected => isSelected;
    
    private void Awake()
    {
        if (selectionHighlight != null)
            selectionHighlight.gameObject.SetActive(false);
            
        originalScale = transform.localScale;
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
            
        // Ensure there's an Image component to receive pointer events
        Image image = GetComponent<Image>();
        if (image == null)
        {
            image = gameObject.AddComponent<Image>();
            image.color = new Color(1, 1, 1, 0); // Transparent
        }
        else
        {
            // Ensure the image can receive pointer events
            image.raycastTarget = true;
        }
        
        // Check if we have a RectTransform (required for UI elements)
        RectTransform rectTransform = GetComponent<RectTransform>();
        if (rectTransform == null)
        {
            Debug.LogError($"[CardUI] Missing RectTransform component!");
        }
    }
    
    public void Initialize(CardSO card)
    {
        cardData = card;
        UpdateUI();
    }
    
    private void UpdateUI()
    {
        if (cardData == null) return;
        
        if (nameText != null)
            nameText.text = cardData.cardName;
            
        if (descriptionText != null)
            descriptionText.text = cardData.description;
            
        if (energyCostText != null)
            energyCostText.text = cardData.energyCost.ToString();
            
        if (powerText != null)
            powerText.text = cardData.basePower.ToString();
            
        // Assign card image based on rarity if not already set
        if (cardImage != null)
        {
            if (cardData.icon == null)
            {
                // Try to assign image using CardImageManager if available
                if (CardImageManager.Instance != null)
                {
                    CardImageManager.Instance.AssignCardImage(cardData);
                }
                else
                {
                    // Fallback: try to load image directly from Resources based on rarity
                    string imageName = GetImageNameByRarity(cardData.rarity);
                    cardData.icon = Resources.Load<Sprite>(imageName);
                }
            }
            
            if (cardData.icon != null)
            {
                cardImage.sprite = cardData.icon;
            }
        }
            
        // TODO: Set type icon based on card type
    }
    
    private void OnCardClicked()
    {
        OnCardSelected?.Invoke(cardData);
        ToggleSelection();
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        OnCardClicked();
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        // Optional: Add hover effect
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        // Optional: Remove hover effect
    }
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = 0.6f;
        canvasGroup.blocksRaycasts = false;
        transform.localScale = originalScale * dragScale;
        OnCardDragStarted?.Invoke(this);
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        // The actual dragging is handled by the parent UI system
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        transform.localScale = originalScale;
        OnCardDragEnded?.Invoke(this);
    }
    
    public void SetSelected(bool selected)
    {
        isSelected = selected;
        
        if (selectionHighlight != null)
            selectionHighlight.gameObject.SetActive(selected);
        
        // Add visual feedback for selection
        if (selected)
        {
            transform.localScale = originalScale * 1.05f; // Slight scale up when selected
        }
        else
        {
            transform.localScale = originalScale;
        }
    }
    
    private void ToggleSelection()
    {
        SetSelected(!isSelected);
    }
    
    private string GetImageNameByRarity(Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Common:
                return "card_common";
            case Rarity.Uncommon:
                return "card_uncommon";
            case Rarity.Rare:
                return "card_rare";
            case Rarity.Epic:
                return "card_rare"; // Use rare image for epic as fallback
            case Rarity.Mythic:
                return "card_rare"; // Use rare image for mythic as fallback
            default:
                return "card_common"; // Default fallback
        }
    }
} 