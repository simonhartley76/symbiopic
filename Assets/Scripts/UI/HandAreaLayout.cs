using UnityEngine;
using System.Collections.Generic;

public class HandAreaLayout : MonoBehaviour
{
    [Header("Layout Settings")]
    public float cardSpacing = 15f;
    public float cardWidth = 200f;
    public float cardHeight = 200f;
    public float verticalOffset = 0f;
    
    [Header("Animation")]
    public float animationSpeed = 5f;
    public bool animateOnChange = true;
    
    [Header("Debug")]
    [SerializeField] private bool testLayout = false;
    
    private List<RectTransform> cards = new List<RectTransform>();
    private bool needsUpdate = false;
    private bool hasCheckedForCards = false;
    private bool isDragging = false;
    
    void Start()
    {
        // Initial setup - but cards might not exist yet
    }
    
    void Update()
    {
        // Manual test button
        if (testLayout)
        {
            testLayout = false;
            RefreshLayout();
        }
        
        if (needsUpdate && !isDragging)
        {
            UpdateCardPositions();
            needsUpdate = false;
        }
    }
    
    public void AddCard(RectTransform card)
    {
        if (!cards.Contains(card))
        {
            cards.Add(card);
            needsUpdate = true;
            // Force immediate update
            UpdateCardPositions();
        }
    }
    
    public void RemoveCard(RectTransform card)
    {
        if (cards.Contains(card))
        {
            cards.Remove(card);
            needsUpdate = true;
            
            // Update positions for remaining cards
            if (cards.Count > 0)
            {
                UpdateCardPositions();
            }
        }
    }
    
    [ContextMenu("Refresh Layout")]
    public void RefreshLayout()
    {
        hasCheckedForCards = false; // Reset the flag
        RefreshCardList();
        needsUpdate = true;
    }
    
    public void SetDragging(bool dragging)
    {
        isDragging = dragging;
        if (!dragging)
        {
            needsUpdate = true; // Refresh layout when drag ends
        }
    }
    
    private void UpdateCardPositions()
    {
        if (cards.Count == 0) return;
        
        // Use a simpler approach - just space them evenly
        float totalWidth = cards.Count * cardSpacing;
        float startX = -totalWidth / 2f + cardSpacing / 2f;
        
        for (int i = 0; i < cards.Count; i++)
        {
            if (cards[i] == null) continue;
            
            Vector2 targetPosition = new Vector2(startX + i * cardSpacing, verticalOffset);
            
            if (animateOnChange && !isDragging)
            {
                // Animate to position
                StartCoroutine(AnimateCardToPosition(cards[i], targetPosition));
            }
            else
            {
                // Set position immediately
                cards[i].anchoredPosition = targetPosition;
            }
        }
    }
    
    private System.Collections.IEnumerator AnimateCardToPosition(RectTransform card, Vector2 targetPosition)
    {
        // Check if card is null before starting animation
        if (card == null)
        {
            yield break;
        }
        
        Vector2 startPosition = card.anchoredPosition;
        float elapsed = 0f;
        
        while (elapsed < 1f)
        {
            // Check if card is still valid before each frame
            if (card == null)
            {
                yield break;
            }
            
            elapsed += Time.deltaTime * animationSpeed;
            card.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, elapsed);
            yield return null;
        }
        
        // Final check before setting final position
        if (card != null)
        {
            card.anchoredPosition = targetPosition;
        }
    }
    
    void OnTransformChildrenChanged()
    {
        // Automatically detect when cards are added/removed
        // Only refresh if we haven't checked yet or if we have cards
        if (!hasCheckedForCards)
        {
            RefreshCardList();
            hasCheckedForCards = true;
        }
    }
    
    void OnDestroy()
    {
        // Stop all running coroutines when the component is destroyed
        StopAllCoroutines();
    }
    
    void OnDisable()
    {
        // Stop all running coroutines when the component is disabled
        StopAllCoroutines();
    }
    
    private void RefreshCardList()
    {
        cards.Clear();
        
        foreach (Transform child in transform)
        {
            if (child.GetComponent<CardUI>() != null)
            {
                cards.Add(child.GetComponent<RectTransform>());
            }
        }
        needsUpdate = true;
    }
} 