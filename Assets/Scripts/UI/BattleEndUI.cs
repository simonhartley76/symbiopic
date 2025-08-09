using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Simple UI helper to expose a Return to Map button for draws
/// or manual exit from the battle scene.
/// </summary>
public class BattleEndUI : MonoBehaviour
{
    [SerializeField] private Button returnToMapButton;

    private void Awake()
    {
        if (returnToMapButton != null)
            returnToMapButton.onClick.AddListener(ReturnToMap);
    }

    public void ShowReturnButton(bool show)
    {
        if (returnToMapButton != null)
            returnToMapButton.gameObject.SetActive(show);
    }

    private void ReturnToMap()
    {
        if (SceneController.Instance != null)
        {
            SceneController.Instance.GoToExploreMap();
        }
        else
        {
            Debug.LogError("[BattleEndUI] SceneController not found!");
        }
    }
}


