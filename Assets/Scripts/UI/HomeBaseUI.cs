using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
    private Transform draggedCardOriginalContainer; // Track where the card originally came from
    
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
    
    [Header("Starting Hand Requirement")]
    [SerializeField] private GameObject startingHandRequirementPanel;
    [SerializeField] private TextMeshProUGUI requirementText;
    [SerializeField] private Button confirmStartingHandButton;

    [Header("Game Reset")]
    [SerializeField] private Button resetGameButton;
    [SerializeField] private GameObject resetConfirmationPanel;
    [SerializeField] private Button confirmResetButton;
    [SerializeField] private Button cancelResetButton;

    private bool hasConfirmedStartingHand = false;
    
    private void Awake()
    {
        Debug.Log("[HomeBaseUI] Awake called.");
    }
    
    private void Start()
    {
        Debug.Log("[HomeBaseUI] Initializing...");
        
        // Reset player health to full when returning to home base
        ResetPlayerHealthOnReturn();
        
        // Setup UI elements
        SetupUI();
        
        // Setup button listeners
        SetupButtonListeners();
        
        // Setup card management
        SetupCardManagement();
        
        // Load saved progress if available
        LoadSavedProgress();
        
        // Force refresh deck display after initialization
        StartCoroutine(RefreshDeckAfterInitialization());
        
        Debug.Log("[HomeBaseUI] Initialization complete.");
    }
    
    private IEnumerator RefreshDeckAfterInitialization()
    {
        // Wait for managers to be ready
        int maxWaitFrames = 100; // Wait up to 100 frames (about 2 seconds)
        int waitCount = 0;
        
        while (waitCount < maxWaitFrames)
        {
            if (PlayerDeckManager.Instance != null && 
                PlayerDeckManager.Instance.GetCurrentDeck() != null &&
                PlayerDeckManager.Instance.GetCurrentDeck().Count > 0)
            {
                Debug.Log("[HomeBaseUI] Managers are ready, refreshing deck display...");
                ForceRefreshDeckDisplay();
                yield break;
            }
            
            waitCount++;
            yield return null;
        }
        
        Debug.LogWarning("[HomeBaseUI] Timed out waiting for managers to be ready for deck refresh");
    }
    
    private void ValidateReferences()
    {
        bool allRequiredReferencesValid = true;
        
        if (deckContainer == null)
        {
            Debug.LogError("[HomeBaseUI] Deck Container is not assigned!");
            allRequiredReferencesValid = false;
        }
            
        if (handContainer == null)
        {
            Debug.LogError("[HomeBaseUI] Hand Container is not assigned!");
            allRequiredReferencesValid = false;
        }
            
        if (cardPrefab == null)
        {
            Debug.LogError("[HomeBaseUI] Card Prefab is not assigned!");
            allRequiredReferencesValid = false;
        }
            
        if (deckCountText == null)
        {
            Debug.LogError("[HomeBaseUI] Deck Count Text is not assigned!");
            allRequiredReferencesValid = false;
        }
            
        if (handCountText == null)
        {
            Debug.LogError("[HomeBaseUI] Hand Count Text is not assigned!");
            allRequiredReferencesValid = false;
        }
            
        if (addToHandButton == null)
        {
            Debug.LogError("[HomeBaseUI] Add To Hand Button is not assigned!");
            allRequiredReferencesValid = false;
        }
            
        if (confirmHandButton == null)
        {
            Debug.LogError("[HomeBaseUI] Confirm Hand Button is not assigned!");
            allRequiredReferencesValid = false;
        }
            
        if (refreshDeckButton == null)
        {
            Debug.LogError("[HomeBaseUI] Refresh Deck Button is not assigned!");
            allRequiredReferencesValid = false;
        }
            
        // Navigation buttons are optional
        if (exploreMapButton == null)
            Debug.LogWarning("[HomeBaseUI] Explore Map Button is not assigned (optional).");
            
        if (saveAndQuitButton == null)
            Debug.LogWarning("[HomeBaseUI] Save and Quit Button is not assigned (optional).");
            
        if (restartButton == null)
            Debug.LogWarning("[HomeBaseUI] Restart Button is not assigned (optional).");
            
        // Validate drag and drop components
        if (handContainerHighlight == null)
        {
            Debug.Log("[HomeBaseUI] Hand Container Highlight will be created automatically during initialization.");
        }
            
        if (deckContainerHighlight == null)
        {
            Debug.Log("[HomeBaseUI] Deck Container Highlight will be created automatically during initialization.");
        }
            
        // Check if containers have RectTransform components
        if (deckContainer != null)
        {
            var deckRect = deckContainer.GetComponent<RectTransform>();
            if (deckRect == null)
            {
                Debug.LogError("[HomeBaseUI] Deck Container missing RectTransform component!");
                allRequiredReferencesValid = false;
            }
        }
        
        if (handContainer != null)
        {
            var handRect = handContainer.GetComponent<RectTransform>();
            if (handRect == null)
            {
                Debug.LogError("[HomeBaseUI] Hand Container missing RectTransform component!");
                allRequiredReferencesValid = false;
            }
        }
            
        if (!allRequiredReferencesValid)
        {
            Debug.LogError("[HomeBaseUI] Some required references are missing! Please check the inspector.");
        }
    }
    
    private void InitializeUI()
    {
        try
        {
            if (handCountText != null)
            {
                handCountText.text = "Selected: 0/5"; // Fixed: Changed from 4 to 5 to match starting hand requirement
            }
                
            if (deckCountText != null)
            {
                deckCountText.text = "Deck: 0 cards";
            }
                
            // Initialize containers
            if (deckContainer != null)
            {
                ClearContainer(deckContainer);
                SetupContainerLayout(deckContainer, "Deck");
                
                // Setup deck container highlight if not assigned
                if (deckContainerHighlight == null)
                {
                    SetupDeckContainerHighlight();
                    
                    // Verify the highlight was created successfully
                    if (deckContainerHighlight == null)
                    {
                        Debug.LogError("[HomeBaseUI] Failed to create deck container highlight!");
                    }
                }
            }
            else
            {
                Debug.LogError("[HomeBaseUI] Deck container is null during initialization!");
            }
                
            if (handContainer != null)
            {
                ClearContainer(handContainer);
                SetupContainerLayout(handContainer, "Hand");
                
                // Setup hand container highlight if not assigned
                if (handContainerHighlight == null)
                {
                    SetupHandContainerHighlight();
                    
                    // Verify the highlight was created successfully
                    if (handContainerHighlight == null)
                    {
                        Debug.LogError("[HomeBaseUI] Failed to create hand container highlight!");
                    }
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

            int childCount = container.childCount;
            Debug.Log($"[HomeBaseUI] ClearContainer: Starting to clear {container.name}, current childCount: {childCount}");
            
            if (childCount == 0)
            {
                Debug.Log($"[HomeBaseUI] ClearContainer: {container.name} already empty, nothing to clear");
                return;
            }

            // Create a list of children to destroy
            List<GameObject> childrenToDestroy = new List<GameObject>();
            for (int i = 0; i < container.childCount; i++)
            {
                Transform child = container.GetChild(i);
                if (child != null)
                {
                    childrenToDestroy.Add(child.gameObject);
                    Debug.Log($"[HomeBaseUI] ClearContainer: Marking child {i} for destruction: {child.name}");
                }
            }

            // Destroy children outside the loop to avoid modification during iteration
            foreach (GameObject child in childrenToDestroy)
            {
                if (child != null)
                {
                    Debug.Log($"[HomeBaseUI] ClearContainer: Destroying child: {child.name}");
                    DestroyImmediate(child);
                }
            }
            
            // Force a frame update to ensure destruction is processed
            Canvas.ForceUpdateCanvases();
            
            int remainingChildren = container.childCount;
            Debug.Log($"[HomeBaseUI] ClearContainer: Finished clearing {container.name}, remaining children: {remainingChildren}");
            
            if (remainingChildren > 0)
            {
                Debug.LogWarning($"[HomeBaseUI] ClearContainer: {container.name} still has {remainingChildren} children after clearing!");
                // Try to force destroy any remaining children
                for (int i = container.childCount - 1; i >= 0; i--)
                {
                    Transform remainingChild = container.GetChild(i);
                    if (remainingChild != null)
                    {
                        Debug.LogWarning($"[HomeBaseUI] ClearContainer: Force destroying remaining child: {remainingChild.name}");
                        DestroyImmediate(remainingChild.gameObject);
                    }
                }
                Canvas.ForceUpdateCanvases();
                Debug.Log($"[HomeBaseUI] ClearContainer: After force destroy, {container.name} childCount: {container.childCount}");
            }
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
            if (container == null) 
            {
                Debug.LogError($"[HomeBaseUI] SetupContainerLayout: Container is null for {containerName}");
                return;
            }
            
            RectTransform rectTransform = container.GetComponent<RectTransform>();
            if (rectTransform == null) 
            {
                Debug.LogError($"[HomeBaseUI] SetupContainerLayout: RectTransform is null for {containerName}");
                return;
            }

            // Set your new card size here!
            Vector2 cardSize = new Vector2(300, 400); // <-- Update to match your prefab
            Vector2 cardSpacing = new Vector2(20, 20); // Optional: increase for more space

            GridLayoutGroup grid = container.GetComponent<GridLayoutGroup>();
            if (grid == null) 
            {
                Debug.Log($"[HomeBaseUI] SetupContainerLayout: Adding GridLayoutGroup to {containerName}");
                grid = container.gameObject.AddComponent<GridLayoutGroup>();
            }

            // Apply the new settings
            grid.cellSize = cardSize;
            grid.spacing = cardSpacing;
            grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            grid.startAxis = GridLayoutGroup.Axis.Horizontal;
            grid.childAlignment = TextAnchor.UpperLeft;
            grid.constraint = GridLayoutGroup.Constraint.FixedRowCount;
            grid.constraintCount = 1;
            
            // Ensure GridLayoutGroup is enabled
            grid.enabled = true;

            rectTransform.localScale = Vector3.one;

            // CRITICAL: Ensure the container doesn't block pointer events AND is visible
            var containerImage = container.GetComponent<Image>();
            if (containerImage != null)
            {
                // CRITICAL FIX: The DeckContainer has alpha 0! Make it visible
                if (containerImage.color.a == 0)
                {
                    Debug.Log($"[HomeBaseUI] SetupContainerLayout: FIXED - {containerName} container had alpha 0, now visible");
                    containerImage.color = new Color(containerImage.color.r, containerImage.color.g, containerImage.color.b, 1f);
                    Debug.Log($"[HomeBaseUI] SetupContainerLayout: Fixed {containerName} container alpha to: {containerImage.color.a}");
                }
                
                // Only disable raycast if the container doesn't need to receive events
                if (containerName == "Deck" || containerName == "Hand")
                {
                    containerImage.raycastTarget = false;
                }
            }

            if (containerName == "Deck")
            {
                // Anchor to top, stretch horizontally, and move down from the top info bar
                rectTransform.anchorMin = new Vector2(0, 1);
                rectTransform.anchorMax = new Vector2(1, 1);
                rectTransform.pivot = new Vector2(0.5f, 1);
                rectTransform.anchoredPosition = new Vector2(0, -100); // Move down from top (adjust as needed)
                // Don't set width to 0 - let it expand based on content
                // The actual width will be calculated in DisplayDeck() based on card count
                rectTransform.sizeDelta = new Vector2(cardSize.x + 40, cardSize.y + 40);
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
            
            // Debug: Log the actual settings after setup
            Debug.Log($"[HomeBaseUI] SetupContainerLayout: {containerName} GridLayout settings - CellSize: {grid.cellSize}, Spacing: {grid.spacing}, Constraint: {grid.constraint}, ConstraintCount: {grid.constraintCount}, Enabled: {grid.enabled}");
            Debug.Log($"[HomeBaseUI] SetupContainerLayout: {containerName} RectTransform - AnchoredPosition: {rectTransform.anchoredPosition}, SizeDelta: {rectTransform.sizeDelta}, LocalScale: {rectTransform.localScale}");
            
            // Final check: ensure GridLayoutGroup is enabled
            if (!grid.enabled)
            {
                Debug.LogError($"[HomeBaseUI] SetupContainerLayout: {containerName} GridLayoutGroup is disabled after setup! This is a critical error.");
            }
            else
            {
                Debug.Log($"[HomeBaseUI] SetupContainerLayout: {containerName} GridLayoutGroup is properly enabled");
            }
            
            // Force the GridLayoutGroup to process its layout
            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
            
            // Additional validation: check if GridLayoutGroup is still enabled after layout rebuild
            if (!grid.enabled)
            {
                Debug.LogError($"[HomeBaseUI] SetupContainerLayout: {containerName} GridLayoutGroup became disabled after layout rebuild! This is a critical error.");
            }
            
            // Final validation: ensure GridLayoutGroup is properly configured and enabled
            Debug.Log($"[HomeBaseUI] SetupContainerLayout: {containerName} Final validation - GridLayoutGroup enabled: {grid.enabled}, cellSize: {grid.cellSize}, spacing: {grid.spacing}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[HomeBaseUI] Error in SetupContainerLayout for {containerName}: {e.Message}\n{e.StackTrace}");
        }
    }
    
    private void ValidateAndFixGridLayoutGroup(Transform container, string containerName)
    {
        try
        {
            if (container == null) return;
            
            var gridLayout = container.GetComponent<GridLayoutGroup>();
            if (gridLayout == null)
            {
                Debug.LogError($"[HomeBaseUI] ValidateAndFixGridLayoutGroup: {containerName} missing GridLayoutGroup component!");
                return;
            }
            
            // Check if the GridLayoutGroup settings match our intended configuration
            Vector2 intendedCellSize = new Vector2(300, 400);
            Vector2 intendedSpacing = new Vector2(20, 20);
            
            bool needsUpdate = false;
            
            if (gridLayout.cellSize != intendedCellSize)
            {
                Debug.Log($"[HomeBaseUI] ValidateAndFixGridLayoutGroup: {containerName} cellSize mismatch - Current: {gridLayout.cellSize}, Intended: {intendedCellSize}");
                gridLayout.cellSize = intendedCellSize;
                needsUpdate = true;
            }
            
            if (gridLayout.spacing != intendedSpacing)
            {
                Debug.Log($"[HomeBaseUI] ValidateAndFixGridLayoutGroup: {containerName} spacing mismatch - Current: {gridLayout.spacing}, Intended: {intendedSpacing}");
                gridLayout.spacing = intendedSpacing;
                needsUpdate = true;
            }
            
            // Check and fix padding to ensure cards aren't positioned outside visible area
            RectOffset intendedPadding = new RectOffset(10, 10, 10, 10);
            if (gridLayout.padding.left != intendedPadding.left || 
                gridLayout.padding.right != intendedPadding.right || 
                gridLayout.padding.top != intendedPadding.top || 
                gridLayout.padding.bottom != intendedPadding.bottom)
            {
                Debug.Log($"[HomeBaseUI] ValidateAndFixGridLayoutGroup: {containerName} padding mismatch - Current: {gridLayout.padding}, Intended: {intendedPadding}");
                gridLayout.padding = intendedPadding;
                needsUpdate = true;
            }
            
            if (containerName == "Deck" && gridLayout.constraint != GridLayoutGroup.Constraint.FixedRowCount)
            {
                Debug.Log($"[HomeBaseUI] ValidateAndFixGridLayoutGroup: {containerName} constraint mismatch - Current: {gridLayout.constraint}, Intended: FixedRowCount");
                gridLayout.constraint = GridLayoutGroup.Constraint.FixedRowCount;
                gridLayout.constraintCount = 1;
                needsUpdate = true;
            }
            else if (containerName == "Hand" && gridLayout.constraint != GridLayoutGroup.Constraint.FixedRowCount)
            {
                Debug.Log($"[HomeBaseUI] ValidateAndFixGridLayoutGroup: {containerName} constraint mismatch - Current: {gridLayout.constraint}, Intended: FixedRowCount");
                gridLayout.constraint = GridLayoutGroup.Constraint.FixedRowCount;
                gridLayout.constraintCount = 1;
                needsUpdate = true;
            }
            
            // Ensure constraintCount is 1 for single row layout
            if (gridLayout.constraintCount != 1)
            {
                Debug.Log($"[HomeBaseUI] ValidateAndFixGridLayoutGroup: {containerName} constraintCount mismatch - Current: {gridLayout.constraintCount}, Intended: 1");
                gridLayout.constraintCount = 1;
                needsUpdate = true;
            }
            
            // Note: childControlWidth, childControlHeight, childForceExpandWidth, and childForceExpandHeight
            // are properties of LayoutGroup, not GridLayoutGroup specifically in Unity.
            // GridLayoutGroup inherits from LayoutGroup, so these properties should be available,
            // but they might not be accessible in all Unity versions. Removing for compatibility.
            
            // Ensure proper start corner and axis for horizontal layout
            if (gridLayout.startCorner != GridLayoutGroup.Corner.UpperLeft)
            {
                Debug.Log($"[HomeBaseUI] ValidateAndFixGridLayoutGroup: {containerName} startCorner mismatch - Current: {gridLayout.startCorner}, Intended: UpperLeft");
                gridLayout.startCorner = GridLayoutGroup.Corner.UpperLeft;
                needsUpdate = true;
            }
            
            if (gridLayout.startAxis != GridLayoutGroup.Axis.Horizontal)
            {
                Debug.Log($"[HomeBaseUI] ValidateAndFixGridLayoutGroup: {containerName} startAxis mismatch - Current: {gridLayout.startAxis}, Intended: Horizontal");
                gridLayout.startAxis = GridLayoutGroup.Axis.Horizontal;
                needsUpdate = true;
            }
            
            // Ensure proper child alignment for horizontal layout
            if (gridLayout.childAlignment != TextAnchor.UpperLeft)
            {
                Debug.Log($"[HomeBaseUI] ValidateAndFixGridLayoutGroup: {containerName} childAlignment mismatch - Current: {gridLayout.childAlignment}, Intended: UpperLeft");
                gridLayout.childAlignment = TextAnchor.UpperLeft;
                needsUpdate = true;
            }
            
            if (needsUpdate)
            {
                Debug.Log($"[HomeBaseUI] ValidateAndFixGridLayoutGroup: Updated {containerName} GridLayoutGroup settings");
                // Force the layout to update
                LayoutRebuilder.ForceRebuildLayoutImmediate(container.GetComponent<RectTransform>());
            }
            else
            {
                Debug.Log($"[HomeBaseUI] ValidateAndFixGridLayoutGroup: {containerName} GridLayoutGroup settings are correct");
            }
            
            // Always ensure the GridLayoutGroup is enabled and force a layout update
            if (!gridLayout.enabled)
            {
                Debug.LogWarning($"[HomeBaseUI] ValidateAndFixGridLayoutGroup: {containerName} GridLayoutGroup was disabled! Enabling it...");
                gridLayout.enabled = true;
            }
            
            // Force the GridLayoutGroup to process its layout
            gridLayout.enabled = false;
            gridLayout.enabled = true;
            
            // Ensure useGUILayout is enabled for proper layout processing
            if (!gridLayout.useGUILayout)
            {
                Debug.Log($"[HomeBaseUI] ValidateAndFixGridLayoutGroup: {containerName} useGUILayout mismatch - Current: {gridLayout.useGUILayout}, Intended: true");
                gridLayout.useGUILayout = true;
            }
            
            LayoutRebuilder.ForceRebuildLayoutImmediate(container.GetComponent<RectTransform>());
            
            // Final check: ensure GridLayoutGroup is enabled
            if (!gridLayout.enabled)
            {
                Debug.LogError($"[HomeBaseUI] ValidateAndFixGridLayoutGroup: {containerName} GridLayoutGroup is still disabled after validation! This is a critical error.");
            }
            else
            {
                Debug.Log($"[HomeBaseUI] ValidateAndFixGridLayoutGroup: {containerName} GridLayoutGroup is properly enabled and configured");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[HomeBaseUI] Error in ValidateAndFixGridLayoutGroup for {containerName}: {e.Message}\n{e.StackTrace}");
        }
    }
    
    private void ValidateAndFixScrollRect(Transform container, string containerName)
    {
        try
        {
            if (container == null) return;
            
            // Find the ScrollRect in the parent hierarchy
            var scrollRect = container.GetComponentInParent<ScrollRect>();
            if (scrollRect == null)
            {
                Debug.LogWarning($"[HomeBaseUI] ValidateAndFixScrollRect: {containerName} has no ScrollRect parent");
                return;
            }
            
            bool needsUpdate = false;
            
            // Ensure horizontal scrolling is enabled for deck
            if (containerName == "Deck" && !scrollRect.horizontal)
            {
                Debug.Log($"[HomeBaseUI] ValidateAndFixScrollRect: {containerName} enabling horizontal scrolling");
                scrollRect.horizontal = true;
                needsUpdate = true;
            }
            
            // Ensure vertical scrolling is disabled for deck (we want horizontal)
            if (containerName == "Deck" && scrollRect.vertical)
            {
                Debug.Log($"[HomeBaseUI] ValidateAndFixScrollRect: {containerName} disabling vertical scrolling");
                scrollRect.vertical = false;
                needsUpdate = true;
            }
            
            // Check if the content reference is correct
            if (scrollRect.content == null)
            {
                Debug.LogError($"[HomeBaseUI] ValidateAndFixScrollRect: {containerName} ScrollRect has no content reference!");
                return;
            }
            
            // Ensure the content size is properly set
            var contentRect = scrollRect.content;
            var gridLayout = container.GetComponent<GridLayoutGroup>();
            if (gridLayout != null && contentRect != null)
            {
                // Calculate the required content width
                int childCount = container.childCount;
                
                // Only calculate width if there are children
                if (childCount > 0)
                {
                    float requiredWidth = (childCount * gridLayout.cellSize.x) + 
                                        ((childCount - 1) * gridLayout.spacing.x) + 
                                        gridLayout.padding.left + gridLayout.padding.right;
                    
                    if (Mathf.Abs(contentRect.sizeDelta.x - requiredWidth) > 1f)
                    {
                        Debug.Log($"[HomeBaseUI] ValidateAndFixScrollRect: {containerName} updating content width from {contentRect.sizeDelta.x} to {requiredWidth}");
                        contentRect.sizeDelta = new Vector2(requiredWidth, contentRect.sizeDelta.y);
                        needsUpdate = true;
                    }
                }
                else
                {
                    Debug.Log($"[HomeBaseUI] ValidateAndFixScrollRect: {containerName} has no children, skipping width calculation");
                }
            }
            
            if (needsUpdate)
            {
                Debug.Log($"[HomeBaseUI] ValidateAndFixScrollRect: Updated {containerName} ScrollRect settings");
                // Force the layout to update
                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.GetComponent<RectTransform>());
            }
            else
            {
                Debug.Log($"[HomeBaseUI] ValidateAndFixScrollRect: {containerName} ScrollRect settings are correct");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[HomeBaseUI] Error in ValidateAndFixScrollRect for {containerName}: {e.Message}\n{e.StackTrace}");
        }
    }
    
    private void SetupButtonListeners()
    {
        if (refreshDeckButton != null)
        {
            refreshDeckButton.onClick.AddListener(RefreshDeck);
        }
            
        if (confirmHandButton != null)
        {
            confirmHandButton.onClick.AddListener(ConfirmHandSelection);
        }

        if (addToHandButton != null)
        {
            addToHandButton.onClick.AddListener(AddRandomCardToHand);
        }
        
        // Set up navigation button listeners
        if (exploreMapButton != null)
        {
            exploreMapButton.onClick.AddListener(OnExploreMapClicked);
        }
        
        if (saveAndQuitButton != null)
        {
            saveAndQuitButton.onClick.AddListener(OnSaveAndQuitClicked);
        }
        
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartClicked);
        }
        
        if (testDragButton != null)
        {
            testDragButton.onClick.AddListener(() => StartCoroutine(TestDragEvents()));
        }
        
        if (confirmStartingHandButton != null)
        {
            confirmStartingHandButton.onClick.AddListener(ConfirmStartingHand);
        }
        
        if (resetGameButton != null)
        {
            resetGameButton.onClick.AddListener(OnResetGameClicked);
        }
        
        if (confirmResetButton != null)
        {
            confirmResetButton.onClick.AddListener(ConfirmGameReset);
        }
        
        if (cancelResetButton != null)
        {
            cancelResetButton.onClick.AddListener(CancelGameReset);
        }
    }
    
    private void CheckStartingHandRequirement()
    {
        // Check if player has already confirmed their starting hand
        if (PlayerDeckManager.Instance != null && PlayerDeckManager.Instance.HasConfirmedStartingHand)
        {
            hasConfirmedStartingHand = true;
            if (startingHandRequirementPanel != null)
                startingHandRequirementPanel.SetActive(false);
        }
        else
        {
            // Force starting hand selection
            hasConfirmedStartingHand = false;
            if (startingHandRequirementPanel != null)
                startingHandRequirementPanel.SetActive(true);
            
            // Disable explore button until hand is confirmed
            if (exploreMapButton != null)
                exploreMapButton.interactable = false;
                
            UpdateRequirementText();
        }
    }
    
    private void UpdateRequirementText()
    {
        if (requirementText != null)
        {
            int selectedCount = selectedHand.Count;
            int requiredCount = 5; // Fixed: Changed from 4 to 5 to match starting hand requirement
            
            Debug.Log($"[HomeBaseUI] UpdateRequirementText: selectedCount={selectedCount}, requiredCount={requiredCount}, hasConfirmedStartingHand={hasConfirmedStartingHand}");
            Debug.Log($"[HomeBaseUI] selectedHand contents: {string.Join(", ", selectedHand.Select(c => c?.cardName ?? "null"))}");
            
            if (selectedCount < requiredCount)
            {
                requirementText.text = $"Select your starting hand: {selectedCount}/{requiredCount}\nYou must choose {requiredCount} cards before exploring.";
                
                // Disable explore button if not enough cards
                if (exploreMapButton != null)
                {
                    exploreMapButton.interactable = false;
                    Debug.Log("[HomeBaseUI] Explore button disabled - not enough cards");
                }
            }
            else
            {
                requirementText.text = $"Starting hand ready! ({selectedCount}/{requiredCount})\nClick 'Confirm Starting Hand' to continue.";
                
                // Also check if explore button should be enabled
                if (exploreMapButton != null && !hasConfirmedStartingHand)
                {
                    Debug.Log("[HomeBaseUI] 5 cards selected, checking explore button state");
                    Debug.Log($"[HomeBaseUI] Explore button interactable: {exploreMapButton.interactable}");
                    
                    // Force enable the explore button if we have 5 cards
                    if (selectedCount >= requiredCount)
                    {
                        exploreMapButton.interactable = true;
                        Debug.Log("[HomeBaseUI] Explore button enabled automatically");
                    }
                }
            }
        }
    }
    
    private IEnumerator LoadPlayerDeckWithRetry()
    {
        int maxRetries = 50; // Try for about 5 seconds (50 frames × 0.1 seconds)
        int retryCount = 0;
        
        while (retryCount < maxRetries)
        {
            if (LoadPlayerDeck())
            {
                yield break; // Success, exit the coroutine
            }
            
            retryCount++;
            if (retryCount < maxRetries)
            {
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
                // Check if there are any available cards
                var availableCards = PlayerDeckManager.Instance.AllAvailableCards;
                
                if (availableCards != null && availableCards.Count > 0)
                {
                    PlayerDeckManager.Instance.InitializeDeck();
                }
                else
                {
                    Debug.LogWarning("[HomeBaseUI] No available cards found. CardSetupManager may not have run yet.");
                    
                    // Check if CardSetupManager exists and try to trigger it
                    var cardSetupManager = FindFirstObjectByType<CardSetupManager>();
                    if (cardSetupManager != null)
                    {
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
            Debug.Log($"[HomeBaseUI] LoadPlayerDeck: Retrieved deck from PlayerDeckManager. Count: {currentDeck?.Count ?? 0}");
            
            // If the deck is still empty after initialization attempt
            if (currentDeck == null || currentDeck.Count == 0)
            {
                Debug.LogWarning("[HomeBaseUI] Deck is still empty after initialization attempt.");
                return false;
            }
            
            if (currentDeck != null && currentDeck.Count > 0)
            {
                Debug.Log($"[HomeBaseUI] LoadPlayerDeck: Deck loaded successfully with {currentDeck.Count} cards. Proceeding to display...");
                
                // Sync local lists with PlayerDeckManager
                if (PlayerDeckManager.Instance != null)
                {
                    selectedHand = new List<CardSO>(PlayerDeckManager.Instance.GetCurrentHand());
                    Debug.Log($"[HomeBaseUI] LoadPlayerDeck: Hand synced with {selectedHand.Count} cards");
                }
                
                DisplayDeck();
                DisplayHand();
                UpdateHandCount();
                UpdateDeckCount();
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
        
        // Verify GridLayoutGroup is enabled before adding cards
        var gridLayout = deckContainer.GetComponent<GridLayoutGroup>();
        if (gridLayout != null)
        {
            if (!gridLayout.enabled)
            {
                Debug.LogWarning("[HomeBaseUI] DisplayDeck: GridLayoutGroup was disabled! Enabling it...");
                gridLayout.enabled = true;
            }
            Debug.Log($"[HomeBaseUI] DisplayDeck: GridLayoutGroup enabled: {gridLayout.enabled}, cellSize: {gridLayout.cellSize}, spacing: {gridLayout.spacing}, padding: {gridLayout.padding}");
            
            // Check Canvas hierarchy
            var canvas = deckContainer.GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                Debug.Log($"[HomeBaseUI] DisplayDeck: Canvas found - renderMode: {canvas.renderMode}, sortOrder: {canvas.sortingOrder}");
            }
            
            // Check for CanvasGroup that might be affecting visibility
            var canvasGroup = deckContainer.GetComponent<CanvasGroup>();
            if (canvasGroup != null)
            {
                Debug.Log($"[HomeBaseUI] DisplayDeck: CanvasGroup found - alpha: {canvasGroup.alpha}, interactable: {canvasGroup.interactable}, blocksRaycasts: {canvasGroup.blocksRaycasts}");
            }
            
            // CRITICAL DEBUG: Check ScrollRect viewport and content positioning
            var scrollRect = deckContainer.GetComponentInParent<ScrollRect>();
            if (scrollRect != null)
            {
                var viewport = scrollRect.viewport;
                var content = scrollRect.content;
                
                Debug.Log($"[HomeBaseUI] DisplayDeck: ScrollRect found");
                Debug.Log($"[HomeBaseUI] DisplayDeck: Viewport - Position: {viewport?.anchoredPosition}, Size: {viewport?.sizeDelta}, WorldCorners: {GetWorldCorners(viewport)}");
                Debug.Log($"[HomeBaseUI] DisplayDeck: Content (DeckContainer) - Position: {content?.anchoredPosition}, Size: {content?.sizeDelta}, WorldCorners: {GetWorldCorners(content)}");
                Debug.Log($"[HomeBaseUI] DisplayDeck: DeckContainer RectTransform - Position: {deckContainer.GetComponent<RectTransform>()?.anchoredPosition}, Size: {deckContainer.GetComponent<RectTransform>()?.sizeDelta}");
            }
        }
        else
        {
            Debug.LogError("[HomeBaseUI] DisplayDeck: No GridLayoutGroup found on deckContainer!");
        }
        
        // Use the currentDeck that was already loaded, don't overwrite it
        // This prevents race conditions where the deck might be empty when DisplayDeck is called
        
        // Display current deck
        if (currentDeck != null && currentDeck.Count > 0)
        {
            Debug.Log($"[HomeBaseUI] DisplayDeck: Displaying {currentDeck.Count} cards");
            
            foreach (var card in currentDeck)
            {
                if (card != null)
                {
                    CreateCardUI(card, deckContainer);
                }
            }
            
            // Debug: Check how many children the deck container actually has after creating cards
            int actualChildCount = deckContainer.childCount;
            Debug.Log($"[HomeBaseUI] DisplayDeck: After creating {currentDeck.Count} cards, deckContainer.childCount = {actualChildCount}");
            
            // Debug: List all children to see what's actually in the container
            for (int i = 0; i < actualChildCount; i++)
            {
                var child = deckContainer.GetChild(i);
                if (child != null)
                {
                    var rectTransform = child.GetComponent<RectTransform>();
                    Debug.Log($"[HomeBaseUI] DisplayDeck: Child {i}: {child.name}, Active: {child.gameObject.activeInHierarchy}, Layer: {child.gameObject.layer}, Position: {rectTransform?.localPosition}, AnchoredPosition: {rectTransform?.anchoredPosition}");
                }
            }
            
            // CRITICAL FIX: Force layout update and recalculate content size
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(deckContainer.GetComponent<RectTransform>());
            
            // Debug: Check positions after layout rebuild
            Debug.Log("[HomeBaseUI] DisplayDeck: After layout rebuild, checking card positions...");
            for (int i = 0; i < deckContainer.childCount; i++)
            {
                var child = deckContainer.GetChild(i);
                if (child != null)
                {
                    var rectTransform = child.GetComponent<RectTransform>();
                    Debug.Log($"[HomeBaseUI] DisplayDeck: After rebuild - Child {i}: {child.name}, LocalPosition: {rectTransform?.localPosition}, AnchoredPosition: {rectTransform?.anchoredPosition}");
                }
            }
            
            // Update the scroll view's content size to accommodate all cards
            var scrollRect = deckContainer.GetComponentInParent<ScrollRect>();
            if (scrollRect != null && scrollRect.content != null)
            {
                var contentRect = scrollRect.content;
                var deckGridLayout = deckContainer.GetComponent<GridLayoutGroup>();
                if (deckGridLayout != null)
                {
                    // Calculate required width for all cards
                    float totalWidth = (currentDeck.Count * deckGridLayout.cellSize.x) + 
                                     ((currentDeck.Count - 1) * deckGridLayout.spacing.x) + 
                                     deckGridLayout.padding.left + deckGridLayout.padding.right;
                    
                    Debug.Log($"[HomeBaseUI] DisplayDeck: Calculated totalWidth: {totalWidth} (cards: {currentDeck.Count}, cellSize.x: {deckGridLayout.cellSize.x}, spacing.x: {deckGridLayout.spacing.x}, padding: {deckGridLayout.padding.left + deckGridLayout.padding.right})");
                    Debug.Log($"[HomeBaseUI] DisplayDeck: Content size before: {contentRect.sizeDelta}, after: new Vector2({totalWidth}, {contentRect.sizeDelta.y})");
                    
                    // Set content size to accommodate all cards
                    contentRect.sizeDelta = new Vector2(totalWidth, contentRect.sizeDelta.y);
                    
                    // Force the GridLayoutGroup to recalculate its layout
                    LayoutRebuilder.ForceRebuildLayoutImmediate(deckContainer.GetComponent<RectTransform>());
                }
            }
            
            // Now that cards are added, validate and fix the layout
            ValidateAndFixGridLayoutGroup(deckContainer, "Deck");
            ValidateAndFixScrollRect(deckContainer, "Deck");
            
            // CRITICAL FIX: Ensure ScrollRect and DeckContainer are properly positioned
            FixScrollRectConfiguration();
            FixDeckContainerPositioning();
        }
        else
        {
            Debug.LogWarning($"[HomeBaseUI] DisplayDeck: currentDeck is null or empty. Count: {currentDeck?.Count ?? 0}");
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

            ClearContainer(handContainer);
            
            // Display current hand
            if (PlayerDeckManager.Instance != null)
            {
                List<CardSO> currentHand = PlayerDeckManager.Instance.GetCurrentHand();
                
                if (currentHand != null)
                {
                    foreach (var card in currentHand)
                    {
                        if (card != null)
                        {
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
            
            // Now that cards are added, validate and fix the layout
            ValidateAndFixGridLayoutGroup(handContainer, "Hand");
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
        
        // Get all card UI components in the container
        CardUI[] cardUIs = container.GetComponentsInChildren<CardUI>();
        
        if (cardUIs.Length == 0) return;
        
        // Check if container has GridLayoutGroup
        GridLayoutGroup grid = container.GetComponent<GridLayoutGroup>();
        if (grid != null)
        {
            // GridLayoutGroup will automatically position cards based on sibling index
            // We need to sort the cards by their current sibling index first
            System.Array.Sort(cardUIs, (a, b) => a.transform.GetSiblingIndex().CompareTo(b.transform.GetSiblingIndex()));
            
            // Then set the sibling indices in order
            for (int i = 0; i < cardUIs.Length; i++)
            {
                cardUIs[i].transform.SetSiblingIndex(i);
            }
        }
        else
        {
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

            Debug.Log($"[HomeBaseUI] CreateCardUI: Creating card '{card.cardName}' in parent '{parent.name}'");
            
            GameObject cardObj = Instantiate(cardPrefab, parent);
            if (cardObj != null)
            {
                Debug.Log($"[HomeBaseUI] CreateCardUI: Card GameObject '{cardObj.name}' instantiated successfully");
                
                                    CardUI cardUI = cardObj.GetComponent<CardUI>();
                    if (cardUI != null)
                    {
                        // CRITICAL DEBUG: Check card data and components before initialization
                        Debug.Log($"[HomeBaseUI] CreateCardUI: Card data - Name: '{card.cardName}', Description: '{card.description}', Icon: {card.icon != null}, EnergyCost: {card.energyCost}, Power: {card.basePower}");
                        
                        // Check if CardUI components are properly assigned
                        var cardImage = cardUI.GetComponent<Image>();
                        var nameText = cardUI.GetComponentInChildren<TextMeshProUGUI>();
                        Debug.Log($"[HomeBaseUI] CreateCardUI: CardUI components - CardImage: {cardImage != null}, NameText: {nameText != null}");
                        
                        cardUI.Initialize(card);
                        cardUI.OnCardSelected += HandleCardSelection;
                        cardUI.OnCardDragStarted += HandleCardDragStarted;
                        cardUI.OnCardDragEnded += HandleCardDragEnded;
                    
                    // CRITICAL: Ensure the card can receive pointer events
                    var image = cardUI.GetComponent<Image>();
                    if (image != null)
                    {
                        image.raycastTarget = true;
                        
                        // Ensure the image is not transparent (transparent images can't receive clicks)
                        if (image.color.a < 0.1f)
                        {
                            image.color = new Color(image.color.r, image.color.g, image.color.b, 0.1f);
                        }
                    }
                    else
                    {
                        Debug.LogWarning($"[HomeBaseUI] Card {card.cardName} missing Image component for pointer events!");
                    }
                    
                    // Check if the card has a RectTransform (required for UI positioning)
                    var rectTransform = cardUI.GetComponent<RectTransform>();
                    if (rectTransform == null)
                    {
                        Debug.LogError($"[HomeBaseUI] Card {card.cardName} missing RectTransform component!");
                    }
                    else
                    {
                        // CRITICAL: Ensure the card's RectTransform is properly configured
                        ConfigureCardRectTransform(rectTransform, parent);
                        
                        // Debug: Log the card's position after creation
                        Debug.Log($"[HomeBaseUI] CreateCardUI: Card '{card.cardName}' created successfully. Position - LocalPosition: {rectTransform.localPosition}, AnchoredPosition: {rectTransform.anchoredPosition}, SizeDelta: {rectTransform.sizeDelta}");
                    }
                    
                    // Ensure the card is active and visible
                    if (!cardObj.activeInHierarchy)
                    {
                        cardObj.SetActive(true);
                    }
                    
                    // Check if the card is in the correct layer (should be layer 5 for UI)
                    if (cardObj.layer != 5)
                    {
                        cardObj.layer = 5;
                    }
                    
                    Debug.Log($"[HomeBaseUI] CreateCardUI: Card '{card.cardName}' created and configured successfully");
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
    
    private void ConfigureCardRectTransform(RectTransform cardRectTransform, Transform parent)
    {
        try
        {
            if (cardRectTransform == null || parent == null) return;
            
            // Get the GridLayoutGroup from the parent to understand the intended layout
            var gridLayout = parent.GetComponent<GridLayoutGroup>();
            if (gridLayout != null)
            {
                // Ensure the GridLayoutGroup is enabled
                if (!gridLayout.enabled)
                {
                    Debug.LogWarning($"[HomeBaseUI] ConfigureCardRectTransform: GridLayoutGroup on {parent.name} is disabled! Enabling it...");
                    gridLayout.enabled = true;
                }
                
                // Ensure the card size matches the GridLayoutGroup's cellSize
                cardRectTransform.sizeDelta = gridLayout.cellSize;
                
                // Don't set localPosition - let GridLayoutGroup handle positioning completely
                // cardRectTransform.localPosition = Vector3.zero; // REMOVED
                
                // Ensure proper anchoring for GridLayoutGroup
                cardRectTransform.anchorMin = new Vector2(0, 0);
                cardRectTransform.anchorMax = new Vector2(0, 0);
                cardRectTransform.pivot = new Vector2(0.5f, 0.5f);
                
                Debug.Log($"[HomeBaseUI] ConfigureCardRectTransform: Configured card '{cardRectTransform.name}' with size {cardRectTransform.sizeDelta}, GridLayoutGroup enabled: {gridLayout.enabled}, Initial anchoredPosition: {cardRectTransform.anchoredPosition}");
            }
            else
            {
                Debug.LogWarning($"[HomeBaseUI] ConfigureCardRectTransform: Parent '{parent.name}' has no GridLayoutGroup, using default card size");
                // Fallback to default size if no GridLayoutGroup
                cardRectTransform.sizeDelta = new Vector2(300, 400);
                cardRectTransform.localPosition = Vector3.zero;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[HomeBaseUI] Error in ConfigureCardRectTransform: {e.Message}\n{e.StackTrace}");
        }
    }
    
    private string GetWorldCorners(RectTransform rectTransform)
    {
        if (rectTransform == null) return "null";
        
        Vector3[] corners = new Vector3[4];
        rectTransform.GetWorldCorners(corners);
        return $"[{corners[0]}, {corners[1]}, {corners[2]}, {corners[3]}]";
    }
    
    private void FixScrollRectConfiguration()
    {
        try
        {
            if (deckContainer == null) return;
            
            var scrollRect = deckContainer.GetComponentInParent<ScrollRect>();
            if (scrollRect == null)
            {
                Debug.LogError("[HomeBaseUI] FixScrollRectConfiguration: No ScrollRect found!");
                return;
            }
            
            var scrollRectTransform = scrollRect.GetComponent<RectTransform>();
            var viewport = scrollRect.viewport;
            
            if (scrollRectTransform == null || viewport == null)
            {
                Debug.LogError("[HomeBaseUI] FixScrollRectConfiguration: Missing ScrollRect RectTransform or viewport!");
                return;
            }
            
            Debug.Log($"[HomeBaseUI] FixScrollRectConfiguration: BEFORE - ScrollRect Position: {scrollRectTransform.anchoredPosition}, Size: {scrollRectTransform.sizeDelta}");
            Debug.Log($"[HomeBaseUI] FixScrollRectConfiguration: BEFORE - Viewport Position: {viewport.anchoredPosition}, Size: {viewport.sizeDelta}");
            
            // Fix viewport positioning - should fill the ScrollRect area
            viewport.anchorMin = Vector2.zero;
            viewport.anchorMax = Vector2.one;
            viewport.anchoredPosition = Vector2.zero;
            viewport.sizeDelta = Vector2.zero; // Fill parent
            
            // Ensure ScrollRect is properly configured
            scrollRect.horizontal = true;
            scrollRect.vertical = false;
            scrollRect.content = deckContainer.GetComponent<RectTransform>();
            
            // CRITICAL: Check if viewport has masking issues
            var viewportImage = viewport.GetComponent<Image>();
            if (viewportImage != null)
            {
                Debug.Log($"[HomeBaseUI] FixScrollRectConfiguration: Viewport Image - Color: {viewportImage.color}, Maskable: {viewportImage.maskable}");
                
                // Ensure viewport is not completely transparent
                if (viewportImage.color.a == 0)
                {
                    Debug.LogWarning("[HomeBaseUI] FixScrollRectConfiguration: Viewport has alpha 0, making it slightly visible for masking...");
                    viewportImage.color = new Color(viewportImage.color.r, viewportImage.color.g, viewportImage.color.b, 0.01f);
                }
            }
            
            Debug.Log($"[HomeBaseUI] FixScrollRectConfiguration: AFTER - ScrollRect Position: {scrollRectTransform.anchoredPosition}, Size: {scrollRectTransform.sizeDelta}");
            Debug.Log($"[HomeBaseUI] FixScrollRectConfiguration: AFTER - Viewport Position: {viewport.anchoredPosition}, Size: {viewport.sizeDelta}");
            
            // Force layout update
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(viewport);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[HomeBaseUI] Error in FixScrollRectConfiguration: {e.Message}\n{e.StackTrace}");
        }
    }
    

    
    private void FixDeckContainerPositioning()
    {
        try
        {
            if (deckContainer == null) return;
            
            var scrollRect = deckContainer.GetComponentInParent<ScrollRect>();
            if (scrollRect == null)
            {
                Debug.LogError("[HomeBaseUI] FixDeckContainerPositioning: No ScrollRect found!");
                return;
            }
            
            var deckRectTransform = deckContainer.GetComponent<RectTransform>();
            var viewport = scrollRect.viewport;
            
            if (deckRectTransform == null || viewport == null)
            {
                Debug.LogError("[HomeBaseUI] FixDeckContainerPositioning: Missing RectTransform or viewport!");
                return;
            }
            
            Debug.Log($"[HomeBaseUI] FixDeckContainerPositioning: BEFORE - DeckContainer Position: {deckRectTransform.anchoredPosition}, Size: {deckRectTransform.sizeDelta}");
            Debug.Log($"[HomeBaseUI] FixDeckContainerPositioning: BEFORE - Viewport Position: {viewport.anchoredPosition}, Size: {viewport.sizeDelta}");
            
            // Ensure the DeckContainer is positioned at the top-left of the viewport
            deckRectTransform.anchorMin = new Vector2(0, 1);
            deckRectTransform.anchorMax = new Vector2(0, 1);
            deckRectTransform.pivot = new Vector2(0, 1);
            deckRectTransform.anchoredPosition = Vector2.zero; // Position at top-left of viewport
            
            // Ensure the DeckContainer has proper size
            var gridLayout = deckContainer.GetComponent<GridLayoutGroup>();
            if (gridLayout != null && currentDeck != null && currentDeck.Count > 0)
            {
                // Calculate required width for all cards
                float requiredWidth = (currentDeck.Count * gridLayout.cellSize.x) + 
                                    ((currentDeck.Count - 1) * gridLayout.spacing.x) + 
                                    gridLayout.padding.left + gridLayout.padding.right;
                
                float requiredHeight = gridLayout.cellSize.y + gridLayout.padding.top + gridLayout.padding.bottom;
                
                deckRectTransform.sizeDelta = new Vector2(requiredWidth, requiredHeight);
                
                Debug.Log($"[HomeBaseUI] FixDeckContainerPositioning: Set DeckContainer size to {requiredWidth} x {requiredHeight}");
            }
            
            // Force layout update
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(deckRectTransform);
            
            Debug.Log($"[HomeBaseUI] FixDeckContainerPositioning: AFTER - DeckContainer Position: {deckRectTransform.anchoredPosition}, Size: {deckRectTransform.sizeDelta}");
            
            // Final check: log card positions after positioning fix
            Debug.Log("[HomeBaseUI] FixDeckContainerPositioning: Final card positions:");
            for (int i = 0; i < deckContainer.childCount; i++)
            {
                var child = deckContainer.GetChild(i);
                if (child != null)
                {
                    var childRect = child.GetComponent<RectTransform>();
                    Debug.Log($"[HomeBaseUI] FixDeckContainerPositioning: Card {i}: {child.name}, LocalPosition: {childRect?.localPosition}, AnchoredPosition: {childRect?.anchoredPosition}, WorldPosition: {child.position}");
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[HomeBaseUI] Error in FixDeckContainerPositioning: {e.Message}\n{e.StackTrace}");
        }
    }
    
    private void HandleCardSelection(CardSO card)
    {
        if (card == null) return;
        
        // Clear previous selection more efficiently
        if (selectedCard != null && selectedCard != card)
        {
            ClearAllCardSelections();
        }
        
        // Select the clicked card
        selectedCard = card;
        
        // Find and highlight the selected card UI more efficiently
        CardUI selectedCardUI = FindCardUIInContainer(card, deckContainer);
        if (selectedCardUI == null)
        {
            selectedCardUI = FindCardUIInContainer(card, handContainer);
        }
        
        if (selectedCardUI != null)
        {
            selectedCardUI.SetSelected(true);
        }
        else
        {
            Debug.LogWarning($"[HomeBaseUI] Could not find CardUI for selected card: {card.cardName}");
        }
    }
    
    private CardUI FindCardUIInContainer(CardSO card, Transform container)
    {
        if (container == null) return null;
        
        // Use GetComponentsInChildren for better performance
        CardUI[] cardUIs = container.GetComponentsInChildren<CardUI>();
        foreach (var cardUI in cardUIs)
        {
            if (cardUI.CardData == card)
            {
                return cardUI;
            }
        }
        return null;
    }
    
    private void HandleCardDragStarted(CardUI cardUI)
    {
        draggedCard = cardUI;
        draggedCardOriginalContainer = cardUI.transform.parent;
        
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
        
        // Bring dragged card to front
        cardUI.transform.SetAsLastSibling();
    }
    
    private System.Collections.IEnumerator UpdateInsertionPointDuringDrag()
    {
        while (draggedCard != null)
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
        Debug.Log($"[HomeBaseUI] HandleCardDragEnded called for {cardUI?.CardData?.cardName}");
        
        // Use the tracked original container from when drag started
        Transform originalContainer = draggedCardOriginalContainer;
        Debug.Log($"[HomeBaseUI] Card's original container (tracked): {originalContainer?.name}");
        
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
        
        // Debug: Log current mouse position and container states
        Vector2 mousePosition = Input.mousePosition;
        Debug.Log($"[HomeBaseUI] Mouse position: {mousePosition}");
        Debug.Log($"[HomeBaseUI] Hand container: {handContainer != null}, Deck container: {deckContainer != null}");
        
        // Try both detection methods for better reliability
        bool overHand = IsCardOverHandContainer(cardUI) || IsCardOverContainerAlternative(handContainer);
        bool overDeck = IsCardOverDeckContainer(cardUI) || IsCardOverContainerAlternative(deckContainer);
        
        Debug.Log($"[HomeBaseUI] Detection results - overHand: {overHand}, overDeck: {overDeck}");
        
        // If both containers are detected, prioritize hand container (more common use case)
        if (overHand && overDeck)
        {
            Debug.Log($"[HomeBaseUI] Both containers detected, prioritizing hand container");
            overDeck = false;
        }
        
        if (overHand)
        {
            Debug.Log($"[HomeBaseUI] Card detected over hand container, moving to hand");
            int insertIndex = GetInsertIndexFromMouse(handContainer, Input.mousePosition);
            Debug.Log($"[HomeBaseUI] Insert index for hand: {insertIndex}");
            
            // Check if card GameObject is already in hand container (reordering within hand)
            if (cardUI.transform.parent == handContainer)
            {
                Debug.Log($"[HomeBaseUI] Reordering card within hand");
                ReorderCardInHand(cardUI.CardData, insertIndex);
            }
            else
            {
                Debug.Log($"[HomeBaseUI] Moving card from deck to hand");
                MoveCardToHand(cardUI.CardData, insertIndex);
            }
        }
        // Check if the card was dropped over the deck container (hand to deck)
        else if (overDeck)
        {
            Debug.Log($"[HomeBaseUI] Card detected over deck container, moving to deck");
            int insertIndex = GetInsertIndexFromMouse(deckContainer, Input.mousePosition);
            Debug.Log($"[HomeBaseUI] Insert index for deck: {insertIndex}");
            
            // Check if card GameObject is already in deck container (reordering within deck)
            if (cardUI.transform.parent == deckContainer)
            {
                Debug.Log($"[HomeBaseUI] Reordering card within deck");
                ReorderCardInDeck(cardUI.CardData, insertIndex);
            }
            else
            {
                Debug.Log($"[HomeBaseUI] Moving card from hand to deck");
                MoveCardToDeck(cardUI.CardData, insertIndex);
            }
        }
        else
        {
            Debug.Log($"[HomeBaseUI] Card not over any container, returning to original");
            // Return card to its original container if dropped outside
            ReturnCardToOriginalContainer(cardUI, originalContainer);
        }
        
        // Clear selection after drag
        ClearAllCardSelections();
        selectedCard = null;
        draggedCard = null;
        draggedCardOriginalContainer = null; // Clear the tracked container
        HideInsertionIndicator();
        
        Debug.Log($"[HomeBaseUI] HandleCardDragEnded completed for {cardUI?.CardData?.cardName}");
    }
    
    private void ReturnCardToOriginalContainer(CardUI cardUI, Transform originalContainer)
    {
        if (cardUI == null) return;
        
        Debug.Log($"[HomeBaseUI] ReturnCardToOriginalContainer called for {cardUI.CardData?.cardName} to {originalContainer?.name}");
        
        // If the card is not in its original container, move it back
        if (cardUI.transform.parent != originalContainer)
        {
            Debug.Log($"[HomeBaseUI] Moving card back to original container: {originalContainer?.name}");
            
            // Determine the insert index (usually at the end)
            int insertIndex = originalContainer != null ? originalContainer.childCount : 0;
            
            // Move the GameObject back to the original container
            if (originalContainer != null)
            {
                cardUI.transform.SetParent(originalContainer, false);
                cardUI.transform.SetSiblingIndex(insertIndex);
                
                // Reorder the container to ensure proper layout
                if (originalContainer == handContainer)
                {
                    ReorderCardsInContainer(handContainer, "Hand");
                }
                else if (originalContainer == deckContainer)
                {
                    ReorderCardsInContainer(deckContainer, "Deck");
                }
                
                Debug.Log($"[HomeBaseUI] Card successfully returned to {originalContainer.name}");
            }
            else
            {
                Debug.LogWarning($"[HomeBaseUI] Original container is null, cannot return card");
            }
        }
        else
        {
            Debug.Log($"[HomeBaseUI] Card is already in original container, just reordering");
            // Card is already in the right place, just reorder it
            if (originalContainer == handContainer)
            {
                ReorderCardsInContainer(handContainer, "Hand");
            }
            else if (originalContainer == deckContainer)
            {
                ReorderCardsInContainer(deckContainer, "Deck");
            }
        }
    }
    
    private bool IsCardOverHandContainer(CardUI cardUI)
    {
        if (handContainer == null) 
        {
            Debug.LogWarning("[HomeBaseUI] IsCardOverHandContainer: handContainer is null");
            return false;
        }
        
        // Get the hand container's rect transform
        RectTransform handRect = handContainer.GetComponent<RectTransform>();
        if (handRect == null) 
        {
            Debug.LogWarning("[HomeBaseUI] IsCardOverHandContainer: handRect is null");
            return false;
        }
        
        // Use the current mouse position instead of the card's position
        Vector2 mousePosition = Input.mousePosition;
        Debug.Log($"[HomeBaseUI] IsCardOverHandContainer: Mouse position: {mousePosition}");
        
        // Convert screen position to local position in hand container
        Vector2 localPoint;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(handRect, mousePosition, null, out localPoint))
        {
            Debug.LogWarning("[HomeBaseUI] IsCardOverHandContainer: Failed to convert screen point to local point");
            return false;
        }
        
        Debug.Log($"[HomeBaseUI] IsCardOverHandContainer: Local point: {localPoint}");
        Debug.Log($"[HomeBaseUI] IsCardOverHandContainer: Hand rect bounds: {handRect.rect}");
        
        // Check if the point is within the hand container bounds
        bool isOver = handRect.rect.Contains(localPoint);
        Debug.Log($"[HomeBaseUI] IsCardOverHandContainer: Result: {isOver}");
        return isOver;
    }
    
    private bool IsCardOverDeckContainer(CardUI cardUI)
    {
        if (deckContainer == null) 
        {
            Debug.LogWarning("[HomeBaseUI] IsCardOverDeckContainer: deckContainer is null");
            return false;
        }
        
        // Get the deck container's rect transform
        RectTransform deckRect = deckContainer.GetComponent<RectTransform>();
        if (deckRect == null) 
        {
            Debug.LogWarning("[HomeBaseUI] IsCardOverDeckContainer: deckRect is null");
            return false;
        }
        
        // Use the current mouse position instead of the card's position
        Vector2 mousePosition = Input.mousePosition;
        Debug.Log($"[HomeBaseUI] IsCardOverDeckContainer: Mouse position: {mousePosition}");
        
        // Convert screen position to local position in deck container
        Vector2 localPoint;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(deckRect, mousePosition, null, out localPoint))
        {
            Debug.LogWarning("[HomeBaseUI] IsCardOverDeckContainer: Failed to convert screen point to local point");
            return false;
        }
        
        Debug.Log($"[HomeBaseUI] IsCardOverDeckContainer: Local point: {localPoint}");
        Debug.Log($"[HomeBaseUI] IsCardOverDeckContainer: Deck rect bounds: {deckRect.rect}");
        
        // Check if the point is within the deck container bounds
        bool isOver = deckRect.rect.Contains(localPoint);
        Debug.Log($"[HomeBaseUI] IsCardOverDeckContainer: Result: {isOver}");
        return isOver;
    }
    
    // Alternative method using RectTransformUtility.RectangleContainsScreenPoint for more reliable detection
    private bool IsCardOverContainerAlternative(Transform container)
    {
        if (container == null) 
        {
            Debug.LogWarning("[HomeBaseUI] IsCardOverContainerAlternative: container is null");
            return false;
        }
        
        RectTransform containerRect = container.GetComponent<RectTransform>();
        if (containerRect == null) 
        {
            Debug.LogWarning("[HomeBaseUI] IsCardOverContainerAlternative: containerRect is null");
            return false;
        }
        
        Vector2 mousePosition = Input.mousePosition;
        Debug.Log($"[HomeBaseUI] IsCardOverContainerAlternative: Mouse position: {mousePosition}");
        Debug.Log($"[HomeBaseUI] IsCardOverContainerAlternative: Container: {container.name}");
        
        bool isOver = RectTransformUtility.RectangleContainsScreenPoint(containerRect, mousePosition);
        Debug.Log($"[HomeBaseUI] IsCardOverContainerAlternative: Result: {isOver}");
        
        return isOver;
    }
    
    private void MoveCardToHand(CardSO card, int insertIndex)
    {
        Debug.Log($"[HomeBaseUI] MoveCardToHand called for {card?.cardName} at index {insertIndex}");
        
        if (card == null) 
        {
            Debug.LogWarning("[HomeBaseUI] MoveCardToHand: card is null");
            return;
        }
        
        // Validate insert index and ensure it's within bounds
        if (insertIndex < 0)
        {
            Debug.LogWarning($"[HomeBaseUI] Invalid insert index: {insertIndex}, clamping to 0");
            insertIndex = 0;
        }
        
        // Get current hand size to validate insert index
        int currentHandSize = selectedHand.Count;
        if (insertIndex > currentHandSize)
        {
            Debug.LogWarning($"[HomeBaseUI] Insert index {insertIndex} exceeds hand size {currentHandSize}, clamping to {currentHandSize}");
            insertIndex = currentHandSize;
        }
        
        Debug.Log($"[HomeBaseUI] Current deck count: {currentDeck.Count}");
        Debug.Log($"[HomeBaseUI] Current hand count: {selectedHand.Count}");
        
        // Check if card is in deck (either currentDeck or PlayerDeckManager's deck)
        bool cardInDeck = currentDeck.Contains(card);
        if (!cardInDeck && PlayerDeckManager.Instance != null)
        {
            var managerDeck = PlayerDeckManager.Instance.GetCurrentDeck();
            cardInDeck = managerDeck.Contains(card);
            Debug.Log($"[HomeBaseUI] Card found in PlayerDeckManager deck: {cardInDeck}");
        }
        
        if (!cardInDeck) 
        {
            Debug.LogWarning($"[HomeBaseUI] Card {card.cardName} not found in deck, cannot move to hand");
            return;
        }
        
        Debug.Log($"[HomeBaseUI] Removing card from deck and adding to hand");
        
        // Remove from deck and add to hand at specific position
        currentDeck.Remove(card);
        if (PlayerDeckManager.Instance != null)
        {
            PlayerDeckManager.Instance.MoveCardFromDeckToHandAtPosition(card, insertIndex);
        }
        
        // Update local selectedHand list
        if (!selectedHand.Contains(card))
        {
            // Ensure insert index is within bounds
            insertIndex = Mathf.Clamp(insertIndex, 0, selectedHand.Count);
            selectedHand.Insert(insertIndex, card);
            Debug.Log($"[HomeBaseUI] Added card to selectedHand at index {insertIndex}");
        }
        else
        {
            // If card is already in selectedHand, reorder it
            selectedHand.Remove(card);
            insertIndex = Mathf.Clamp(insertIndex, 0, selectedHand.Count);
            selectedHand.Insert(insertIndex, card);
            Debug.Log($"[HomeBaseUI] Reordered card in selectedHand to index {insertIndex}");
        }
        
        Debug.Log($"[HomeBaseUI] Moving GameObject to hand container");
        
        // Move the GameObject
        MoveCardGameObjectToContainer(card, deckContainer, handContainer, insertIndex);
        
        // Verify the card was actually moved by finding it in the hand container
        CardUI movedCardUI = FindCardUIInContainer(card, handContainer);
        if (movedCardUI != null)
        {
            Debug.Log($"[HomeBaseUI] Card GameObject parent after move: {movedCardUI.transform.parent?.name}");
            Debug.Log($"[HomeBaseUI] Card GameObject sibling index after move: {movedCardUI.transform.GetSiblingIndex()}");
            Debug.Log($"[HomeBaseUI] Card GameObject position after move: {movedCardUI.transform.localPosition}");
        }
        else
        {
            Debug.LogWarning($"[HomeBaseUI] Could not find moved card in hand container for verification");
        }
        
        // Also verify the card is no longer in the deck container
        CardUI deckCardUI = FindCardUIInContainer(card, deckContainer);
        if (deckCardUI != null)
        {
            Debug.LogWarning($"[HomeBaseUI] Card is still found in deck container after move attempt!");
        }
        else
        {
            Debug.Log($"[HomeBaseUI] Card successfully removed from deck container");
        }
        
        // Update counts
        UpdateDeckCount();
        UpdateHandCount();
        
        Debug.Log($"[HomeBaseUI] MoveCardToHand completed. New deck count: {currentDeck.Count}, New hand count: {selectedHand.Count}");
        
        // Update requirement text if starting hand panel is active
        if (startingHandRequirementPanel != null && startingHandRequirementPanel.activeInHierarchy)
        {
            UpdateRequirementText();
            
            // Automatically enable explore button if 5 cards are selected
            if (selectedHand.Count == 5 && !hasConfirmedStartingHand)
            {
                Debug.Log("[HomeBaseUI] 5 cards selected, automatically enabling explore button");
                if (exploreMapButton != null)
                {
                    exploreMapButton.interactable = true;
                    Debug.Log("[HomeBaseUI] Explore button enabled automatically");
                }
            }
        }
        
        // Check and fix any card count discrepancies
        CheckAndFixCardCount();
    }
    
    private void MoveCardToDeck(CardSO card, int insertIndex)
    {
        if (card == null) return;
        
        // Validate insert index
        if (insertIndex < 0)
        {
            Debug.LogWarning($"[HomeBaseUI] Invalid insert index: {insertIndex}, clamping to 0");
            insertIndex = 0;
        }
        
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
            // Ensure insert index is within bounds
            insertIndex = Mathf.Clamp(insertIndex, 0, currentDeck.Count);
            currentDeck.Insert(insertIndex, card);
        }
        else
        {
            // If card is already in currentDeck, reorder it
            currentDeck.Remove(card);
            insertIndex = Mathf.Clamp(insertIndex, 0, currentDeck.Count);
            currentDeck.Insert(insertIndex, card);
        }
        
        // Move the GameObject
        MoveCardGameObjectToContainer(card, handContainer, deckContainer, insertIndex);
        
        // Update counts
        UpdateDeckCount();
        UpdateHandCount();
        
        // Update requirement text if starting hand panel is active
        if (startingHandRequirementPanel != null && startingHandRequirementPanel.activeInHierarchy)
        {
            UpdateRequirementText();
            
            // Automatically enable explore button if 5 cards are selected
            if (selectedHand.Count == 5 && !hasConfirmedStartingHand)
            {
                Debug.Log("[HomeBaseUI] 5 cards selected, automatically enabling explore button");
                if (exploreMapButton != null)
                {
                    exploreMapButton.interactable = true;
                    Debug.Log("[HomeBaseUI] Explore button enabled automatically");
                }
            }
        }
        
        // Check and fix any card count discrepancies
        CheckAndFixCardCount();
    }
    
    private void MoveCardGameObjectToContainer(CardSO card, Transform fromContainer, Transform toContainer, int insertIndex)
    {
        Debug.Log($"[HomeBaseUI] MoveCardGameObjectToContainer called for {card?.cardName} from {fromContainer?.name} to {toContainer?.name} at index {insertIndex}");
        
        if (card == null || fromContainer == null || toContainer == null) 
        {
            Debug.LogWarning($"[HomeBaseUI] MoveCardGameObjectToContainer: Invalid parameters - card: {card != null}, fromContainer: {fromContainer != null}, toContainer: {toContainer != null}");
            return;
        }
        
        // Validate insert index
        if (insertIndex < 0)
        {
            Debug.LogWarning($"[HomeBaseUI] Invalid insert index: {insertIndex}, clamping to 0");
            insertIndex = 0;
        }
        
        Debug.Log($"[HomeBaseUI] Searching for CardUI in fromContainer {fromContainer.name}");
        CardUI[] cardUIs = fromContainer.GetComponentsInChildren<CardUI>();
        Debug.Log($"[HomeBaseUI] Found {cardUIs.Length} CardUI components in fromContainer");
        
        foreach (var cardUI in cardUIs)
        {
            Debug.Log($"[HomeBaseUI] Checking CardUI: {cardUI?.CardData?.cardName} against target: {card?.cardName}");
            if (cardUI.CardData == card)
            {
                Debug.Log($"[HomeBaseUI] Found matching CardUI, moving GameObject");
                
                // Store original parent for debugging
                Transform originalParent = cardUI.transform.parent;
                Debug.Log($"[HomeBaseUI] Original parent: {originalParent?.name}");
                
                cardUI.transform.SetParent(toContainer, false);
                Debug.Log($"[HomeBaseUI] GameObject parent changed to: {cardUI.transform.parent?.name}");
                
                // Ensure insert index is within bounds
                insertIndex = Mathf.Clamp(insertIndex, 0, toContainer.childCount);
                Debug.Log($"[HomeBaseUI] Setting sibling index to: {insertIndex}");
                cardUI.transform.SetSiblingIndex(insertIndex);
                
                Debug.Log($"[HomeBaseUI] GameObject moved successfully");
                
                // After moving the card, reorder all cards in the target container
                ReorderCardsInContainer(toContainer, toContainer == handContainer ? "Hand" : "Deck");
                return;
            }
        }
        
        Debug.LogWarning($"[HomeBaseUI] No CardUI found for card {card?.cardName} in fromContainer {fromContainer?.name}");
    }
    
    private void ReorderCardInHand(CardSO card, int newIndex)
    {
        if (card == null) return;
        
        Debug.Log($"[HomeBaseUI] ReorderCardInHand called for {card?.cardName} to index {newIndex}");
        
        // Validate new index
        if (newIndex < 0)
        {
            Debug.LogWarning($"[HomeBaseUI] Invalid new index: {newIndex}, clamping to 0");
            newIndex = 0;
        }
        
        // Remove from current position and insert at new position
        int oldIndex = selectedHand.IndexOf(card);
        Debug.Log($"[HomeBaseUI] Card found in selectedHand at index {oldIndex}");
        
        selectedHand.Remove(card);
        newIndex = Mathf.Clamp(newIndex, 0, selectedHand.Count);
        selectedHand.Insert(newIndex, card);
        
        Debug.Log($"[HomeBaseUI] Card moved in selectedHand from index {oldIndex} to {newIndex}");
        
        // Update PlayerDeckManager
        if (PlayerDeckManager.Instance != null)
        {
            PlayerDeckManager.Instance.SetCurrentHand(selectedHand);
            Debug.Log($"[HomeBaseUI] Updated PlayerDeckManager with new hand order");
        }
        
        // Move the GameObject to the new position
        CardUI[] cardUIs = handContainer.GetComponentsInChildren<CardUI>();
        Debug.Log($"[HomeBaseUI] Found {cardUIs.Length} CardUI components in hand container");
        
        foreach (var cardUI in cardUIs)
        {
            if (cardUI.CardData == card)
            {
                Debug.Log($"[HomeBaseUI] Found matching CardUI, setting sibling index to {newIndex}");
                cardUI.transform.SetSiblingIndex(newIndex);
                Debug.Log($"[HomeBaseUI] CardUI sibling index set to {cardUI.transform.GetSiblingIndex()}");
                break;
            }
        }
        
        // Reorder all cards in the hand container to ensure proper layout
        ReorderCardsInContainer(handContainer, "Hand");
        UpdateHandCount();
        
        Debug.Log($"[HomeBaseUI] ReorderCardInHand completed for {card?.cardName}");
    }
    
    private void ReorderCardInDeck(CardSO card, int newIndex)
    {
        if (card == null) return;
        
        // Validate new index
        if (newIndex < 0)
        {
            Debug.LogWarning($"[HomeBaseUI] Invalid new index: {newIndex}, clamping to 0");
            newIndex = 0;
        }
        
        // Remove from current position and insert at new position
        int oldIndex = currentDeck.IndexOf(card);
        currentDeck.Remove(card);
        newIndex = Mathf.Clamp(newIndex, 0, currentDeck.Count);
        currentDeck.Insert(newIndex, card);
        
        // Move the GameObject to the new position
        CardUI[] cardUIs = deckContainer.GetComponentsInChildren<CardUI>();
        foreach (var cardUI in cardUIs)
        {
            if (cardUI.CardData == card)
            {
                cardUI.transform.SetSiblingIndex(newIndex);
                break;
            }
        }
        
        // Reorder all cards in the deck container to ensure proper layout
        ReorderCardsInContainer(deckContainer, "Deck");
        UpdateDeckCount();
    }
    
    private void ClearAllCardSelections()
    {
        // Only clear if there's actually a selection to clear
        if (selectedCard == null) return;
        
        // Clear selections more efficiently by only checking the containers we know have cards
        ClearContainerSelections(deckContainer);
        ClearContainerSelections(handContainer);
        
        selectedCard = null;
    }
    
    private void ClearContainerSelections(Transform container)
    {
        if (container == null) return;
        
        CardUI[] cardUIs = container.GetComponentsInChildren<CardUI>();
        foreach (var cardUI in cardUIs)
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
                handCountText.text = $"Hand: {handCount}/5"; // Fixed: Changed from 4 to 5 to match starting hand requirement
            }
            else
            {
                handCountText.text = "Hand: 0/5"; // Fixed: Changed from 4 to 5 to match starting hand requirement
                Debug.LogWarning("[HomeBaseUI] PlayerDeckManager.Instance is null in UpdateHandCount");
            }
        }
    }
    
    private void UpdateDeckCount()
    {
        if (deckCountText != null)
        {
            // Use the local currentDeck variable to maintain consistency
            // This prevents race conditions where PlayerDeckManager might return different values
            if (currentDeck != null)
            {
                // Get progression information from PlayerDeckManager
                string progressionText = "";
                if (PlayerDeckManager.Instance != null)
                {
                    int currentSize = currentDeck.Count;
                    int targetSize = PlayerDeckManager.Instance.DeckSize; // Current target deck size
                    int maxSize = PlayerDeckManager.Instance.MaxDeckSize;
                    int gamesPlayed = PlayerDeckManager.Instance.GamesPlayed;
                    int threshold = 3; // deckSizeIncreaseThreshold
                    int increaseAmount = 2; // deckSizeIncreaseAmount
                    
                    // Calculate next increase
                    int gamesUntilNextIncrease = threshold - (gamesPlayed % threshold);
                    if (gamesUntilNextIncrease == threshold) gamesUntilNextIncrease = 0;
                    
                    if (targetSize < maxSize)
                    {
                        if (gamesUntilNextIncrease == 0)
                        {
                            progressionText = $" (+{increaseAmount} next game)";
                        }
                        else
                        {
                            progressionText = $" (+{increaseAmount} in {gamesUntilNextIncrease} games)";
                        }
                    }
                    
                    // Show current cards vs target size vs max size
                    int startingSize = PlayerDeckManager.Instance.StartingDeckSize;
                    if (targetSize == maxSize)
                    {
                        deckCountText.text = $"Deck: {currentSize}/{maxSize} cards (Max reached)";
                    }
                    else if (targetSize > startingSize)
                    {
                        deckCountText.text = $"Deck: {currentSize}/{targetSize} cards{progressionText}";
                    }
                    else
                    {
                        deckCountText.text = $"Deck: {currentSize}/{targetSize} cards";
                    }
                }
                else
                {
                    deckCountText.text = $"Deck: {currentDeck.Count} cards";
                }
                
                Debug.Log($"[HomeBaseUI] UpdateDeckCount: Updated UI to show {currentDeck.Count} cards");
            }
            else
            {
                deckCountText.text = "Deck: 0 cards";
                Debug.LogWarning("[HomeBaseUI] UpdateDeckCount: currentDeck is null, showing 0 cards");
            }
        }
    }
    
    private void RefreshDeck()
    {
        // Try to find and trigger CardSetupManager if it exists
        var cardSetupManager = FindFirstObjectByType<CardSetupManager>();
        if (cardSetupManager != null)
        {
            cardSetupManager.TestCardLoading();
        }
        
        StartCoroutine(LoadPlayerDeckWithRetry());
    }
    
    private void ConfirmHandSelection()
    {
        if (selectedHand.Count != 5) // Fixed: Changed from 4 to 5 to match starting hand requirement
        {
            Debug.LogWarning("Must select exactly 5 cards for your hand!");
            return;
        }
        
        PlayerDeckManager.Instance.SetCurrentHand(selectedHand);
        Debug.Log("Hand confirmed and saved!");
    }
    
    private void ConfirmStartingHand()
    {
        if (selectedHand.Count != 5) // Increased from 4 for better balance
        {
            Debug.LogWarning("Must select exactly 5 cards for your starting hand!");
            return;
        }
        
        // Save the starting hand
        if (PlayerDeckManager.Instance != null)
        {
            PlayerDeckManager.Instance.SetCurrentHand(selectedHand);
            PlayerDeckManager.Instance.MarkStartingHandConfirmed();
            Debug.Log("Starting hand confirmed and saved!");
        }
        
        // Mark as confirmed
        hasConfirmedStartingHand = true;
        
        // Hide requirement panel
        if (startingHandRequirementPanel != null)
            startingHandRequirementPanel.SetActive(false);
        
        // Enable explore button
        if (exploreMapButton != null)
            exploreMapButton.interactable = true;
        
        // Update UI
        UpdateHandCount();
    }
    
    /// <summary>
    /// Suggests a balanced starting hand with more attack cards for better battle success
    /// </summary>
    private void SuggestBalancedHand()
    {
        if (PlayerDeckManager.Instance == null || currentDeck == null || currentDeck.Count == 0)
        {
            Debug.LogWarning("[HomeBaseUI] Cannot suggest balanced hand - no deck available");
            return;
        }
        
        var suggestedHand = new List<CardSO>();
        var attackCards = currentDeck.Where(c => c.cardType == CardType.Fight && c.basePower > 0).ToList();
        var defensiveCards = currentDeck.Where(c => c.cardType == CardType.Fight && c.baseHealing > 0).ToList();
        var utilityCards = currentDeck.Where(c => !(c.cardType == CardType.Fight && (c.basePower > 0 || c.baseHealing > 0))).ToList();
        
        // Suggest 70% attack, 20% defensive, 10% utility
        int targetAttackCards = Mathf.RoundToInt(5 * 0.7f); // 3-4 attack cards
        int targetDefensiveCards = Mathf.RoundToInt(5 * 0.2f); // 1 defensive card
        int targetUtilityCards = Mathf.RoundToInt(5 * 0.1f); // 0-1 utility card
        
        // Add attack cards first
        for (int i = 0; i < Mathf.Min(targetAttackCards, attackCards.Count); i++)
        {
            suggestedHand.Add(attackCards[i]);
        }
        
        // Add defensive cards
        for (int i = 0; i < Mathf.Min(targetDefensiveCards, defensiveCards.Count); i++)
        {
            suggestedHand.Add(defensiveCards[i]);
        }
        
        // Add utility cards
        for (int i = 0; i < Mathf.Min(targetUtilityCards, utilityCards.Count); i++)
        {
            suggestedHand.Add(utilityCards[i]);
        }
        
        // If we don't have enough, fill with more attack cards
        while (suggestedHand.Count < 5 && attackCards.Count > 0)
        {
            var remainingAttackCards = attackCards.Where(c => !suggestedHand.Contains(c)).ToList();
            if (remainingAttackCards.Count > 0)
            {
                suggestedHand.Add(remainingAttackCards[0]);
            }
            else
            {
                break;
            }
        }
        
        // If still not enough, add any remaining cards
        while (suggestedHand.Count < 5 && currentDeck.Count > 0)
        {
            var remainingCards = currentDeck.Where(c => !suggestedHand.Contains(c)).ToList();
            if (remainingCards.Count > 0)
            {
                suggestedHand.Add(remainingCards[0]);
            }
            else
            {
                break;
            }
        }
        
        Debug.Log($"[HomeBaseUI] Suggested balanced hand - Attack: {suggestedHand.Count(c => c.cardType == CardType.Fight && c.basePower > 0)}, " +
                  $"Defensive: {suggestedHand.Count(c => c.cardType == CardType.Fight && c.baseHealing > 0)}, " +
                  $"Utility: {suggestedHand.Count(c => !(c.cardType == CardType.Fight && (c.basePower > 0 || c.baseHealing > 0)))}");
        
        // Auto-select the suggested hand
        selectedHand.Clear();
        selectedHand.AddRange(suggestedHand);
        DisplayHand();
        
        Debug.Log("[HomeBaseUI] Balanced hand suggestion applied!");
    }
    

    
    [ContextMenu("Suggest Balanced Hand")]
    public void SuggestBalancedHandManual()
    {
        Debug.Log("[HomeBaseUI] Manually suggesting balanced hand...");
        SuggestBalancedHand();
        Debug.Log("[HomeBaseUI] Balanced hand suggestion complete!");
    }
    
    [ContextMenu("Check and Fix Card Count")]
    public void CheckAndFixCardCount()
    {
        Debug.Log("[HomeBaseUI] Checking and fixing card count discrepancy...");
        
        // Check the actual cards in the hand container
        if (handContainer != null)
        {
            CardUI[] handCards = handContainer.GetComponentsInChildren<CardUI>();
            Debug.Log($"[HomeBaseUI] Found {handCards.Length} CardUI components in hand container");
            
            // Update selectedHand to match what's actually in the container
            selectedHand.Clear();
            foreach (var cardUI in handCards)
            {
                if (cardUI != null && cardUI.CardData != null)
                {
                    selectedHand.Add(cardUI.CardData);
                    Debug.Log($"[HomeBaseUI] Added {cardUI.CardData.cardName} to selectedHand");
                }
            }
            
            Debug.Log($"[HomeBaseUI] selectedHand count after fix: {selectedHand.Count}");
            
            // Update the UI
            UpdateRequirementText();
            UpdateHandCount();
            
            // Check if explore button should be enabled
            if (selectedHand.Count >= 5 && !hasConfirmedStartingHand)
            {
                if (exploreMapButton != null)
                {
                    exploreMapButton.interactable = true;
                    Debug.Log("[HomeBaseUI] Explore button enabled after card count fix");
                }
            }
        }
        
        Debug.Log("[HomeBaseUI] Card count check and fix complete!");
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
                if (currentHand != null && currentHand.Count >= 5) // Increased from 4 for better balance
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
        if (!hasConfirmedStartingHand)
        {
            Debug.LogWarning("You must confirm your starting hand before exploring!");
            // Show requirement panel again
            if (startingHandRequirementPanel != null)
                startingHandRequirementPanel.SetActive(true);
            return;
        }
        
        // Store the selected hand in BattleContext before transitioning
        if (PlayerDeckManager.Instance != null)
        {
            List<CardSO> currentHand = PlayerDeckManager.Instance.GetCurrentHand();
            if (currentHand != null && currentHand.Count > 0)
            {
                BattleContext.SetSelectedHand(currentHand);
                Debug.Log($"[HomeBaseUI] Stored {currentHand.Count} cards in BattleContext before exploring");
            }
            else
            {
                Debug.LogWarning("[HomeBaseUI] No hand available to store in BattleContext");
            }
        }
        else
        {
            Debug.LogWarning("[HomeBaseUI] PlayerDeckManager.Instance is null, cannot store hand");
        }
        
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
    
    private void OnResetGameClicked()
    {
        if (resetConfirmationPanel != null)
        {
            resetConfirmationPanel.SetActive(true);
        }
    }
    
    private void ConfirmGameReset()
    {
        Debug.Log("[HomeBaseUI] Resetting game to start fresh...");
        
        // Clear all player data
        if (PlayerDeckManager.Instance != null)
        {
            PlayerDeckManager.Instance.ResetToNewGame();
        }
        
        if (EnergyManager.Instance != null)
        {
            EnergyManager.Instance.ResetToNewGame();
        }
        
        // Hide confirmation panel
        if (resetConfirmationPanel != null)
        {
            resetConfirmationPanel.SetActive(false);
        }
        
        // Reload the scene to start fresh
        StartCoroutine(ReloadScene());
    }
    
    private void CancelGameReset()
    {
        if (resetConfirmationPanel != null)
        {
            resetConfirmationPanel.SetActive(false);
        }
    }
    
    private IEnumerator ReloadScene()
    {
        yield return new WaitForSeconds(0.5f);
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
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
            
            // Add more attack cards for better balance
            // Strong Attack
            var strongAttack = ScriptableObject.CreateInstance<CardSO>();
            strongAttack.cardName = "Strong Attack";
            strongAttack.description = "Deal 8 damage to target";
            strongAttack.cardType = CardType.Fight;
            strongAttack.rarity = Rarity.Common;
            strongAttack.energyCost = 2;
            strongAttack.basePower = 8;
            strongAttack.baseHealing = 0;
            strongAttack.isConsumable = false;
            strongAttack.canBeModified = true;
            fallbackCards.Add(strongAttack);
            
            // Quick Strike
            var quickStrike = ScriptableObject.CreateInstance<CardSO>();
            quickStrike.cardName = "Quick Strike";
            quickStrike.description = "Deal 3 damage to target";
            quickStrike.cardType = CardType.Fight;
            quickStrike.rarity = Rarity.Common;
            quickStrike.energyCost = 0;
            quickStrike.basePower = 3;
            quickStrike.baseHealing = 0;
            quickStrike.isConsumable = false;
            quickStrike.canBeModified = true;
            fallbackCards.Add(quickStrike);
            
            // Heavy Strike
            var heavyStrike = ScriptableObject.CreateInstance<CardSO>();
            heavyStrike.cardName = "Heavy Strike";
            heavyStrike.description = "Deal 12 damage to target";
            heavyStrike.cardType = CardType.Fight;
            heavyStrike.rarity = Rarity.Common;
            heavyStrike.energyCost = 3;
            heavyStrike.basePower = 12;
            heavyStrike.baseHealing = 0;
            heavyStrike.isConsumable = false;
            heavyStrike.canBeModified = true;
            fallbackCards.Add(heavyStrike);
            
            // Rapid Strike
            var rapidStrike = ScriptableObject.CreateInstance<CardSO>();
            rapidStrike.cardName = "Rapid Strike";
            rapidStrike.description = "Deal 4 damage twice to target";
            rapidStrike.cardType = CardType.Fight;
            rapidStrike.rarity = Rarity.Common;
            rapidStrike.energyCost = 2;
            rapidStrike.basePower = 4;
            rapidStrike.baseHealing = 0;
            rapidStrike.isConsumable = false;
            rapidStrike.canBeModified = true;
            rapidStrike.hitCount = 2; // Deal damage twice
            fallbackCards.Add(rapidStrike);
            
            // Piercing Strike
            var piercingStrike = ScriptableObject.CreateInstance<CardSO>();
            piercingStrike.cardName = "Piercing Strike";
            piercingStrike.description = "Deal 6 damage, ignore 2 block";
            piercingStrike.cardType = CardType.Fight;
            piercingStrike.rarity = Rarity.Common;
            piercingStrike.energyCost = 1;
            piercingStrike.basePower = 6;
            piercingStrike.baseHealing = 0;
            piercingStrike.isConsumable = false;
            piercingStrike.canBeModified = true;
            piercingStrike.ignoreBlock = 2; // Ignore 2 block
            fallbackCards.Add(piercingStrike);
            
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
            
            // Defensive Stance
            var defensiveStance = ScriptableObject.CreateInstance<CardSO>();
            defensiveStance.cardName = "Defensive Stance";
            defensiveStance.description = "Gain 8 block, draw 1 card";
            defensiveStance.cardType = CardType.Fight;
            defensiveStance.rarity = Rarity.Common;
            defensiveStance.energyCost = 1;
            defensiveStance.basePower = 0;
            defensiveStance.baseHealing = 8;
            defensiveStance.isConsumable = false;
            defensiveStance.canBeModified = true;
            defensiveStance.drawCards = 1; // Draw 1 card
            fallbackCards.Add(defensiveStance);
            
            // Battle Rage
            var battleRage = ScriptableObject.CreateInstance<CardSO>();
            battleRage.cardName = "Battle Rage";
            battleRage.description = "Deal 7 damage, gain 1 energy";
            battleRage.cardType = CardType.Fight;
            battleRage.rarity = Rarity.Common;
            battleRage.energyCost = 1;
            battleRage.basePower = 7;
            battleRage.baseHealing = 0;
            battleRage.isConsumable = false;
            battleRage.canBeModified = true;
            battleRage.energyGain = 1; // Gain 1 energy
            fallbackCards.Add(battleRage);
            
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
        
        // CRITICAL: Disable raycast target to prevent blocking card clicks
        handContainerHighlight.raycastTarget = false;
        
        // Set the highlight to fill the entire hand container
        RectTransform highlightRect = highlightObj.GetComponent<RectTransform>();
        highlightRect.anchorMin = Vector2.zero;
        highlightRect.anchorMax = Vector2.one;
        highlightRect.sizeDelta = Vector2.zero;
        highlightRect.anchoredPosition = Vector2.zero;
        
        // Make sure the highlight is behind other UI elements
        highlightRect.SetAsFirstSibling();
    }

    private void SetupDeckContainerHighlight()
    {
        if (deckContainer == null) return;
        
        // Create a highlight image as a child of the deck container
        GameObject highlightObj = new GameObject("DeckContainerHighlight");
        highlightObj.transform.SetParent(deckContainer, false);
        
        deckContainerHighlight = highlightObj.AddComponent<Image>();
        deckContainerHighlight.color = normalColor;
        
        // CRITICAL: Disable raycast target to prevent blocking card clicks
        deckContainerHighlight.raycastTarget = false;
        
        // Set the highlight to fill the entire deck container
        RectTransform highlightRect = highlightObj.GetComponent<RectTransform>();
        highlightRect.anchorMin = Vector2.zero;
        highlightRect.anchorMax = Vector2.one;
        highlightRect.sizeDelta = Vector2.zero;
        highlightRect.anchoredPosition = Vector2.zero;
        
        // Make sure the highlight is behind other UI elements
        highlightRect.SetAsFirstSibling();
    }

    private int GetInsertIndexFromMouse(Transform container, Vector2 mousePosition)
    {
        if (container == null) return 0;
        
        // If container is empty, always insert at index 0
        if (container.childCount == 0)
        {
            return 0;
        }
        
        // Convert mouse position to local position in container
        RectTransform containerRect = container.GetComponent<RectTransform>();
        if (containerRect == null) return 0;
        
        Vector2 localPoint;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(containerRect, mousePosition, null, out localPoint))
        {
            return 0; // Default to beginning if conversion fails
        }
        
        // Find the insertion index based on X position
        int insertIndex = 0;
        
        // Get all children and sort them by X position
        List<RectTransform> children = new List<RectTransform>();
        for (int i = 0; i < container.childCount; i++)
        {
            var child = container.GetChild(i) as RectTransform;
            if (child != null)
            {
                children.Add(child);
            }
        }
        
        // Sort children by X position
        children.Sort((a, b) => a.localPosition.x.CompareTo(b.localPosition.x));
        
        // Find insertion point
        for (int i = 0; i < children.Count; i++)
        {
            if (localPoint.x < children[i].localPosition.x)
            {
                insertIndex = i;
                break;
            }
            insertIndex = i + 1;
        }
        
        // Ensure the insert index is within valid bounds
        insertIndex = Mathf.Clamp(insertIndex, 0, container.childCount);
        
        return insertIndex;
    }

    private void ShowInsertionIndicator(Transform container, int insertIndex)
    {
        if (container == null) return;
        
        // Validate insert index
        if (insertIndex < 0)
        {
            Debug.LogWarning($"[HomeBaseUI] Invalid insert index: {insertIndex}, clamping to 0");
            insertIndex = 0;
        }
        
        // Ensure insert index is within bounds
        insertIndex = Mathf.Clamp(insertIndex, 0, container.childCount);
        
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
    
    [ContextMenu("Test Drag Events")]
    public System.Collections.IEnumerator TestDragEvents()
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
            yield return StartCoroutine(TestDragEnd(allCardUIs[0]));
        }
        
        yield return null; // Ensure it's a proper coroutine
    }
    
    private System.Collections.IEnumerator TestDragEnd(CardUI cardUI)
    {
        yield return new WaitForSeconds(0.1f);
        HandleCardDragEnded(cardUI);
    }
    
    [ContextMenu("Test Container Detection")]
    public void TestContainerDetection()
    {
        Debug.Log("[HomeBaseUI] Testing container detection...");
        
        Vector2 mousePos = Input.mousePosition;
        Debug.Log($"[HomeBaseUI] Current mouse position: {mousePos}");
        
        if (handContainer != null)
        {
            bool overHand = IsCardOverContainerAlternative(handContainer);
            Debug.Log($"[HomeBaseUI] Mouse over hand container: {overHand}");
        }
        
        if (deckContainer != null)
        {
            bool overDeck = IsCardOverContainerAlternative(deckContainer);
            Debug.Log($"[HomeBaseUI] Mouse over deck container: {overDeck}");
        }
    }

    [ContextMenu("Test Container Highlights")]
    public void TestContainerHighlights()
    {
        Debug.Log("[HomeBaseUI] Testing container highlights...");
        
        if (handContainerHighlight != null)
        {
            Debug.Log($"[HomeBaseUI] Hand container highlight found: {handContainerHighlight.name}");
            handContainerHighlight.color = highlightColor;
            Debug.Log("[HomeBaseUI] Set hand container highlight to highlight color");
        }
        else
        {
            Debug.LogError("[HomeBaseUI] Hand container highlight is null!");
        }
        
        if (deckContainerHighlight != null)
        {
            Debug.Log($"[HomeBaseUI] Deck container highlight found: {deckContainerHighlight.name}");
            deckContainerHighlight.color = highlightColor;
            Debug.Log("[HomeBaseUI] Set deck container highlight to highlight color");
        }
        else
        {
            Debug.LogError("[HomeBaseUI] Deck container highlight is null!");
        }
        
        // Reset colors after a short delay
        StartCoroutine(ResetHighlightColors());
    }
    
    private System.Collections.IEnumerator ResetHighlightColors()
    {
        yield return new WaitForSeconds(1f);
        
        if (handContainerHighlight != null)
        {
            handContainerHighlight.color = normalColor;
            Debug.Log("[HomeBaseUI] Reset hand container highlight to normal color");
        }
        
        if (deckContainerHighlight != null)
        {
            deckContainerHighlight.color = normalColor;
            Debug.Log("[HomeBaseUI] Reset deck container highlight to normal color");
        }
    }

    [ContextMenu("Test Card Selection Performance")]
    public void TestCardSelectionPerformance()
    {
        Debug.Log("[HomeBaseUI] Testing card selection performance...");
        
        if (currentDeck.Count == 0)
        {
            Debug.LogWarning("[HomeBaseUI] No cards in deck to test selection with!");
            return;
        }
        
        // Test selection performance
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        
        // Test selecting the first card
        CardSO testCard = currentDeck[0];
        HandleCardSelection(testCard);
        
        stopwatch.Stop();
        Debug.Log($"[HomeBaseUI] Card selection took {stopwatch.ElapsedMilliseconds}ms");
        
        // Test clearing selection
        stopwatch.Restart();
        ClearAllCardSelections();
        stopwatch.Stop();
        Debug.Log($"[HomeBaseUI] Clearing selection took {stopwatch.ElapsedMilliseconds}ms");
        
        // Test finding card UI
        stopwatch.Restart();
        CardUI foundCardUI = FindCardUIInContainer(testCard, deckContainer);
        stopwatch.Stop();
        Debug.Log($"[HomeBaseUI] Finding card UI took {stopwatch.ElapsedMilliseconds}ms, found: {foundCardUI != null}");
    }

    [ContextMenu("Test Card Click Detection")]
    public void TestCardClickDetection()
    {
        Debug.Log("[HomeBaseUI] Testing card click detection...");
        
        if (deckContainer == null)
        {
            Debug.LogError("[HomeBaseUI] Deck container is null!");
            return;
        }
        
        // Find all cards in the deck
        CardUI[] deckCards = deckContainer.GetComponentsInChildren<CardUI>();
        Debug.Log($"[HomeBaseUI] Found {deckCards.Length} cards in deck");
        
        foreach (var cardUI in deckCards)
        {
            if (cardUI == null) continue;
            
            // Check Image component
            var image = cardUI.GetComponent<Image>();
            if (image != null)
            {
                // Fix common issues
                if (!image.raycastTarget)
                {
                    image.raycastTarget = true;
                }
                
                if (image.color.a < 0.1f)
                {
                    image.color = new Color(image.color.r, image.color.g, image.color.b, 0.1f);
                }
            }
            else
            {
                Debug.LogError($"[HomeBaseUI] - Missing Image component on {cardUI.CardData?.cardName}!");
            }
            
            // Check RectTransform
            var rectTransform = cardUI.GetComponent<RectTransform>();
            if (rectTransform == null)
            {
                Debug.LogError($"[HomeBaseUI] - Missing RectTransform component on {cardUI.CardData?.cardName}!");
            }
            
            // Check layer
            if (cardUI.gameObject.layer != 5)
            {
                cardUI.gameObject.layer = 5;
            }
            
            // Check if parent containers might be blocking events
            Transform parent = cardUI.transform.parent;
            int parentLevel = 0;
            while (parent != null && parentLevel < 5) // Limit to 5 levels up to avoid infinite loops
            {
                var parentImage = parent.GetComponent<Image>();
                if (parentImage != null)
                {
                    string parentType = "Unknown";
                    if (parent.name.Contains("Panel")) parentType = "Panel";
                    else if (parent.name.Contains("Container")) parentType = "Container";
                    else if (parent.name.Contains("Area")) parentType = "Area";
                    else if (parent.name.Contains("UI")) parentType = "UI";
                    
                    // Auto-fix if it's a UI container
                    if (parentImage.raycastTarget && (parentType == "Panel" || parentType == "Container" || parentType == "Area"))
                    {
                        parentImage.raycastTarget = false;
                    }
                }
                parent = parent.parent;
                parentLevel++;
            }
        }
        
        // Test container highlights
        if (handContainerHighlight != null && handContainerHighlight.raycastTarget)
        {
            handContainerHighlight.raycastTarget = false;
        }
        
        if (deckContainerHighlight != null && deckContainerHighlight.raycastTarget)
        {
            deckContainerHighlight.raycastTarget = false;
        }
        
        Debug.Log("[HomeBaseUI] Card click detection test complete");
    }

    [ContextMenu("Test Manual Card Click")]
    public void TestManualCardClick()
    {
        Debug.Log("[HomeBaseUI] Testing manual card click...");
        
        if (deckContainer == null)
        {
            Debug.LogError("[HomeBaseUI] Deck container is null!");
            return;
        }
        
        // Find the first card in the deck
        CardUI firstCard = deckContainer.GetComponentInChildren<CardUI>();
        if (firstCard != null)
        {
            Debug.Log($"[HomeBaseUI] Testing manual click on card: {firstCard.CardData?.cardName}");
            
            // Manually trigger the card selection
            HandleCardSelection(firstCard.CardData);
            
            // Also test if the card can receive pointer events
            var image = firstCard.GetComponent<Image>();
            if (image != null)
            {
                Debug.Log($"[HomeBaseUI] Card image raycastTarget: {image.raycastTarget}, color.a: {image.color.a}");
            }
        }
        else
        {
            Debug.LogWarning("[HomeBaseUI] No cards found in deck to test!");
        }
    }
    
    [ContextMenu("Force Refresh Deck Display")]
    public void ForceRefreshDeckDisplay()
    {
        Debug.Log("[HomeBaseUI] Force refreshing deck display...");
        
        if (PlayerDeckManager.Instance != null)
        {
            // Reload the deck from PlayerDeckManager
            currentDeck = PlayerDeckManager.Instance.GetCurrentDeck();
            Debug.Log($"[HomeBaseUI] ForceRefreshDeckDisplay: Reloaded deck with {currentDeck?.Count ?? 0} cards");
            
            // Force display the deck
            DisplayDeck();
            
            // Update counts
            UpdateDeckCount();
            UpdateHandCount();
        }
        else
        {
            Debug.LogError("[HomeBaseUI] PlayerDeckManager.Instance is null!");
        }
    }

    private void FixParentRaycastBlocking()
    {
        // Fix HomeBaseUi parent
        var homeBaseImage = GetComponent<Image>();
        if (homeBaseImage != null && homeBaseImage.raycastTarget)
        {
            homeBaseImage.raycastTarget = false;
        }
        
        // Search for any UI elements in the hierarchy that might be blocking
        SearchAndFixBlockingElements(transform);
        
        // Also check for any other parent UI elements that might be blocking
        Transform parent = transform.parent;
        while (parent != null)
        {
            SearchAndFixBlockingElements(parent);
            parent = parent.parent;
        }
    }
    
    private void SearchAndFixBlockingElements(Transform root)
    {
        if (root == null) return;
        
        // Check the root transform itself
        CheckAndFixImage(root);
        
        // Recursively check all children
        for (int i = 0; i < root.childCount; i++)
        {
            Transform child = root.GetChild(i);
            if (child != null)
            {
                CheckAndFixImage(child);
                // Recursively check children of children
                SearchAndFixBlockingElements(child);
            }
        }
    }
    
    private void CheckAndFixImage(Transform transform)
    {
        var image = transform.GetComponent<Image>();
        if (image != null && image.raycastTarget)
        {
            // Determine if this is a UI container that shouldn't block events
            string objectName = transform.name.ToLower();
            bool isUIContainer = objectName.Contains("panel") || 
                                objectName.Contains("container") || 
                                objectName.Contains("area") || 
                                objectName.Contains("background") ||
                                objectName.Contains("ui") ||
                                objectName.Contains("canvas");
            
            if (isUIContainer)
            {
                image.raycastTarget = false;
            }
        }
    }

    [ContextMenu("Fix Parent Raycast Blocking")]
    public void FixParentRaycastBlockingManual()
    {
        FixParentRaycastBlocking();
    }

    [ContextMenu("Inspect UI Hierarchy")]
    public void InspectUIHierarchy()
    {
        Debug.Log("[HomeBaseUI] === UI Hierarchy Inspection ===");
        InspectTransformHierarchy(transform, 0);
        Debug.Log("[HomeBaseUI] === End UI Hierarchy Inspection ===");
    }
    
    private void InspectTransformHierarchy(Transform transform, int depth)
    {
        if (transform == null) return;
        
        string indent = new string(' ', depth * 2);
        string objectInfo = $"{indent}{transform.name}";
        
        // Check for Image component
        var image = transform.GetComponent<Image>();
        if (image != null)
        {
            objectInfo += $" [Image: raycastTarget={image.raycastTarget}, color.a={image.color.a}]";
        }
        
        // Check for other relevant components
        if (transform.GetComponent<Canvas>() != null) objectInfo += " [Canvas]";
        if (transform.GetComponent<CanvasGroup>() != null) objectInfo += " [CanvasGroup]";
        if (transform.GetComponent<RectTransform>() != null) objectInfo += " [RectTransform]";
        
        Debug.Log(objectInfo);
        
        // Recursively check children
        for (int i = 0; i < transform.childCount; i++)
        {
            InspectTransformHierarchy(transform.GetChild(i), depth + 1);
        }
    }

    /// <summary>
    /// Reset player health to full when returning to home base
    /// </summary>
    private void ResetPlayerHealthOnReturn()
    {
        if (PlayerHealthManager.Instance != null)
        {
            // Check if player is returning from death
            if (PlayerHealthManager.Instance.IsDead)
            {
                Debug.Log("[HomeBaseUI] Player returning from death, resetting health to full.");
                PlayerHealthManager.Instance.ResetToFullHealth();
            }
            else
            {
                Debug.Log("[HomeBaseUI] Player returning normally, health maintained.");
            }
        }
        else
        {
            Debug.LogWarning("[HomeBaseUI] PlayerHealthManager not found!");
        }
    }
    
    /// <summary>
    /// Setup UI elements and validation
    /// </summary>
    private void SetupUI()
    {
        // Check if EventSystem exists
        var eventSystem = FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>();
        if (eventSystem == null)
        {
            Debug.LogError("[HomeBaseUI] No EventSystem found in scene! Drag and drop will not work.");
        }
        
        // Check if Canvas exists
        var canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("[HomeBaseUI] No Canvas found in scene!");
        }
        
        ValidateReferences();
        
        // Initialize UI containers and highlights
        InitializeUI();
        
        // Fix parent UI elements that might block card clicks
        FixParentRaycastBlocking();
        
        // Final validation of container highlights
        if (handContainerHighlight == null)
        {
            Debug.LogError("[HomeBaseUI] Hand container highlight is still null after initialization!");
        }
        
        if (deckContainerHighlight == null)
        {
            Debug.LogError("[HomeBaseUI] Deck container highlight is still null after initialization!");
        }
    }
    
    /// <summary>
    /// Setup card management systems
    /// </summary>
    private void SetupCardManagement()
    {
        // Check if CardUIManager exists
        if (CardUIManager.Instance == null)
        {
            Debug.LogError("[HomeBaseUI] CardUIManager not found! Make sure it exists in the scene.");
            return;
        }
        
        if (PlayerDeckManager.Instance == null)
        {
            Debug.LogError("[HomeBaseUI] PlayerDeckManager not found! Make sure it exists in the scene.");
            return;
        }
        
        // Ensure CardSetupManager exists in the scene
        var cardSetupManager = FindFirstObjectByType<CardSetupManager>();
        if (cardSetupManager == null)
        {
            Debug.LogWarning("[HomeBaseUI] CardSetupManager not found in scene! Creating one automatically...");
            cardSetupManager = CardSetupManager.EnsureExists();
        }
        
        StartCoroutine(LoadPlayerDeckWithRetry());
        
        // Check if this is a new game or continuing
        CheckStartingHandRequirement();
    }
    
    /// <summary>
    /// Load saved progress if available
    /// </summary>
    private void LoadSavedProgress()
    {
        Debug.Log("[HomeBaseUI] Attempting to load saved progress...");
        
        // Wait a frame to ensure all managers are initialized
        StartCoroutine(LoadSavedProgressDelayed());
    }
    
    /// <summary>
    /// Load saved progress after a delay to ensure managers are ready
    /// </summary>
    private IEnumerator LoadSavedProgressDelayed()
    {
        // Wait a frame to ensure all managers are initialized
        yield return null;
        
        // Wait for all managers to be ready
        int maxWaitFrames = 100; // Wait up to 100 frames (about 2 seconds)
        int waitCount = 0;
        
        while (waitCount < maxWaitFrames)
        {
            if (SaveSystem.IsGameStateValidForLoading())
            {
                Debug.Log("[HomeBaseUI] All managers are ready, proceeding to load saved progress");
                break;
            }
            
            waitCount++;
            yield return null;
        }
        
        if (waitCount >= maxWaitFrames)
        {
            Debug.LogWarning("[HomeBaseUI] Timed out waiting for managers to be ready, will start fresh");
            yield break;
        }
        
        // Check if we have saved progress to load
        if (PlayerPrefs.HasKey("Symbiopic_Save_CurrentChapter"))
        {
            Debug.Log("[HomeBaseUI] Found saved progress, loading...");
            
            // Try to load the saved progress
            try
            {
                SaveSystem.LoadProgressWhenReady();
                Debug.Log("[HomeBaseUI] Successfully loaded saved progress");
                
                // Update the UI to reflect the loaded state
                UpdateRequirementText();
                UpdateHandCount();
                UpdateDeckCount();
                
                // Check if starting hand was already confirmed
                if (PlayerDeckManager.Instance != null && PlayerDeckManager.Instance.HasConfirmedStartingHand)
                {
                    hasConfirmedStartingHand = true;
                    if (startingHandRequirementPanel != null)
                        startingHandRequirementPanel.SetActive(false);
                    
                    // Enable explore button if hand was confirmed
                    if (exploreMapButton != null)
                        exploreMapButton.interactable = true;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[HomeBaseUI] Error loading saved progress: {e.Message}\n{e.StackTrace}");
                Debug.Log("[HomeBaseUI] Will start with fresh game state");
            }
        }
        else
        {
            Debug.Log("[HomeBaseUI] No saved progress found, starting fresh");
        }
    }


} 