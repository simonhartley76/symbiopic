using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Cards;

public class HomeBaseUI : MonoBehaviour
{
    [Header("Deck Management")]
    [SerializeField] private Transform deckContainer;
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private Button refreshDeckButton;
    [SerializeField] private TextMeshProUGUI deckCountText;
    [SerializeField] private Button addToHandButton;
    
    [Header("Hand Management")]
    [SerializeField] private Transform handContainer;
    [SerializeField] private Button confirmHandButton;
    [SerializeField] private TextMeshProUGUI handCountText;
    
    [Header("Drag Feedback")]
    [SerializeField] private Image handContainerHighlight;
    [SerializeField] private Image deckContainerHighlight;
    [SerializeField] private Color highlightColor = new Color(0.2f, 0.8f, 0.2f, 0.3f);
    [SerializeField] private Color normalColor = new Color(1f, 1f, 1f, 0f);
    [SerializeField] private GameObject insertionPointPrefab;
    
    private GameObject currentInsertionPoint;
    private CardUI draggedCard;
    
    [Header("Navigation")]
    [SerializeField] private Button exploreMapButton;
    [SerializeField] private Button saveAndQuitButton;
    [SerializeField] private Button restartButton;
    
    [Header("Debug")]
    [SerializeField] private Button testDragButton;
    
    private List<CardSO> currentDeck = new List<CardSO>();
    private List<CardSO> selectedHand = new List<CardSO>();
    private CardSO selectedCard;
    
    [SerializeField] private GameObject insertionIndicatorPrefab;
    private GameObject currentInsertionIndicator;
    
    private void Awake()
    {
        Debug.Log("[HomeBaseUI] Awake called.");
    }
    
    private void Start()
    {
        Debug.Log("[HomeBaseUI] Start called.");
        Debug.Log("[HomeBaseUI] Checking required components...");
        
        // Check if CardUIManager exists
        if (CardUIManager.Instance == null)
        {
            Debug.LogError("[HomeBaseUI] CardUIManager not found! Make sure it exists in the scene.");
            return;
        }
        Debug.Log("[HomeBaseUI] CardUIManager found.");
        
        ValidateReferences();
        
        if (PlayerDeckManager.Instance == null)
        {
            Debug.LogError("[HomeBaseUI] PlayerDeckManager not found! Make sure it exists in the scene.");
            return;
        }
        Debug.Log("[HomeBaseUI] PlayerDeckManager found.");

        Debug.Log("[HomeBaseUI] Starting UI initialization...");
        InitializeUI();
        Debug.Log("[HomeBaseUI] UI initialized.");
        
        Debug.Log("[HomeBaseUI] Setting up button listeners...");
        SetupButtonListeners();
        Debug.Log("[HomeBaseUI] Button listeners set up.");
        
        Debug.Log("[HomeBaseUI] Loading player deck...");
        
        // Ensure CardSetupManager exists in the scene
        var cardSetupManager = FindFirstObjectByType<CardSetupManager>();
        if (cardSetupManager == null)
        {
            Debug.LogWarning("[HomeBaseUI] CardSetupManager not found in scene! Creating one automatically...");
            cardSetupManager = CardSetupManager.EnsureExists();
        }
        else
        {
            Debug.Log("[HomeBaseUI] CardSetupManager found in scene.");
        }
        
        StartCoroutine(LoadPlayerDeckWithRetry());
        Debug.Log("[HomeBaseUI] Initialization complete.");
    }
    
    private void ValidateReferences()
    {
        Debug.Log("[HomeBaseUI] Validating references...");
        
        bool allRequiredReferencesValid = true;
        
        if (deckContainer == null)
        {
            Debug.LogError("[HomeBaseUI] Deck Container is not assigned!");
            allRequiredReferencesValid = false;
        }
        else
            Debug.Log("[HomeBaseUI] Deck Container is assigned.");
            
        if (handContainer == null)
        {
            Debug.LogError("[HomeBaseUI] Hand Container is not assigned!");
            allRequiredReferencesValid = false;
        }
        else
            Debug.Log("[HomeBaseUI] Hand Container is assigned.");
            
        if (cardPrefab == null)
        {
            Debug.LogError("[HomeBaseUI] Card Prefab is not assigned!");
            allRequiredReferencesValid = false;
        }
        else
            Debug.Log("[HomeBaseUI] Card Prefab is assigned.");
            
        if (deckCountText == null)
        {
            Debug.LogError("[HomeBaseUI] Deck Count Text is not assigned!");
            allRequiredReferencesValid = false;
        }
        else
            Debug.Log("[HomeBaseUI] Deck Count Text is assigned.");
            
        if (handCountText == null)
        {
            Debug.LogError("[HomeBaseUI] Hand Count Text is not assigned!");
            allRequiredReferencesValid = false;
        }
        else
            Debug.Log("[HomeBaseUI] Hand Count Text is assigned.");
            
        if (addToHandButton == null)
        {
            Debug.LogError("[HomeBaseUI] Add To Hand Button is not assigned!");
            allRequiredReferencesValid = false;
        }
        else
            Debug.Log("[HomeBaseUI] Add To Hand Button is assigned.");
            
        if (confirmHandButton == null)
        {
            Debug.LogError("[HomeBaseUI] Confirm Hand Button is not assigned!");
            allRequiredReferencesValid = false;
        }
        else
            Debug.Log("[HomeBaseUI] Confirm Hand Button is assigned.");
            
        if (refreshDeckButton == null)
        {
            Debug.LogError("[HomeBaseUI] Refresh Deck Button is not assigned!");
            allRequiredReferencesValid = false;
        }
        else
            Debug.Log("[HomeBaseUI] Refresh Deck Button is assigned.");
            
        // Navigation buttons are optional
        if (exploreMapButton == null)
            Debug.LogWarning("[HomeBaseUI] Explore Map Button is not assigned (optional).");
        else
            Debug.Log("[HomeBaseUI] Explore Map Button is assigned.");
            
        if (saveAndQuitButton == null)
            Debug.LogWarning("[HomeBaseUI] Save and Quit Button is not assigned (optional).");
        else
            Debug.Log("[HomeBaseUI] Save and Quit Button is assigned.");
            
        if (restartButton == null)
            Debug.LogWarning("[HomeBaseUI] Restart Button is not assigned (optional).");
        else
            Debug.Log("[HomeBaseUI] Restart Button is assigned.");
            
        if (!allRequiredReferencesValid)
        {
            Debug.LogError("[HomeBaseUI] Some required references are missing! Please check the inspector.");
        }
        else
        {
            Debug.Log("[HomeBaseUI] All required references are valid.");
        }
    }
    
