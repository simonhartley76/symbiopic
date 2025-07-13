using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(RectTransform))]
public class FungusUIPrefab : MonoBehaviour
{
    [Header("Required References")]
    [SerializeField] private Image background;
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI durationText;
    [SerializeField] private Button fungusButton;
    [SerializeField] private GameObject selectionHighlight;

    private void Reset()
    {
        // This will be called when the component is first added
        SetupPrefabStructure();
    }

    private void SetupPrefabStructure()
    {
        // Get or add required components
        RectTransform rectTransform = GetComponent<RectTransform>();
        if (!TryGetComponent<Button>(out var button))
        {
            button = gameObject.AddComponent<Button>();
        }
        if (!TryGetComponent<FungusUI>(out var fungusUI))
        {
            fungusUI = gameObject.AddComponent<FungusUI>();
        }

        // Set default size
        rectTransform.sizeDelta = new Vector2(200, 300);

        // Create background if it doesn't exist
        if (background == null)
        {
            GameObject bgObj = new GameObject("Background");
            bgObj.transform.SetParent(transform, false);
            background = bgObj.AddComponent<Image>();
            background.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);
            RectTransform bgRect = bgObj.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
        }

        // Create selection highlight if it doesn't exist
        if (selectionHighlight == null)
        {
            GameObject highlightObj = new GameObject("SelectionHighlight");
            highlightObj.transform.SetParent(background.transform, false);
            Image highlight = highlightObj.AddComponent<Image>();
            highlight.color = new Color(1f, 1f, 1f, 0.2f);
            RectTransform highlightRect = highlightObj.GetComponent<RectTransform>();
            highlightRect.anchorMin = Vector2.zero;
            highlightRect.anchorMax = Vector2.one;
            highlightRect.sizeDelta = Vector2.zero;
            selectionHighlight = highlightObj;
            selectionHighlight.SetActive(false);
        }

        // Create icon if it doesn't exist
        if (icon == null)
        {
            GameObject iconObj = new GameObject("Icon");
            iconObj.transform.SetParent(transform, false);
            icon = iconObj.AddComponent<Image>();
            RectTransform iconRect = iconObj.GetComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.5f, 0.7f);
            iconRect.anchorMax = new Vector2(0.5f, 0.9f);
            iconRect.sizeDelta = new Vector2(80, 80);
            iconRect.anchoredPosition = Vector2.zero;
        }

        // Create name text if it doesn't exist
        if (nameText == null)
        {
            GameObject nameObj = new GameObject("NameText");
            nameObj.transform.SetParent(transform, false);
            nameText = nameObj.AddComponent<TextMeshProUGUI>();
            nameText.alignment = TextAlignmentOptions.Center;
            nameText.fontSize = 24;
            RectTransform nameRect = nameObj.GetComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0.1f, 0.5f);
            nameRect.anchorMax = new Vector2(0.9f, 0.6f);
            nameRect.sizeDelta = Vector2.zero;
        }

        // Create description text if it doesn't exist
        if (descriptionText == null)
        {
            GameObject descObj = new GameObject("DescriptionText");
            descObj.transform.SetParent(transform, false);
            descriptionText = descObj.AddComponent<TextMeshProUGUI>();
            descriptionText.alignment = TextAlignmentOptions.Center;
            descriptionText.fontSize = 16;
            RectTransform descRect = descObj.GetComponent<RectTransform>();
            descRect.anchorMin = new Vector2(0.1f, 0.3f);
            descRect.anchorMax = new Vector2(0.9f, 0.45f);
            descRect.sizeDelta = Vector2.zero;
        }

        // Create duration text if it doesn't exist
        if (durationText == null)
        {
            GameObject durationObj = new GameObject("DurationText");
            durationObj.transform.SetParent(transform, false);
            durationText = durationObj.AddComponent<TextMeshProUGUI>();
            durationText.alignment = TextAlignmentOptions.Center;
            durationText.fontSize = 14;
            RectTransform durationRect = durationObj.GetComponent<RectTransform>();
            durationRect.anchorMin = new Vector2(0.1f, 0.15f);
            durationRect.anchorMax = new Vector2(0.9f, 0.25f);
            durationRect.sizeDelta = Vector2.zero;
        }

        // Set up button
        fungusButton = button;
        var colors = fungusButton.colors;
        colors.normalColor = new Color(1f, 1f, 1f, 1f);
        colors.highlightedColor = new Color(0.9f, 0.9f, 0.9f, 1f);
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
        fungusButton.colors = colors;

        // Update FungusUI component references
        var fungusUIComponent = GetComponent<FungusUI>();
        if (fungusUIComponent != null)
        {
            // Use reflection to set private fields
            var type = typeof(FungusUI);
            type.GetField("icon", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(fungusUIComponent, icon);
            type.GetField("nameText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(fungusUIComponent, nameText);
            type.GetField("descriptionText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(fungusUIComponent, descriptionText);
            type.GetField("durationText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(fungusUIComponent, durationText);
            type.GetField("background", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(fungusUIComponent, background);
            type.GetField("fungusButton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(fungusUIComponent, fungusButton);
            type.GetField("selectionHighlight", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(fungusUIComponent, selectionHighlight);
        }
    }
} 