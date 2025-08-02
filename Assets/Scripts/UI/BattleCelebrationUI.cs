using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class BattleCelebrationUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject celebrationPanel;
    [SerializeField] private TextMeshProUGUI celebrationText;
    [SerializeField] private Image backgroundOverlay;
    [SerializeField] private Button continueButton;
    [SerializeField] private GameObject victoryParticles;
    [SerializeField] private GameObject defeatParticles;
    
    [Header("Animation Settings")]
    [SerializeField] private float fadeInDuration = 0.5f;
    [SerializeField] private float celebrationDuration = 2f;
    [SerializeField] private float fadeOutDuration = 0.5f;
    
    [Header("Text Settings")]
    [SerializeField] private string victoryMessage = "VICTORY!";
    [SerializeField] private string defeatMessage = "DEFEAT!";
    [SerializeField] private Color victoryColor = Color.green;
    [SerializeField] private Color defeatColor = Color.red;
    
    private bool isCelebrating = false;
    
    public System.Action OnCelebrationComplete;
    
    private void Awake()
    {
        if (celebrationPanel != null)
            celebrationPanel.SetActive(false);
            
        if (continueButton != null)
            continueButton.onClick.AddListener(OnContinueClicked);
    }
    
    public void ShowVictory()
    {
        if (isCelebrating) return;
        StartCoroutine(ShowCelebration(true));
    }
    
    public void ShowDefeat()
    {
        if (isCelebrating) return;
        StartCoroutine(ShowCelebration(false));
    }
    
    private IEnumerator ShowCelebration(bool isVictory)
    {
        isCelebrating = true;
        
        // Setup UI
        if (celebrationPanel != null)
            celebrationPanel.SetActive(true);
            
        if (celebrationText != null)
        {
            celebrationText.text = isVictory ? victoryMessage : defeatMessage;
            celebrationText.color = isVictory ? victoryColor : defeatColor;
        }
        
        // Show appropriate particles
        if (victoryParticles != null)
            victoryParticles.SetActive(isVictory);
        if (defeatParticles != null)
            defeatParticles.SetActive(!isVictory);
        
        // Fade in
        if (backgroundOverlay != null)
        {
            Color startColor = backgroundOverlay.color;
            startColor.a = 0f;
            backgroundOverlay.color = startColor;
            
            float elapsed = 0f;
            while (elapsed < fadeInDuration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(0f, 0.8f, elapsed / fadeInDuration);
                startColor.a = alpha;
                backgroundOverlay.color = startColor;
                yield return null;
            }
        }
        
        // Wait for celebration duration
        yield return new WaitForSeconds(celebrationDuration);
        
        // Show continue button
        if (continueButton != null)
            continueButton.gameObject.SetActive(true);
    }
    
    private void OnContinueClicked()
    {
        StartCoroutine(HideCelebration());
    }
    
    private IEnumerator HideCelebration()
    {
        // Hide continue button
        if (continueButton != null)
            continueButton.gameObject.SetActive(false);
        
        // Fade out
        if (backgroundOverlay != null)
        {
            Color startColor = backgroundOverlay.color;
            float elapsed = 0f;
            while (elapsed < fadeOutDuration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(0.8f, 0f, elapsed / fadeOutDuration);
                startColor.a = alpha;
                backgroundOverlay.color = startColor;
                yield return null;
            }
        }
        
        // Hide panel
        if (celebrationPanel != null)
            celebrationPanel.SetActive(false);
            
        // Hide particles
        if (victoryParticles != null)
            victoryParticles.SetActive(false);
        if (defeatParticles != null)
            defeatParticles.SetActive(false);
        
        isCelebrating = false;
        
        // Notify completion
        OnCelebrationComplete?.Invoke();
    }
    
    public bool IsCelebrating => isCelebrating;
} 