    private void InitializeUI()
    {
        try
        {
            Debug.Log("[HomeBaseUI] Initializing UI...");
            
            if (handCountText != null)
            {
                handCountText.text = "Selected: 0/5";
                Debug.Log("[HomeBaseUI] Hand count text initialized.");
            }
                
            if (deckCountText != null)
            {
                deckCountText.text = "Deck: 0 cards";
                Debug.Log("[HomeBaseUI] Deck count text initialized.");
            }
                
            // Initialize containers
            if (deckContainer != null)
            {
                Debug.Log("[HomeBaseUI] Attempting to clear deck container...");
                ClearContainer(deckContainer);
                SetupContainerLayout(deckContainer, "Deck");
                Debug.Log("[HomeBaseUI] Deck container cleared and layout set up.");
                
                // Setup deck container highlight if not assigned
                if (deckContainerHighlight == null)
                {
                    SetupDeckContainerHighlight();
                }
            }
            else
            {
                Debug.LogError("[HomeBaseUI] Deck container is null during initialization!");
            }
                
            if (handContainer != null)
            {
                Debug.Log("[HomeBaseUI] Attempting to clear hand container...");
                ClearContainer(handContainer);
                SetupContainerLayout(handContainer, "Hand");
                Debug.Log("[HomeBaseUI] Hand container cleared and layout set up.");
                
                // Setup hand container highlight if not assigned
                if (handContainerHighlight == null)
                {
                    SetupHandContainerHighlight();
                }
            }
            else
            {
                Debug.LogError("[HomeBaseUI] Hand container is null during initialization!");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[HomeBaseUI] Error in InitializeUI: {e.Message}\n{e.StackTrace}");
        }
    }
    
    private void ClearContainer(Transform container)
    {
        try
        {
            if (container == null)
            {
                Debug.LogError("[HomeBaseUI] ClearContainer called with null container!");
                return;
            }

            Debug.Log($"[HomeBaseUI] Clearing container {container.name} with {container.childCount} children...");
            
            // Create a list of children to destroy
            List<GameObject> childrenToDestroy = new List<GameObject>();
            for (int i = 0; i < container.childCount; i++)
            {
                Transform child = container.GetChild(i);
                if (child != null)
                {
                    childrenToDestroy.Add(child.gameObject);
                }
            }

            // Destroy children outside the loop to avoid modification during iteration
            foreach (GameObject child in childrenToDestroy)
            {
                if (child != null)
                {
                    Debug.Log($"[HomeBaseUI] Destroying child: {child.name}");
                    Destroy(child);
                }
            }

            Debug.Log($"[HomeBaseUI] Container {container.name} cleared successfully.");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[HomeBaseUI] Error in ClearContainer: {e.Message}\n{e.StackTrace}");
        }
    }
    
    private void SetupContainerLayout(Transform container, string containerName)
    {
        try
        {
            if (container == null) return;
            RectTransform rectTransform = container.GetComponent<RectTransform>();
            if (rectTransform == null) return;

            // Set your new card size here!
            Vector2 cardSize = new Vector2(300, 400); // <-- Update to match your prefab
            Vector2 cardSpacing = new Vector2(20, 20); // Optional: increase for more space

            GridLayoutGroup grid = container.GetComponent<GridLayoutGroup>();
            if (grid == null) grid = container.gameObject.AddComponent<GridLayoutGroup>();

            grid.cellSize = cardSize;
            grid.spacing = cardSpacing;
            grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            grid.startAxis = GridLayoutGroup.Axis.Horizontal;
            grid.childAlignment = TextAnchor.UpperLeft;
            grid.constraint = GridLayoutGroup.Constraint.FixedRowCount;
            grid.constraintCount = 1;

            rectTransform.localScale = Vector3.one;

            if (containerName == "Deck")
            {
                // Anchor to top, stretch horizontally, and move down from the top info bar
                rectTransform.anchorMin = new Vector2(0, 1);
                rectTransform.anchorMax = new Vector2(1, 1);
                rectTransform.pivot = new Vector2(0.5f, 1);
                rectTransform.anchoredPosition = new Vector2(0, -100); // Move down from top (adjust as needed)
                rectTransform.sizeDelta = new Vector2(0, cardSize.y + 40); // Height for one row + some margin
            }
            else // Hand
            {
                // Anchor to bottom, stretch horizontally
                rectTransform.anchorMin = new Vector2(0, 0);
                rectTransform.anchorMax = new Vector2(1, 0);
                rectTransform.pivot = new Vector2(0.5f, 0);
                rectTransform.anchoredPosition = Vector2.zero;
                rectTransform.sizeDelta = new Vector2(0, cardSize.y + 40);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[HomeBaseUI] Error in SetupContainerLayout for {containerName}: {e.Message}\n{e.StackTrace}");
        }
    }
    
    private void SetupButtonListeners()
    {
        Debug.Log("[HomeBaseUI] Setting up button listeners...");
        
        if (refreshDeckButton != null)
        {
            refreshDeckButton.onClick.AddListener(RefreshDeck);
            Debug.Log("[HomeBaseUI] Refresh deck button listener added.");
        }
            
        if (confirmHandButton != null)
        {
            confirmHandButton.onClick.AddListener(ConfirmHandSelection);
            Debug.Log("[HomeBaseUI] Confirm hand button listener added.");
        }

        if (addToHandButton != null)
        {
            addToHandButton.onClick.AddListener(AddRandomCardToHand);
            Debug.Log("[HomeBaseUI] Add to hand button listener added.");
        }
        
        // Set up navigation button listeners
        if (exploreMapButton != null)
        {
            exploreMapButton.onClick.AddListener(OnExploreMapClicked);
            Debug.Log("[HomeBaseUI] Explore map button listener added.");
        }
        
        if (saveAndQuitButton != null)
        {
            saveAndQuitButton.onClick.AddListener(OnSaveAndQuitClicked);
            Debug.Log("[HomeBaseUI] Save and quit button listener added.");
        }
        
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartClicked);
            Debug.Log("[HomeBaseUI] Restart button listener added.");
        }
        
        if (testDragButton != null)
        {
            testDragButton.onClick.AddListener(() => StartCoroutine(TestDragEvents()));
            Debug.Log("[HomeBaseUI] Test drag button listener added.");
        }
    }
    
    private IEnumerator LoadPlayerDeckWithRetry()
    {
        int maxRetries = 50; // Try for about 5 seconds (50 frames × 0.1 seconds)
        int retryCount = 0;
        
        Debug.Log("[HomeBaseUI] Starting deck loading retry sequence...");
        
        while (retryCount < maxRetries)
        {
            Debug.Log($"[HomeBaseUI] Attempting to load player deck (attempt {retryCount + 1}/{maxRetries})...");
            
            if (LoadPlayerDeck())
            {
                Debug.Log("[HomeBaseUI] Successfully loaded player deck.");
                yield break; // Success, exit the coroutine
            }
            
            retryCount++;
            if (retryCount < maxRetries)
            {
                Debug.Log($"[HomeBaseUI] Deck not ready yet, retrying in 0.1 seconds... (Attempt {retryCount}/{maxRetries})");
                yield return new WaitForSeconds(0.1f);
            }
        }
        
        // If we get here, all retries failed - try to create fallback cards
        Debug.LogWarning("[HomeBaseUI] Failed to load player deck after all retries. Creating fallback cards...");
        CreateFallbackCards();
        
        // Try one more time after creating fallback cards
        if (LoadPlayerDeck())
        {
            Debug.Log("[HomeBaseUI] Successfully loaded player deck with fallback cards.");
        }
        else
        {
            Debug.LogError("[HomeBaseUI] Failed to load player deck even with fallback cards!");
        }
    }
    
