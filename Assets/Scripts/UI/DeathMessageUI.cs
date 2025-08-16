using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// Displays a death message overlay when the player dies
/// </summary>
public class DeathMessageUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject deathPanel;
    [SerializeField] private TextMeshProUGUI deathMessageText;
    [SerializeField] private TextMeshProUGUI countdownText;
    
    [Header("Settings")]
    [SerializeField] private string deathMessage = "YOU DIED!";
    [SerializeField] private string returnMessage = "Returning to home base in {0} seconds...";
    [SerializeField] private float messageDuration = 3f;
    [SerializeField] private Color deathTextColor = Color.red;
    [SerializeField] private Color countdownTextColor = Color.white;
    
    private bool isShowingDeathMessage = false;
    
    private void Start()
    {
        // Hide death panel initially
        if (deathPanel != null)
        {
            deathPanel.SetActive(false);
        }
        
        // Subscribe to player death events
        if (PlayerHealthManager.Instance != null)
        {
            PlayerHealthManager.Instance.OnPlayerDied += ShowDeathMessage;
        }
        else
        {
            Debug.LogWarning("[DeathMessageUI] PlayerHealthManager not found!");
        }
        
        // Set text colors
        if (deathMessageText != null)
        {
            deathMessageText.color = deathTextColor;
        }
        
        if (countdownText != null)
        {
            countdownText.color = countdownTextColor;
        }
    }
    
    private void OnDestroy()
    {
        // Unsubscribe from events
        if (PlayerHealthManager.Instance != null)
        {
            PlayerHealthManager.Instance.OnPlayerDied -= ShowDeathMessage;
        }
    }
    
    /// <summary>
    /// Show the death message overlay
    /// </summary>
    public void ShowDeathMessage()
    {
        if (isShowingDeathMessage) return;
        
        isShowingDeathMessage = true;
        
        // Show death panel
        if (deathPanel != null)
        {
            deathPanel.SetActive(true);
        }
        
        // Set death message text
        if (deathMessageText != null)
        {
            deathMessageText.text = deathMessage;
        }
        
        // Start countdown
        StartCoroutine(ShowCountdown());
    }
    
    /// <summary>
    /// Show countdown before returning to home base
    /// </summary>
    private IEnumerator ShowCountdown()
    {
        float remainingTime = messageDuration;
        
        while (remainingTime > 0)
        {
            // Update countdown text
            if (countdownText != null)
            {
                int seconds = Mathf.CeilToInt(remainingTime);
                countdownText.text = string.Format(returnMessage, seconds);
            }
            
            yield return new WaitForSeconds(0.1f);
            remainingTime -= 0.1f;
        }
        
        // Hide death panel
        if (deathPanel != null)
        {
            deathPanel.SetActive(false);
        }
        
        isShowingDeathMessage = false;
    }
    
    /// <summary>
    /// Manually trigger death message (for testing)
    /// </summary>
    [ContextMenu("Test Death Message")]
    public void TestDeathMessage()
    {
        ShowDeathMessage();
    }
    
    /// <summary>
    /// Hide death message immediately
    /// </summary>
    public void HideDeathMessage()
    {
        if (deathPanel != null)
        {
            deathPanel.SetActive(false);
        }
        isShowingDeathMessage = false;
        StopAllCoroutines();
    }
}
