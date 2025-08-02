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
    private bool isDragging = false;
    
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
            Debug.LogWarning($"[CardUI] No Image component found on {gameObject.name}, adding one...");
            image = gameObject.AddComponent<Image>();
            image.color = new Color(1, 1, 1, 0); // Transparent
        }
        
        // Force raycast target to be true
        image.raycastTarget = true;
        
        // Also check child elements that might block events
        Image[] childImages = GetComponentsInChildren<Image>();
        foreach (var childImage in childImages)
        {
            if (childImage != image) // Don't modify the main card image
            {
                childImage.raycastTarget = false; // Disable raycast on child images
            }
        }
        
        // Check if we have a RectTransform (required for UI elements)
        RectTransform rectTransform = GetComponent<RectTransform>();
        if (rectTransform == null)
        {
            Debug.LogError($"[CardUI] Missing RectTransform component!");
        }
        
        // Remove Button component if it exists to avoid conflicts
        Button button = GetComponent<Button>();
        if (button != null)
        {
            DestroyImmediate(button);
        }
    }
    
    public void Initialize(CardSO card)
    {
        cardData = card;
        UpdateUI();
        
        // Manual test - try to trigger a click event after a short delay
        StartCoroutine(TestPointerEvents());
    }
    
    private System.Collections.IEnumerator TestPointerEvents()
    {
        yield return new WaitForSeconds(1f);
        // Test if the GameObject is active and has the right components
        if (!gameObject.activeInHierarchy)
        {
            Debug.LogWarning($"[CardUI] Card {cardData?.cardName} is not active in hierarchy!");
        }
    }
    
    private void UpdateUI()
    {
        if (cardData == null) 
        {
            Debug.LogWarning("[CardUI] Card data is null!");
            return;
        }
        
        if (nameText != null)
        {
            nameText.text = cardData.cardName;
        }
        else
        {
            Debug.LogWarning("[CardUI] Name text component is null!");
        }
            
        if (descriptionText != null)
        {
            descriptionText.text = cardData.description;
            Debug.Log($"[CardUI] Set description text: {cardData.description}");
        }
        else
        {
            Debug.LogWarning("[CardUI] Description text component is null!");
        }
            
        if (energyCostText != null)
        {
            energyCostText.text = cardData.energyCost.ToString();
            Debug.Log($"[CardUI] Set energy cost text: {cardData.energyCost}");
        }
        else
        {
            Debug.LogWarning("[CardUI] Energy cost text component is null!");
        }
            
        if (powerText != null)
        {
            powerText.text = cardData.basePower.ToString();
            Debug.Log($"[CardUI] Set power text: {cardData.basePower}");
        }
        else
        {
            Debug.LogWarning("[CardUI] Power text component is null!");
        }
            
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
        Debug.Log($"[CardUI] Card clicked: {cardData?.cardName}");
        
        // Add a quick visual feedback for the click
        StartCoroutine(ClickFeedback());
        
        OnCardSelected?.Invoke(cardData);
        // Don't toggle selection here - let the BattleManager handle it
    }
    
    private System.Collections.IEnumerator ClickFeedback()
    {
        // Quick scale down and back up for visual feedback
        Vector3 originalScale = transform.localScale;
        transform.localScale = originalScale * 0.95f;
        yield return new WaitForSeconds(0.1f);
        transform.localScale = originalScale;
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        // Only handle clicks if we're not dragging
        if (!isDragging)
        {
            Debug.Log($"[CardUI] Pointer click (not dragging) for {cardData?.cardName}");
            OnCardClicked();
        }
        else
        {
            Debug.Log($"[CardUI] Ignoring click during drag for {cardData?.cardName}");
        }
    }
    
        public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log($"[CardUI] Pointer entered {cardData?.cardName}");
        // Optional: Add hover effect
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log($"[CardUI] Pointer exited {cardData?.cardName}");
        // Optional: Remove hover effect
    }
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log($"[CardUI] Begin drag for {cardData?.cardName}");
        isDragging = true;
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
        Debug.Log($"[CardUI] End drag for {cardData?.cardName}");
        isDragging = false;
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        transform.localScale = originalScale;
        OnCardDragEnded?.Invoke(this);
    }
    
    public void SetSelected(bool selected)
    {
        Debug.Log($"[CardUI] SetSelected called for {cardData?.cardName}: {selected}");
        
        isSelected = selected;
        
        if (selectionHighlight != null)
        {
            selectionHighlight.gameObject.SetActive(selected);
            Debug.Log($"[CardUI] Selection highlight set to: {selected}");
        }
        else
        {
            Debug.LogWarning($"[CardUI] Selection highlight is null for {cardData?.cardName}");
        }
        
        // Add visual feedback for selection
        if (selected)
        {
            transform.localScale = originalScale * 1.05f; // Slight scale up when selected
            Debug.Log($"[CardUI] Card scaled up to: {transform.localScale}");
        }
        else
        {
            transform.localScale = originalScale;
            Debug.Log($"[CardUI] Card scaled back to: {transform.localScale}");
        }
    }
    
    public void SetPlayed(bool played)
    {
        if (played)
        {
            // Make the card look "played" - slightly dimmed and smaller
            transform.localScale = originalScale * 0.8f;
            
            // Optional: change the color to show it's been played
            Image cardImage = GetComponent<Image>();
            if (cardImage != null)
            {
                cardImage.color = new Color(0.7f, 0.7f, 0.7f, 1f); // Slightly dimmed
            }
            
            Debug.Log($"[CardUI] Card {cardData?.cardName} marked as played");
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