    private bool LoadPlayerDeck()
    {
        try
        {
            if (PlayerDeckManager.Instance == null)
            {
                Debug.LogError("[HomeBaseUI] PlayerDeckManager is null when trying to load deck!");
                return false;
            }

            // Check if deck is ready, if not, wait for CardSetupManager to initialize it
            if (!PlayerDeckManager.Instance.IsDeckReady)
            {
                Debug.Log("[HomeBaseUI] Deck is not ready yet, checking if cards are available...");
                
                // Check if there are any available cards
                var availableCards = PlayerDeckManager.Instance.AllAvailableCards;
                Debug.Log($"[HomeBaseUI] Available cards count: {availableCards?.Count ?? 0}");
                
                if (availableCards != null && availableCards.Count > 0)
                {
                    Debug.Log($"[HomeBaseUI] Found {availableCards.Count} available cards, initializing deck...");
                    PlayerDeckManager.Instance.InitializeDeck();
                    
                    // Give it a moment to initialize
                    Debug.Log("[HomeBaseUI] Deck initialization called, checking if ready...");
                }
                else
                {
                    Debug.LogWarning("[HomeBaseUI] No available cards found. CardSetupManager may not have run yet.");
                    
                    // Check if CardSetupManager exists and try to trigger it
                    var cardSetupManager = FindFirstObjectByType<CardSetupManager>();
                    if (cardSetupManager != null)
                    {
                        Debug.Log("[HomeBaseUI] Found CardSetupManager, checking if it has initialized...");
                        // The CardSetupManager should have run in Awake/Start, but let's give it a moment
                        return false; // Not ready yet, will retry
                    }
                    else
                    {
                        Debug.LogWarning("[HomeBaseUI] CardSetupManager not found in scene. Will create fallback cards.");
                        return false; // Not ready yet, will retry
                    }
                }
            }
            
            currentDeck = PlayerDeckManager.Instance.GetCurrentDeck();
            Debug.Log($"[HomeBaseUI] Current deck size: {currentDeck?.Count ?? 0}");
            
            // If the deck is still empty after initialization attempt
            if (currentDeck == null || currentDeck.Count == 0)
            {
                Debug.LogWarning("[HomeBaseUI] Deck is still empty after initialization attempt.");
                return false;
            }
            
            if (currentDeck != null && currentDeck.Count > 0)
            {
                Debug.Log("[HomeBaseUI] Displaying deck and hand...");
                
                // Sync local lists with PlayerDeckManager
                if (PlayerDeckManager.Instance != null)
                {
                    selectedHand = new List<CardSO>(PlayerDeckManager.Instance.GetCurrentHand());
                }
                
                DisplayDeck();
                DisplayHand();
                UpdateHandCount();
                UpdateDeckCount();
                Debug.Log("[HomeBaseUI] Deck and hand displayed.");
                return true; // Success
            }
            else
            {
                Debug.LogWarning("[HomeBaseUI] Deck is still empty after initialization attempt.");
                return false;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[HomeBaseUI] Error in LoadPlayerDeck: {e.Message}\n{e.StackTrace}");
            return false;
        }
    }
    
    private void DisplayDeck()
    {
        if (deckContainer == null)
        {
            Debug.LogError("Deck container is not assigned!");
            return;
        }

        ClearContainer(deckContainer);
        
        // Get the current deck from PlayerDeckManager
        if (PlayerDeckManager.Instance != null)
        {
            currentDeck = PlayerDeckManager.Instance.GetCurrentDeck();
        }
        
        // Display current deck
        if (currentDeck != null)
        {
            foreach (var card in currentDeck)
            {
                if (card != null)
                {
                    CreateCardUI(card, deckContainer);
                }
            }
        }
        
        UpdateDeckCount();
    }
    
    private void DisplayHand()
    {
        try
        {
            if (handContainer == null)
            {
                Debug.LogError("[HomeBaseUI] Hand container is not assigned!");
                return;
            }

            Debug.Log("[HomeBaseUI] Clearing hand container...");
            ClearContainer(handContainer);
            
            // Display current hand
            if (PlayerDeckManager.Instance != null)
            {
                List<CardSO> currentHand = PlayerDeckManager.Instance.GetCurrentHand();
                Debug.Log($"[HomeBaseUI] Current hand size: {currentHand?.Count ?? 0}");
                
                if (currentHand != null)
                {
                    foreach (var card in currentHand)
                    {
                        if (card != null)
                        {
                            Debug.Log($"[HomeBaseUI] Creating UI for card: {card.cardName}");
                            CreateCardUI(card, handContainer);
                        }
                        else
                        {
                            Debug.LogWarning("[HomeBaseUI] Null card found in hand!");
                        }
                    }
                }
                else
                {
                    Debug.LogWarning("[HomeBaseUI] Current hand is null!");
                }
            }
            else
            {
                Debug.LogError("[HomeBaseUI] PlayerDeckManager.Instance is null!");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[HomeBaseUI] Error in DisplayHand: {e.Message}\n{e.StackTrace}");
        }
    }
    
    private void DisplayHandWithSnapping()
    {
        // Don't recreate cards, just reorder the existing ones
        ReorderCardsInContainer(handContainer, "Hand");
    }
    
    private void DisplayDeckWithSnapping()
    {
        // Don't recreate cards, just reorder the existing ones
        ReorderCardsInContainer(deckContainer, "Deck");
    }
    
    private void ReorderCardsInContainer(Transform container, string containerName)
    {
        if (container == null) return;
        
        Debug.Log($"[HomeBaseUI] Reordering cards in {containerName} container...");
        
        // Get all card UI components in the container
        CardUI[] cardUIs = container.GetComponentsInChildren<CardUI>();
        Debug.Log($"[HomeBaseUI] Found {cardUIs.Length} cards in {containerName} container");
        
        if (cardUIs.Length == 0) return;
        
        // Check if container has GridLayoutGroup
        GridLayoutGroup grid = container.GetComponent<GridLayoutGroup>();
        if (grid != null)
        {
            Debug.Log($"[HomeBaseUI] Using GridLayoutGroup for {containerName} container");
            // GridLayoutGroup will automatically position cards based on sibling index
            // We need to sort the cards by their current sibling index first
            System.Array.Sort(cardUIs, (a, b) => a.transform.GetSiblingIndex().CompareTo(b.transform.GetSiblingIndex()));
            
            // Then set the sibling indices in order
            for (int i = 0; i < cardUIs.Length; i++)
            {
                cardUIs[i].transform.SetSiblingIndex(i);
                Debug.Log($"[HomeBaseUI] Set {cardUIs[i].CardData?.cardName} to sibling index {i}");
            }
        }
        else
        {
            Debug.Log($"[HomeBaseUI] No GridLayoutGroup found, using manual positioning for {containerName}");
            // Manual positioning for containers without GridLayoutGroup
            float cardWidth = 250f; // Match the user's card size
            float spacing = 20f; // Space between cards
            float startX = 0f;
            
            // Position each card in sequence
            for (int i = 0; i < cardUIs.Length; i++)
            {
                CardUI cardUI = cardUIs[i];
                if (cardUI != null)
                {
                    // Calculate target position
                    float targetX = startX + (i * (cardWidth + spacing));
                    Vector3 targetPosition = new Vector3(targetX, 0, 0);
                    
                    // Move the card to its target position immediately
                    cardUI.transform.localPosition = targetPosition;
                    
                    Debug.Log($"[HomeBaseUI] Positioned {cardUI.CardData?.cardName} at index {i}, position {targetX}");
                }
            }
        }
    }
    
    private System.Collections.IEnumerator AnimateCardToPosition(Transform cardTransform, Vector3 targetPosition)
    {
        Vector3 startPosition = cardTransform.localPosition;
        float duration = 0.3f; // Animation duration
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            
            // Use smooth step for nice easing
            float smoothT = t * t * (3f - 2f * t);
            cardTransform.localPosition = Vector3.Lerp(startPosition, targetPosition, smoothT);
            
            yield return null;
        }
        
        // Ensure final position is exact
        cardTransform.localPosition = targetPosition;
    }
    
    private void CreateCardUI(CardSO card, Transform parent)
    {
        try
        {
            if (cardPrefab == null || parent == null || card == null)
            {
                Debug.LogError("[HomeBaseUI] Card prefab, parent transform, or card data is not assigned!");
                return;
            }

            Debug.Log($"[HomeBaseUI] Instantiating card UI for {card.cardName}...");
            GameObject cardObj = Instantiate(cardPrefab, parent);
            if (cardObj != null)
            {
                CardUI cardUI = cardObj.GetComponent<CardUI>();
                if (cardUI != null)
                {
                    Debug.Log($"[HomeBaseUI] Initializing card UI for {card.cardName}...");
                    cardUI.Initialize(card);
                    cardUI.OnCardSelected += HandleCardSelection;
                    cardUI.OnCardDragStarted += HandleCardDragStarted;
                    cardUI.OnCardDragEnded += HandleCardDragEnded;
                    Debug.Log($"[HomeBaseUI] Card UI initialized for {card.cardName} with drag events subscribed");
                    
                    // Test if the card UI can receive pointer events
                    var image = cardUI.GetComponent<Image>();
                    if (image != null)
                    {
                        Debug.Log($"[HomeBaseUI] Card {card.cardName} has Image component with raycastTarget: {image.raycastTarget}");
                    }
                    else
                    {
                        Debug.LogWarning($"[HomeBaseUI] Card {card.cardName} missing Image component for pointer events!");
                    }
                }
                else
                {
                    Debug.LogError($"[HomeBaseUI] CardUI component not found on prefab for {card.cardName}!");
                }
            }
            else
            {
                Debug.LogError($"[HomeBaseUI] Failed to instantiate card prefab for {card.cardName}!");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[HomeBaseUI] Error in CreateCardUI: {e.Message}\n{e.StackTrace}");
        }
    }
    
    private void HandleCardSelection(CardSO card)
    {
        Debug.Log($"[HomeBaseUI] HandleCardSelection called for: {card?.cardName}");
        
        // Clear previous selection
        ClearAllCardSelections();
        
        // Select the clicked card
        selectedCard = card;
        
        // Find and highlight the selected card UI
        CardUI[] allCardUIs = FindObjectsByType<CardUI>(FindObjectsSortMode.None);
        Debug.Log($"[HomeBaseUI] Found {allCardUIs.Length} CardUI components");
        
        foreach (var cardUI in allCardUIs)
        {
            if (cardUI.CardData == card)
            {
                cardUI.SetSelected(true);
                Debug.Log($"[HomeBaseUI] Set card as selected: {card.cardName}");
                break;
            }
        }
        
        Debug.Log($"[HomeBaseUI] Selected card: {card.cardName}");
    }
    
    private void HandleCardDragStarted(CardUI cardUI)
    {
        Debug.Log($"[HomeBaseUI] Started dragging card: {cardUI.CardData.cardName}");
        
        draggedCard = cardUI;
        
        // Show both container highlights
        if (handContainerHighlight != null)
        {
            handContainerHighlight.color = highlightColor;
        }
        if (deckContainerHighlight != null)
        {
            deckContainerHighlight.color = highlightColor;
        }
        
        // Start showing insertion points during drag
        StartCoroutine(UpdateInsertionPointDuringDrag());
    }
    
    private System.Collections.IEnumerator UpdateInsertionPointDuringDrag()
    {
        while (draggedCard != null && draggedCard != null)
        {
            UpdateInsertionPoint();
            yield return new WaitForSeconds(0.05f); // Update 20 times per second
        }
    }
    
    private void UpdateInsertionPoint()
    {
        if (draggedCard == null) return;

        Transform targetContainer = null;
        if (IsCardOverHandContainer(draggedCard))
            targetContainer = handContainer;
        else if (IsCardOverDeckContainer(draggedCard))
            targetContainer = deckContainer;

        if (targetContainer != null)
        {
            int insertIndex = GetInsertIndexFromMouse(targetContainer, Input.mousePosition);
            ShowInsertionIndicator(targetContainer, insertIndex);
        }
        else
        {
            HideInsertionIndicator();
        }
    }
    
    private void ShowInsertionPoint(Transform container, CardUI draggedCard)
    {
        // Calculate where the card should be inserted
        Vector3 insertionPosition = CalculateInsertionPosition(container, draggedCard);
        
        // Create or update insertion point
        if (currentInsertionPoint == null)
        {
            CreateInsertionPoint();
        }
        
        // Position the insertion point
        currentInsertionPoint.transform.SetParent(container, false);
        currentInsertionPoint.transform.localPosition = insertionPosition;
        currentInsertionPoint.SetActive(true);
    }
    
    private Vector3 CalculateInsertionPosition(Transform container, CardUI draggedCard)
    {
        // Get all cards in the container
        CardUI[] cards = container.GetComponentsInChildren<CardUI>();
        
        // Sort cards by X position
        System.Array.Sort(cards, (a, b) => a.transform.localPosition.x.CompareTo(b.transform.localPosition.x));
        
        // Find the insertion index based on dragged card position
        float draggedCardX = draggedCard.transform.localPosition.x;
        int insertionIndex = 0;
        
        for (int i = 0; i < cards.Length; i++)
        {
            if (draggedCardX < cards[i].transform.localPosition.x)
            {
                insertionIndex = i;
                break;
            }
            insertionIndex = i + 1;
        }
        
        // Calculate position for insertion
        float cardWidth = 250f; // Match the user's card size
        float spacing = 20f;
        float insertionX = insertionIndex * (cardWidth + spacing);
        
        return new Vector3(insertionX, 0, 0);
    }
    
    private void CreateInsertionPoint()
    {
        if (insertionPointPrefab != null)
        {
            currentInsertionPoint = Instantiate(insertionPointPrefab);
        }
        else
        {
            // Create a simple insertion point
            currentInsertionPoint = new GameObject("InsertionPoint");
            Image insertionImage = currentInsertionPoint.AddComponent<Image>();
            insertionImage.color = new Color(1f, 1f, 0f, 0.5f); // Yellow semi-transparent
            RectTransform rect = currentInsertionPoint.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(10f, 300f); // Thin vertical line
        }
    }
    
    private void RemoveInsertionPoint()
    {
        if (currentInsertionPoint != null)
        {
            currentInsertionPoint.SetActive(false);
        }
    }
    
    private void HandleCardDragEnded(CardUI cardUI)
    {
        Debug.Log($"[HomeBaseUI] Ended dragging card: {cardUI.CardData.cardName}");
        
        // Hide both container highlights
        if (handContainerHighlight != null)
        {
            handContainerHighlight.color = normalColor;
        }
        if (deckContainerHighlight != null)
        {
            deckContainerHighlight.color = normalColor;
        }
        
        // Remove insertion point
        RemoveInsertionPoint();
        
        Debug.Log($"[HomeBaseUI] Checking where card {cardUI.CardData.cardName} was dropped...");
        
        // Check if the card was dropped over the hand container (deck to hand)
        bool overHand = IsCardOverHandContainer(cardUI);
        bool overDeck = IsCardOverDeckContainer(cardUI);
        
        Debug.Log($"[HomeBaseUI] Over hand: {overHand}, Over deck: {overDeck}");
        
        if (overHand)
        {
            int insertIndex = GetInsertIndexFromMouse(handContainer, Input.mousePosition);
            Debug.Log($"[HomeBaseUI] Card dropped over hand container at index {insertIndex}");
            
            // Check if card is already in hand (reordering within hand)
            if (selectedHand.Contains(cardUI.CardData))
            {
                Debug.Log($"[HomeBaseUI] Reordering card {cardUI.CardData.cardName} within hand");
                ReorderCardInHand(cardUI.CardData, insertIndex);
            }
            else
            {
                Debug.Log($"[HomeBaseUI] Moving card {cardUI.CardData.cardName} from deck to hand");
                MoveCardToHand(cardUI.CardData, insertIndex);
            }
        }
        // Check if the card was dropped over the deck container (hand to deck)
        else if (overDeck)
        {
            int insertIndex = GetInsertIndexFromMouse(deckContainer, Input.mousePosition);
            Debug.Log($"[HomeBaseUI] Card dropped over deck container at index {insertIndex}");
            
            // Check if card is already in deck (reordering within deck)
            if (currentDeck.Contains(cardUI.CardData))
            {
                Debug.Log($"[HomeBaseUI] Reordering card {cardUI.CardData.cardName} within deck");
                ReorderCardInDeck(cardUI.CardData, insertIndex);
            }
            else
            {
                Debug.Log($"[HomeBaseUI] Moving card {cardUI.CardData.cardName} from hand to deck");
                MoveCardToDeck(cardUI.CardData, insertIndex);
            }
        }
        else
        {
            Debug.Log("[HomeBaseUI] Card dropped outside containers - no action taken");
        }
        
        // Clear selection after drag
        ClearAllCardSelections();
        selectedCard = null;
        draggedCard = null;
        HideInsertionIndicator();
    }
    
    private bool IsCardOverHandContainer(CardUI cardUI)
    {
        if (handContainer == null) return false;
        
        // Get the hand container's rect transform
        RectTransform handRect = handContainer.GetComponent<RectTransform>();
        if (handRect == null) return false;
        
        // Use the current mouse position instead of the card's position
        Vector2 mousePosition = Input.mousePosition;
        
        // Convert screen position to local position in hand container
        Vector2 localPoint;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(handRect, mousePosition, null, out localPoint))
        {
            Debug.Log($"[HomeBaseUI] Failed to convert mouse position to hand container local point");
            return false;
        }
        
        // Check if the point is within the hand container bounds
        bool isOver = handRect.rect.Contains(localPoint);
        Debug.Log($"[HomeBaseUI] Mouse over hand container: {isOver}, mouse: {mousePosition}, local: {localPoint}, rect: {handRect.rect}");
        return isOver;
    }
    
    private bool IsCardOverDeckContainer(CardUI cardUI)
    {
        if (deckContainer == null) return false;
        
        // Get the deck container's rect transform
        RectTransform deckRect = deckContainer.GetComponent<RectTransform>();
        if (deckRect == null) return false;
        
        // Use the current mouse position instead of the card's position
        Vector2 mousePosition = Input.mousePosition;
        
        // Convert screen position to local position in deck container
        Vector2 localPoint;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(deckRect, mousePosition, null, out localPoint))
        {
            Debug.Log($"[HomeBaseUI] Failed to convert mouse position to deck container local point");
            return false;
        }
        
        // Check if the point is within the deck container bounds
        bool isOver = deckRect.rect.Contains(localPoint);
        Debug.Log($"[HomeBaseUI] Mouse over deck container: {isOver}, mouse: {mousePosition}, local: {localPoint}, rect: {deckRect.rect}");
        return isOver;
    }
    
