using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using UnityEngine.EventSystems;
using static GameLogger;

public class CardUI : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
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
    private Vector3 dragOffset;
    private Canvas parentCanvas;
    private RectTransform parentRectTransform;
    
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
            GameLogger.LogError(LogCategory.Cards, "Missing RectTransform component");
        }

        // Remove Button component if it exists to avoid conflicts
        Button button = GetComponent<Button>();
        if (button != null)
        {
            DestroyImmediate(button);
        }

        // Find parent canvas and rect transform for drag calculations
        parentCanvas = GetComponentInParent<Canvas>();
        if (parentCanvas != null)
        {
            parentRectTransform = parentCanvas.GetComponent<RectTransform>();
        }
    }
    
    public void Initialize(CardSO card)
    {
        cardData = card;
        UpdateUI();
    }
    
    private void UpdateUI()
    {
        if (cardData == null)
        {
            return;
        }

        if (nameText != null)
        {
            nameText.text = cardData.cardName;
        }

        if (descriptionText != null)
        {
            descriptionText.text = cardData.description;
        }

        if (energyCostText != null)
        {
            energyCostText.text = cardData.energyCost.ToString();
        }

        if (powerText != null)
        {
            powerText.text = cardData.basePower.ToString();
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
            else
            {
                // Fallback: Set a colored background so cards are visible
                cardImage.color = GetFallbackColor(cardData.rarity);
            }
        }
    }
    
    private void OnCardClicked()
    {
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
            OnCardClicked();
        }
    }

    // Simplified pointer event handlers to avoid conflicts
    public void OnPointerDown(PointerEventData eventData)
    {
        // Don't set isDragging here - let OnBeginDrag handle it
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // Handled by OnPointerClick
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
        if (eventData == null || isDragging)
        {
            return;
        }

        // Set dragging state immediately
        isDragging = true;

        // Calculate drag offset from card center to mouse position
        Camera camera = Camera.main ?? FindFirstObjectByType<Camera>();
        if (camera == null)
        {
            GameLogger.LogError(LogCategory.Cards, "No camera found for drag operations");
            isDragging = false;
            return;
        }

        Vector3 mouseWorldPos = camera.ScreenToWorldPoint(Input.mousePosition);
        dragOffset = transform.position - mouseWorldPos;

        // Visual feedback for drag start
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0.8f;
        }
        transform.localScale = originalScale * dragScale;

        // Bring card to front during drag
        transform.SetAsLastSibling();

        // Notify listeners
        OnCardDragStarted?.Invoke(this);
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging)
        {
            return;
        }

        // Update card position to follow mouse
        Camera camera = Camera.main ?? FindFirstObjectByType<Camera>();
        if (camera == null)
        {
            return;
        }

        Vector3 mouseWorldPos = camera.ScreenToWorldPoint(Input.mousePosition);
        Vector3 targetPosition = mouseWorldPos + dragOffset;

        // Keep the card within the canvas bounds
        if (parentRectTransform != null)
        {
            Vector3 localPos = parentRectTransform.InverseTransformPoint(targetPosition);
            Vector2 size = parentRectTransform.rect.size;

            // Clamp position to canvas bounds
            localPos.x = Mathf.Clamp(localPos.x, -size.x/2, size.x/2);
            localPos.y = Mathf.Clamp(localPos.y, -size.y/2, size.y/2);

            targetPosition = parentRectTransform.TransformPoint(localPos);
        }

        transform.position = targetPosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (eventData == null || !isDragging)
        {
            return;
        }

        // Reset dragging state
        isDragging = false;

        // Reset visual state
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
        }
        transform.localScale = originalScale;

        // Notify listeners
        OnCardDragEnded?.Invoke(this);
    }
    
    public void SetSelected(bool selected)
    {
        isSelected = selected;
        
        if (selectionHighlight != null)
        {
            selectionHighlight.gameObject.SetActive(selected);
        }
        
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
    
    private Color GetFallbackColor(Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Common:
                return new Color(0.8f, 0.8f, 0.8f, 1f); // Light gray
            case Rarity.Uncommon:
                return new Color(0.2f, 0.8f, 0.2f, 1f); // Green
            case Rarity.Rare:
                return new Color(0.2f, 0.2f, 0.8f, 1f); // Blue
            case Rarity.Epic:
                return new Color(0.8f, 0.2f, 0.8f, 1f); // Purple
            case Rarity.Mythic:
                return new Color(1f, 0.8f, 0.2f, 1f); // Gold
            default:
                return new Color(0.8f, 0.8f, 0.8f, 1f); // Light gray
        }
    }
} 