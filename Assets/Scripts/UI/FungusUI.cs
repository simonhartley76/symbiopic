using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

// Add namespace for FungusData and FungusModType
using Cards;

public class FungusUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI durationText;
    [SerializeField] private Image background;
    [SerializeField] private Button fungusButton;
    [SerializeField] private GameObject selectionHighlight;

    private FungusData fungusData;
    public event Action<FungusData> OnFungusSelected;

    private void Awake()
    {
        if (fungusButton != null)
        {
            fungusButton.onClick.AddListener(OnFungusClicked);
        }
    }

    public void Initialize(FungusData data)
    {
        fungusData = data;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (fungusData == null) return;

        if (nameText != null)
            nameText.text = fungusData.modName;

        if (descriptionText != null)
            descriptionText.text = fungusData.description;

        if (icon != null && fungusData.icon != null)
            icon.sprite = fungusData.icon;

        if (durationText != null)
        {
            if (fungusData.isPermanent)
                durationText.text = "Permanent";
            else
                durationText.text = $"{fungusData.duration} turns";
        }

        // Set background color based on fungus type
        if (background != null)
        {
            Color fungusColor = GetFungusColor(fungusData);
            background.color = fungusColor;
        }
    }

    private Color GetFungusColor(FungusData data)
    {
        // You can customize these colors based on your game's theme
        return data.modType switch
        {
            FungusModType.Buff => new Color(0.2f, 0.8f, 0.2f, 0.8f), // Green
            FungusModType.Debuff => new Color(0.8f, 0.2f, 0.2f, 0.8f), // Red
            FungusModType.Heal => new Color(0.2f, 0.2f, 0.8f, 0.8f), // Blue
            _ => new Color(0.5f, 0.5f, 0.5f, 0.8f) // Gray
        };
    }

    private void OnFungusClicked()
    {
        OnFungusSelected?.Invoke(fungusData);
        SetSelected(true);
    }

    public void SetSelected(bool selected)
    {
        if (selectionHighlight != null)
            selectionHighlight.SetActive(selected);
    }
} 