    private void MoveCardToHand(CardSO card, int insertIndex)
    {
        if (card == null) return;
        
        // Check if card is in deck (either currentDeck or PlayerDeckManager's deck)
        bool cardInDeck = currentDeck.Contains(card);
        if (!cardInDeck && PlayerDeckManager.Instance != null)
        {
            var managerDeck = PlayerDeckManager.Instance.GetCurrentDeck();
            cardInDeck = managerDeck.Contains(card);
        }
        
        if (!cardInDeck) return;
        
        // Remove from deck and add to hand at specific position
        currentDeck.Remove(card);
        if (PlayerDeckManager.Instance != null)
        {
            PlayerDeckManager.Instance.MoveCardFromDeckToHandAtPosition(card, insertIndex);
        }
        
        // Update local selectedHand list
        if (!selectedHand.Contains(card))
        {
            selectedHand.Insert(insertIndex, card);
        }
        else
        {
            // If card is already in selectedHand, reorder it
            selectedHand.Remove(card);
            selectedHand.Insert(insertIndex, card);
        }
        
        // Move the GameObject
        MoveCardGameObjectToContainer(card, deckContainer, handContainer, insertIndex);
        
        // Update counts
        UpdateDeckCount();
        UpdateHandCount();
    }
    
    private void MoveCardToDeck(CardSO card, int insertIndex)
    {
        if (card == null) return;
        
        // Check if card is in hand (either selectedHand or PlayerDeckManager's hand)
        bool cardInHand = selectedHand.Contains(card);
        if (!cardInHand && PlayerDeckManager.Instance != null)
        {
            var managerHand = PlayerDeckManager.Instance.GetCurrentHand();
            cardInHand = managerHand.Contains(card);
        }
        
        if (!cardInHand) return;
        
        // Remove from hand and add to deck at specific position
        selectedHand.Remove(card);
        if (PlayerDeckManager.Instance != null)
        {
            PlayerDeckManager.Instance.MoveCardFromHandToDeckAtPosition(card, insertIndex);
        }
        
        // Update local currentDeck list
        if (!currentDeck.Contains(card))
        {
            currentDeck.Insert(insertIndex, card);
        }
        else
        {
            // If card is already in currentDeck, reorder it
            currentDeck.Remove(card);
            currentDeck.Insert(insertIndex, card);
        }
        
        // Move the GameObject
        MoveCardGameObjectToContainer(card, handContainer, deckContainer, insertIndex);
        
        // Update counts
        UpdateDeckCount();
        UpdateHandCount();
    }
    
