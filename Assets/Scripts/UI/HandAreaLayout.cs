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
        
        if (needsUpdate)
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
        }
    }
    
    [ContextMenu("Refresh Layout")]
    public void RefreshLayout()
    {
        Debug.Log("[HandAreaLayout] Manual refresh triggered");
        hasCheckedForCards = false; // Reset the flag
        RefreshCardList();
        needsUpdate = true;
    }
    
    private void UpdateCardPositions()
    {
        if (cards.Count == 0) return;
        
        Debug.Log($"[HandAreaLayout] Updating positions for {cards.Count} cards");
        Debug.Log($"[HandAreaLayout] Card spacing: {cardSpacing}, Card width: {cardWidth}");
        
        // Use a simpler approach - just space them evenly
        float totalWidth = cards.Count * cardSpacing;
        float startX = -totalWidth / 2f + cardSpacing / 2f;
        
        Debug.Log($"[HandAreaLayout] Total width: {totalWidth}, Start X: {startX}");
        
        for (int i = 0; i < cards.Count; i++)
        {
            if (cards[i] == null) continue;
            
            Vector2 targetPosition = new Vector2(startX + i * cardSpacing, verticalOffset);
            Debug.Log($"[HandAreaLayout] Card {i}: {cards[i].name} -> Position: {targetPosition}");
            
            if (animateOnChange)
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
        Vector2 startPosition = card.anchoredPosition;
        float elapsed = 0f;
        
        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime * animationSpeed;
            card.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, elapsed);
            yield return null;
        }
        
        card.anchoredPosition = targetPosition;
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
    
    private void RefreshCardList()
    {
        cards.Clear();
        Debug.Log($"[HandAreaLayout] Checking for cards in {transform.name}, children count: {transform.childCount}");
        
        foreach (Transform child in transform)
        {
            Debug.Log($"[HandAreaLayout] Checking child: {child.name}");
            if (child.GetComponent<CardUI>() != null)
            {
                cards.Add(child.GetComponent<RectTransform>());
                Debug.Log($"[HandAreaLayout] Added card: {child.name}");
            }
            else
            {
                Debug.Log($"[HandAreaLayout] Child {child.name} has no CardUI component");
            }
        }
        Debug.Log($"[HandAreaLayout] Total cards found: {cards.Count}");
        needsUpdate = true;
    }
} 