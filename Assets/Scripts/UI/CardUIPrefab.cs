using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(CardUI))]
public class CardUIPrefab : MonoBehaviour
{
    [Header("Required References")]
    [SerializeField] private Image cardBackground;
    [SerializeField] private Image cardImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI energyCostText;
    [SerializeField] private TextMeshProUGUI powerText;
    [SerializeField] private Image typeIcon;
    [SerializeField] private Image selectionHighlight;
    [SerializeField] private Button cardButton;

    private void Reset()
    {
        // Auto-setup references when component is added
        cardBackground = GetComponent<Image>();
        cardImage = transform.Find("CardImage")?.GetComponent<Image>();
        nameText = transform.Find("NameText")?.GetComponent<TextMeshProUGUI>();
        descriptionText = transform.Find("DescriptionText")?.GetComponent<TextMeshProUGUI>();
        energyCostText = transform.Find("EnergyCostText")?.GetComponent<TextMeshProUGUI>();
        powerText = transform.Find("PowerText")?.GetComponent<TextMeshProUGUI>();
        typeIcon = transform.Find("TypeIcon")?.GetComponent<Image>();
        selectionHighlight = transform.Find("SelectionHighlight")?.GetComponent<Image>();
        cardButton = GetComponent<Button>();
    }
} 