    private void MoveCardGameObjectToContainer(CardSO card, Transform fromContainer, Transform toContainer, int insertIndex)
    {
        CardUI[] cardUIs = fromContainer.GetComponentsInChildren<CardUI>();
        foreach (var cardUI in cardUIs)
        {
            if (cardUI.CardData == card)
            {
                cardUI.transform.SetParent(toContainer, false);
                cardUI.transform.SetSiblingIndex(insertIndex);
                
                // After moving the card, reorder all cards in the target container
                ReorderCardsInContainer(toContainer, toContainer == handContainer ? "Hand" : "Deck");
                return;
            }
        }
    }
    
    private void ReorderCardInHand(CardSO card, int newIndex)
    {
        if (card == null) return;
        
        Debug.Log($"[HomeBaseUI] Reordering card {card.cardName} in hand to position {newIndex}");
        
        // Remove from current position and insert at new position
        int oldIndex = selectedHand.IndexOf(card);
        selectedHand.Remove(card);
        newIndex = Mathf.Clamp(newIndex, 0, selectedHand.Count);
        selectedHand.Insert(newIndex, card);
        
        Debug.Log($"[HomeBaseUI] Card moved from position {oldIndex} to {newIndex} in hand");
        
        // Update PlayerDeckManager
        if (PlayerDeckManager.Instance != null)
        {
            PlayerDeckManager.Instance.SetCurrentHand(selectedHand);
        }
        
        // Move the GameObject to the new position
        CardUI[] cardUIs = handContainer.GetComponentsInChildren<CardUI>();
        foreach (var cardUI in cardUIs)
        {
            if (cardUI.CardData == card)
            {
                cardUI.transform.SetSiblingIndex(newIndex);
                Debug.Log($"[HomeBaseUI] Moved GameObject to sibling index {newIndex}");
                break;
            }
        }
        
        // Reorder all cards in the hand container to ensure proper layout
        ReorderCardsInContainer(handContainer, "Hand");
        UpdateHandCount();
    }
    
