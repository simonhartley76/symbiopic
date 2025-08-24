using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using UnityEngine.EventSystems;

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
            Debug.LogError("[CardUI] Missing RectTransform component!");
        }
        
        // Remove Button component if it exists to avoid conflicts
        Button button = GetComponent<Button>();
        if (button != null)
        {
            Debug.Log("[CardUI] Removing Button component to prevent drag conflicts");
            DestroyImmediate(button);
        }
        
        // Find parent canvas and rect transform for drag calculations
        parentCanvas = GetComponentInParent<Canvas>();
        if (parentCanvas != null)
        {
            parentRectTransform = parentCanvas.GetComponent<RectTransform>();
            Debug.Log($"[CardUI] Found parent canvas: {parentCanvas.name}");
        }
        else
        {
            Debug.LogWarning("[CardUI] No parent canvas found!");
        }
        
        // Ensure the GameObject is set up for pointer events
        Debug.Log($"[CardUI] CardUI setup complete - Image: {image != null}, raycastTarget: {image.raycastTarget}, CanvasGroup: {canvasGroup != null}");
    }
    
    public void Initialize(CardSO card)
    {
        Debug.Log($"[CardUI] Initialize called for card: {card?.cardName}");
        cardData = card;
        
        // Debug: Check what components we have before UpdateUI
        Debug.Log($"[CardUI] Initialize: Components check - cardImage: {cardImage != null}, nameText: {nameText != null}, descriptionText: {descriptionText != null}, energyCostText: {energyCostText != null}, powerText: {powerText != null}");
        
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
            // Card is not active in hierarchy
        }
    }
    
    private void UpdateUI()
    {
        if (cardData == null) 
        {
            return;
        }
        
        if (nameText != null)
        {
            Debug.Log($"[CardUI] UpdateUI: Setting name text to: {cardData.cardName}");
            nameText.text = cardData.cardName;
        }
        else
        {
            Debug.LogWarning($"[CardUI] UpdateUI: nameText component is null for {cardData.cardName}");
        }
            
        if (descriptionText != null)
        {
            Debug.Log($"[CardUI] UpdateUI: Setting description text to: {cardData.description}");
            descriptionText.text = cardData.description;
        }
        else
        {
            Debug.LogWarning($"[CardUI] UpdateUI: descriptionText component is null for {cardData.cardName}");
        }
            
        if (energyCostText != null)
        {
            Debug.Log($"[CardUI] UpdateUI: Setting energy cost text to: {cardData.energyCost}");
            energyCostText.text = cardData.energyCost.ToString();
        }
        else
        {
            Debug.LogWarning($"[CardUI] UpdateUI: energyCostText component is null for {cardData.cardName}");
        }
            
        if (powerText != null)
        {
            Debug.Log($"[CardUI] UpdateUI: Setting power text to: {cardData.basePower}");
            powerText.text = cardData.basePower.ToString();
        }
        else
        {
            Debug.LogWarning($"[CardUI] UpdateUI: powerText component is null for {cardData.cardName}");
        }
            
        // Assign card image based on rarity if not already set
        if (cardImage != null)
        {
            Debug.Log($"[CardUI] UpdateUI: Setting card image for {cardData.cardName}");
            Debug.Log($"[CardUI] UpdateUI: Current icon: {cardData.icon != null}, CardImage component: {cardImage != null}");
            
            if (cardData.icon == null)
            {
                Debug.Log($"[CardUI] UpdateUI: No icon found, trying to assign one...");
                
                // Try to assign image using CardImageManager if available
                if (CardImageManager.Instance != null)
                {
                    Debug.Log($"[CardUI] UpdateUI: Using CardImageManager to assign image");
                    CardImageManager.Instance.AssignCardImage(cardData);
                }
                else
                {
                    Debug.Log($"[CardUI] UpdateUI: CardImageManager not available, trying Resources fallback");
                    // Fallback: try to load image directly from Resources based on rarity
                    string imageName = GetImageNameByRarity(cardData.rarity);
                    Debug.Log($"[CardUI] UpdateUI: Loading image from Resources: {imageName}");
                    cardData.icon = Resources.Load<Sprite>(imageName);
                }
            }
            
            if (cardData.icon != null)
            {
                Debug.Log($"[CardUI] UpdateUI: Setting sprite to cardImage: {cardData.icon.name}");
                cardImage.sprite = cardData.icon;
                Debug.Log($"[CardUI] UpdateUI: Sprite set successfully. cardImage.sprite is now: {cardImage.sprite != null}");
            }
            else
            {
                Debug.LogWarning($"[CardUI] UpdateUI: Still no icon available for {cardData.cardName} after assignment attempt");
                
                // CRITICAL FALLBACK: Set a colored background so cards are visible
                Debug.Log($"[CardUI] UpdateUI: Setting fallback colored background for {cardData.cardName}");
                cardImage.color = GetFallbackColor(cardData.rarity);
            }
        }
        else
        {
            Debug.LogError($"[CardUI] UpdateUI: cardImage component is null for {cardData.cardName}!");
        }
            
        // TODO: Set type icon based on card type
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
        Debug.Log($"[CardUI] OnPointerClick called for {cardData?.cardName} - isDragging: {isDragging}, eventData: {eventData != null}");
        
        // Only handle clicks if we're not dragging
        if (!isDragging)
        {
            Debug.Log($"[CardUI] Processing click for {cardData?.cardName}");
            OnCardClicked();
        }
        else
        {
            Debug.Log($"[CardUI] Ignoring click for {cardData?.cardName} because dragging is active");
        }
    }

    // Simplified pointer event handlers to avoid conflicts
    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData == null) return;
        
        Debug.Log($"[CardUI] OnPointerDown called for {cardData?.cardName}");
        // Don't set isDragging here - let OnBeginDrag handle it
        // Just ensure we're ready for potential drag
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData == null) return;
        
        Debug.Log($"[CardUI] OnPointerUp called for {cardData?.cardName} - isDragging: {isDragging}");
        
        // Only handle pointer up if we're not dragging
        if (!isDragging)
        {
            // This can help with click detection when not dragging
            Debug.Log($"[CardUI] Processing pointer up for {cardData?.cardName} (not dragging)");
        }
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
        if (eventData == null)
        {
            Debug.LogWarning("[CardUI] OnBeginDrag called with null eventData!");
            return;
        }
        
        if (isDragging)
        {
            Debug.LogWarning($"[CardUI] OnBeginDrag called but already dragging {cardData?.cardName}!");
            return;
        }
        
        Debug.Log($"[CardUI] OnBeginDrag called for {cardData?.cardName} - eventData: {eventData != null}");
        
        // Set dragging state immediately
        isDragging = true;
        
        // Calculate drag offset from card center to mouse position
        Camera camera = Camera.main;
        if (camera == null)
        {
            // Fallback: try to find any camera
            camera = FindFirstObjectByType<Camera>();
            if (camera == null)
            {
                Debug.LogError("[CardUI] No camera found for drag operations!");
                isDragging = false; // Reset state on error
                return;
            }
        }
        
        Vector3 mouseWorldPos = camera.ScreenToWorldPoint(Input.mousePosition);
        dragOffset = transform.position - mouseWorldPos;
        
        Debug.Log($"[CardUI] Drag offset calculated: {dragOffset}");
        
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
        
        Debug.Log($"[CardUI] Started dragging {cardData?.cardName}");
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging) 
        {
            Debug.LogWarning("[CardUI] OnDrag called but not dragging!");
            return;
        }
        
        // Update card position to follow mouse
        Camera camera = Camera.main;
        if (camera == null)
        {
            camera = FindFirstObjectByType<Camera>();
            if (camera == null)
            {
                Debug.LogError("[CardUI] No camera found for drag operations!");
                return;
            }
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
        
        // Debug position updates (only log occasionally to avoid spam)
        if (Time.frameCount % 30 == 0) // Log every 30 frames
        {
            Debug.Log($"[CardUI] Dragging {cardData?.cardName} to position: {targetPosition}");
        }
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        if (eventData == null)
        {
            Debug.LogWarning("[CardUI] OnEndDrag called with null eventData!");
            return;
        }
        
        Debug.Log($"[CardUI] OnEndDrag called for {cardData?.cardName} - eventData: {eventData != null}");
        
        if (!isDragging) 
        {
            Debug.LogWarning($"[CardUI] OnEndDrag called but not dragging!");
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
        
        Debug.Log($"[CardUI] Ended dragging {cardData?.cardName}");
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