    private void ReorderCardInDeck(CardSO card, int newIndex)
    {
        if (card == null) return;
        
        Debug.Log($"[HomeBaseUI] Reordering card {card.cardName} in deck to position {newIndex}");
        
        // Remove from current position and insert at new position
        int oldIndex = currentDeck.IndexOf(card);
        currentDeck.Remove(card);
        newIndex = Mathf.Clamp(newIndex, 0, currentDeck.Count);
        currentDeck.Insert(newIndex, card);
        
        Debug.Log($"[HomeBaseUI] Card moved from position {oldIndex} to {newIndex} in deck");
        
        // Move the GameObject to the new position
        CardUI[] cardUIs = deckContainer.GetComponentsInChildren<CardUI>();
        foreach (var cardUI in cardUIs)
        {
            if (cardUI.CardData == card)
            {
                cardUI.transform.SetSiblingIndex(newIndex);
                Debug.Log($"[HomeBaseUI] Moved GameObject to sibling index {newIndex}");
                break;
            }
        }
        
        // Reorder all cards in the deck container to ensure proper layout
        ReorderCardsInContainer(deckContainer, "Deck");
        UpdateDeckCount();
    }
    
    private void ClearAllCardSelections()
    {
        CardUI[] allCardUIs = FindObjectsByType<CardUI>(FindObjectsSortMode.None);
        foreach (var cardUI in allCardUIs)
        {
            cardUI.SetSelected(false);
        }
    }
    
    private void UpdateHandCount()
    {
        if (handCountText != null)
        {
            if (PlayerDeckManager.Instance != null)
            {
                List<CardSO> currentHand = PlayerDeckManager.Instance.GetCurrentHand();
                int handCount = currentHand != null ? currentHand.Count : 0;
                handCountText.text = $"Hand: {handCount}/5";
                Debug.Log($"[HomeBaseUI] Updated hand count: {handCount}/5");
            }
            else
            {
                handCountText.text = "Hand: 0/5";
                Debug.LogWarning("[HomeBaseUI] PlayerDeckManager.Instance is null in UpdateHandCount");
            }
        }
    }
    
    private void UpdateDeckCount()
    {
        if (deckCountText != null)
        {
            if (PlayerDeckManager.Instance != null)
            {
                List<CardSO> deck = PlayerDeckManager.Instance.GetCurrentDeck();
                deckCountText.text = $"Deck: {deck.Count} cards";
            }
            else
            {
                deckCountText.text = $"Deck: {currentDeck.Count} cards";
            }
        }
    }
    
    private void RefreshDeck()
    {
        Debug.Log("[HomeBaseUI] Manual refresh requested.");
        
        // Try to find and trigger CardSetupManager if it exists
        var cardSetupManager = FindFirstObjectByType<CardSetupManager>();
        if (cardSetupManager != null)
        {
            Debug.Log("[HomeBaseUI] Found CardSetupManager, triggering test...");
            cardSetupManager.TestCardLoading();
        }
        
        StartCoroutine(LoadPlayerDeckWithRetry());
    }
    
    private void ConfirmHandSelection()
    {
        if (selectedHand.Count != 5)
        {
            Debug.LogWarning("Must select exactly 5 cards for your hand!");
            return;
        }
        
        PlayerDeckManager.Instance.SetCurrentHand(selectedHand);
        Debug.Log("Hand confirmed and saved!");
    }
    

    
    private void TestDeck()
    {
        // Create test deck
        List<CardSO> testDeck = new List<CardSO>();
        // Load your test cards here
        testDeck.Add(Resources.Load<CardSO>("Cards/TestCard1"));
        testDeck.Add(Resources.Load<CardSO>("Cards/TestCard2"));
        
        // Initialize the deck
        PlayerDeckManager.Instance.InitializeDeck(testDeck);
        
        // Display the deck
        DisplayDeck();
    }

    private void AddRandomCardToHand()
    {
        try
        {
            if (PlayerDeckManager.Instance != null)
            {
                // Check if hand is already full
                List<CardSO> currentHand = PlayerDeckManager.Instance.GetCurrentHand();
                if (currentHand != null && currentHand.Count >= 5)
                {
                    Debug.Log("[HomeBaseUI] Cannot add more cards - hand is full (5 cards maximum)");
                    return;
                }

                bool success = PlayerDeckManager.Instance.AddRandomCardToHand();
                if (success)
                {
                    // Update the UI to show the new card in hand
                    DisplayHand();
                    UpdateHandCount();
                    UpdateDeckCount();
                    Debug.Log("[HomeBaseUI] Successfully added card to hand.");
                }
                else
                {
                    if (PlayerDeckManager.Instance.GetCurrentDeck().Count == 0)
                    {
                        Debug.Log("[HomeBaseUI] Cannot add more cards - deck is empty!");
                    }
                    else
                    {
                        Debug.Log("[HomeBaseUI] Cannot add more cards - hand is full!");
                    }
                }
            }
            else
            {
                Debug.LogError("[HomeBaseUI] PlayerDeckManager.Instance is null!");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[HomeBaseUI] Error in AddRandomCardToHand: {e.Message}\n{e.StackTrace}");
        }
    }
    
    // Navigation Methods
    private void OnExploreMapClicked()
    {
        Debug.Log("[HomeBaseUI] Explore map button clicked.");
        if (SceneController.Instance != null)
        {
            SceneController.Instance.GoToExploreMap();
        }
        else
        {
            Debug.LogError("[HomeBaseUI] SceneController not found!");
        }
    }
    
    private void OnSaveAndQuitClicked()
    {
        Debug.Log("[HomeBaseUI] Save and quit button clicked.");
        if (SceneController.Instance != null)
        {
            SceneController.Instance.SaveAndQuit();
        }
        else
        {
            Debug.LogError("[HomeBaseUI] SceneController not found!");
        }
    }
    
    private void OnRestartClicked()
    {
        Debug.Log("[HomeBaseUI] Restart button clicked.");
        if (SceneController.Instance != null)
        {
            SceneController.Instance.RestartGame();
        }
        else
        {
            Debug.LogError("[HomeBaseUI] SceneController not found!");
        }
    }
    
    private void CreateFallbackCards()
    {
        try
        {
            Debug.Log("[HomeBaseUI] Creating fallback cards...");
            
            if (PlayerDeckManager.Instance == null)
            {
                Debug.LogError("[HomeBaseUI] PlayerDeckManager is null when creating fallback cards!");
                return;
            }
            
            // Create basic fallback cards
            var fallbackCards = new List<CardSO>();
            
            // Basic Attack
            var basicAttack = ScriptableObject.CreateInstance<CardSO>();
            basicAttack.cardName = "Basic Attack";
            basicAttack.description = "Deal 5 damage to target";
            basicAttack.cardType = CardType.Fight;
            basicAttack.rarity = Rarity.Common;
            basicAttack.energyCost = 1;
            basicAttack.basePower = 5;
            basicAttack.baseHealing = 0;
            basicAttack.isConsumable = false;
            basicAttack.canBeModified = true;
            fallbackCards.Add(basicAttack);
            
            // Basic Defend
            var basicDefend = ScriptableObject.CreateInstance<CardSO>();
            basicDefend.cardName = "Basic Defend";
            basicDefend.description = "Gain 5 block";
            basicDefend.cardType = CardType.Fight;
            basicDefend.rarity = Rarity.Common;
            basicDefend.energyCost = 1;
            basicDefend.basePower = 0;
            basicDefend.baseHealing = 5;
            basicDefend.isConsumable = false;
            basicDefend.canBeModified = true;
            fallbackCards.Add(basicDefend);
            
            // Basic Heal
            var basicHeal = ScriptableObject.CreateInstance<CardSO>();
            basicHeal.cardName = "Basic Heal";
            basicHeal.description = "Heal 3 HP";
            basicHeal.cardType = CardType.Energy;
            basicHeal.rarity = Rarity.Common;
            basicHeal.energyCost = 1;
            basicHeal.basePower = 0;
            basicHeal.baseHealing = 3;
            basicHeal.isConsumable = false;
            basicHeal.canBeModified = true;
            fallbackCards.Add(basicHeal);
            
            // Add a few more cards for variety
            // Energy Card
            var energyCard = ScriptableObject.CreateInstance<CardSO>();
            energyCard.cardName = "Energy Boost";
            energyCard.description = "Gain 2 energy";
            energyCard.cardType = CardType.Energy;
            energyCard.rarity = Rarity.Common;
            energyCard.energyCost = 0;
            energyCard.basePower = 0;
            energyCard.baseHealing = 0;
            energyCard.isConsumable = true;
            energyCard.canBeModified = true;
            energyCard.energyGain = 2;
            fallbackCards.Add(energyCard);
            
            // Explore Card
            var exploreCard = ScriptableObject.CreateInstance<CardSO>();
            exploreCard.cardName = "Scout";
            exploreCard.description = "Explore the area";
            exploreCard.cardType = CardType.Explore;
            exploreCard.rarity = Rarity.Common;
            exploreCard.energyCost = 1;
            exploreCard.basePower = 0;
            exploreCard.baseHealing = 0;
            exploreCard.isConsumable = false;
            exploreCard.canBeModified = true;
            fallbackCards.Add(exploreCard);
            
            // Add all fallback cards to the deck manager
            foreach (var card in fallbackCards)
            {
                // Assign card image based on rarity
                if (CardImageManager.Instance != null)
                {
                    CardImageManager.Instance.AssignCardImage(card);
                }
                
                PlayerDeckManager.Instance.AddAvailableCard(card);
                Debug.Log($"[HomeBaseUI] Added fallback card: {card.cardName}");
            }
            
            Debug.Log($"[HomeBaseUI] Created {fallbackCards.Count} fallback cards.");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[HomeBaseUI] Error creating fallback cards: {e.Message}\n{e.StackTrace}");
        }
    }

    private void SetupHandContainerHighlight()
    {
        if (handContainer == null) return;
        
        // Create a highlight image as a child of the hand container
        GameObject highlightObj = new GameObject("HandContainerHighlight");
        highlightObj.transform.SetParent(handContainer, false);
        
        handContainerHighlight = highlightObj.AddComponent<Image>();
        handContainerHighlight.color = normalColor;
        
        // Set the highlight to fill the entire hand container
        RectTransform highlightRect = highlightObj.GetComponent<RectTransform>();
        highlightRect.anchorMin = Vector2.zero;
        highlightRect.anchorMax = Vector2.one;
        highlightRect.sizeDelta = Vector2.zero;
        highlightRect.anchoredPosition = Vector2.zero;
        
        // Make sure the highlight is behind other UI elements
        Canvas canvas = highlightObj.GetComponent<Canvas>();
        if (canvas == null)
            canvas = highlightObj.AddComponent<Canvas>();
        canvas.overrideSorting = true;
        canvas.sortingOrder = -1;
        
        Debug.Log("[HomeBaseUI] Created hand container highlight");
    }

    private void SetupDeckContainerHighlight()
    {
        if (deckContainer == null) return;
        
        // Create a highlight image as a child of the deck container
        GameObject highlightObj = new GameObject("DeckContainerHighlight");
        highlightObj.transform.SetParent(deckContainer, false);
        
        deckContainerHighlight = highlightObj.AddComponent<Image>();
        deckContainerHighlight.color = normalColor;
        
        // Set the highlight to fill the entire deck container
        RectTransform highlightRect = highlightObj.GetComponent<RectTransform>();
        highlightRect.anchorMin = Vector2.zero;
        highlightRect.anchorMax = Vector2.one;
        highlightRect.sizeDelta = Vector2.zero;
        highlightRect.anchoredPosition = Vector2.zero;
        
        // Make sure the highlight is behind other UI elements
        Canvas canvas = highlightObj.GetComponent<Canvas>();
        if (canvas == null)
            canvas = highlightObj.AddComponent<Canvas>();
        canvas.overrideSorting = true;
        canvas.sortingOrder = -1;
        
        Debug.Log("[HomeBaseUI] Created deck container highlight");
    }

    private int GetInsertIndexFromMouse(Transform container, Vector2 mousePosition)
    {
        if (container == null) return 0;
        
        // Convert mouse position to local position in container
        RectTransform containerRect = container.GetComponent<RectTransform>();
        if (containerRect == null) return 0;
        
        Vector2 localPoint;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(containerRect, mousePosition, null, out localPoint))
        {
            Debug.Log($"[HomeBaseUI] Failed to convert mouse position to local point in {container.name}");
            return container.childCount; // If conversion fails, append to end
        }
        
        Debug.Log($"[HomeBaseUI] Mouse local position in {container.name}: {localPoint}, container has {container.childCount} children");
        
        // Find the insertion index based on X position
        int insertIndex = 0;
        for (int i = 0; i < container.childCount; i++)
        {
            RectTransform childRect = container.GetChild(i) as RectTransform;
            if (childRect != null)
            {
                Debug.Log($"[HomeBaseUI] Child {i} local position: {childRect.localPosition.x}");
                // Compare local X positions
                if (localPoint.x < childRect.localPosition.x)
                {
                    insertIndex = i;
                    Debug.Log($"[HomeBaseUI] Inserting at index {i} (before child {i})");
                    break;
                }
                insertIndex = i + 1;
            }
        }
        
        Debug.Log($"[HomeBaseUI] Final insert index: {insertIndex}");
        return insertIndex;
    }

    private void ShowInsertionIndicator(Transform container, int insertIndex)
    {
        if (currentInsertionIndicator == null)
        {
            if (insertionIndicatorPrefab != null)
                currentInsertionIndicator = Instantiate(insertionIndicatorPrefab, container);
            else
            {
                // Create a simple vertical line
                currentInsertionIndicator = new GameObject("InsertionIndicator");
                var img = currentInsertionIndicator.AddComponent<Image>();
                img.color = Color.yellow;
                var rect = currentInsertionIndicator.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(8, 300); // 8px wide, 300px tall
            }
        }
        currentInsertionIndicator.transform.SetParent(container, false);
        currentInsertionIndicator.SetActive(true);

        // Set sibling index so it appears at the right spot
        currentInsertionIndicator.transform.SetSiblingIndex(insertIndex);
    }

    private void HideInsertionIndicator()
    {
        if (currentInsertionIndicator != null)
            currentInsertionIndicator.SetActive(false);
    }
    
    private System.Collections.IEnumerator TestDragEvents()
    {
        Debug.Log("[HomeBaseUI] Testing drag events...");
        
        // Find all CardUI components
        CardUI[] allCardUIs = FindObjectsByType<CardUI>(FindObjectsSortMode.None);
        Debug.Log($"[HomeBaseUI] Found {allCardUIs.Length} CardUI components");
        
        foreach (var cardUI in allCardUIs)
        {
            Debug.Log($"[HomeBaseUI] Card: {cardUI.CardData?.cardName}, GameObject: {cardUI.gameObject.name}");
            
            // Check if the card has the required components
            var image = cardUI.GetComponent<Image>();
            var rectTransform = cardUI.GetComponent<RectTransform>();
            var canvasGroup = cardUI.GetComponent<CanvasGroup>();
            
            Debug.Log($"[HomeBaseUI] - Image: {image != null}, raycastTarget: {image?.raycastTarget}");
            Debug.Log($"[HomeBaseUI] - RectTransform: {rectTransform != null}, size: {rectTransform?.sizeDelta}");
            Debug.Log($"[HomeBaseUI] - CanvasGroup: {canvasGroup != null}, alpha: {canvasGroup?.alpha}");
            
            // Test if the card is active and visible
            Debug.Log($"[HomeBaseUI] - Active: {cardUI.gameObject.activeInHierarchy}, Position: {cardUI.transform.position}");
        }
        
        // Check if EventSystem exists
        var eventSystem = FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>();
        if (eventSystem != null)
        {
            Debug.Log($"[HomeBaseUI] EventSystem found: {eventSystem.name}");
        }
        else
        {
            Debug.LogError("[HomeBaseUI] No EventSystem found in scene!");
        }
        
        // Check if Canvas exists
        var canvas = FindFirstObjectByType<Canvas>();
        if (canvas != null)
        {
            Debug.Log($"[HomeBaseUI] Canvas found: {canvas.name}, renderMode: {canvas.renderMode}");
        }
        else
        {
            Debug.LogError("[HomeBaseUI] No Canvas found in scene!");
        }
        
        // Test manual drag event trigger
        if (allCardUIs.Length > 0)
        {
            Debug.Log("[HomeBaseUI] Testing manual drag event trigger...");
            HandleCardDragStarted(allCardUIs[0]);
            yield return new WaitForSeconds(0.1f);
            HandleCardDragEnded(allCardUIs[0]);
        }
    }
} 