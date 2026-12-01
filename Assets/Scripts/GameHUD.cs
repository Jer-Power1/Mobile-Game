using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameHUD : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerXP playerXP;

    [Header("Bars")]
    [SerializeField] private Slider healthBar;
    [SerializeField] private Slider xpBar;

    [Header("Text")]
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text timerText;

    [SerializeField] private Slider manaBar;
    [SerializeField] private Button pulseButton;
    [SerializeField] private TMP_Text pulseLabel;
    [SerializeField] private MagicNova nova;
    private float runTime;
    private int displayedLevel = -1;
    private int displayedSecond = -1;

    private void Start()
    {
        SetupHealthBar();
        SetupXPBar();
        UpdateHUD();
    }

    private void Update()
    {
        runTime += Time.deltaTime;

        UpdateHUD();
        UpdateTimer();
        if (nova != null && manaBar != null)
        {
            manaBar.value = nova.Mana;
            bool ready = nova.Mana >= 100f;
            pulseButton.interactable = ready && Time.timeScale > 0f;
            pulseLabel.text = ready ? "Cast pulse" : "Charging";
        }
    }

    private void SetupHealthBar()
    {
        if (playerHealth == null || healthBar == null)
            return;

        healthBar.minValue = 0;
        healthBar.maxValue = playerHealth.MaxHealth;
        healthBar.value = playerHealth.CurrentHealth;
    }

    private void SetupXPBar()
    {
        if (playerXP == null || xpBar == null)
            return;

        xpBar.minValue = 0;
        xpBar.maxValue = playerXP.XPToNextLevel;
        xpBar.value = playerXP.CurrentXP;
    }

    private void UpdateHUD()
    {
        if (playerHealth != null && healthBar != null)
        {
            healthBar.maxValue = playerHealth.MaxHealth;
            healthBar.value = playerHealth.CurrentHealth;
        }

        if (playerXP != null && xpBar != null)
        {
            xpBar.maxValue = playerXP.XPToNextLevel;
            xpBar.value = playerXP.CurrentXP;
        }

        if (playerXP != null && levelText != null && playerXP.Level != displayedLevel)
        {
            displayedLevel = playerXP.Level;
            levelText.text = $"Level {playerXP.Level}";
        }
    }

    private void UpdateTimer()
    {
        if (timerText == null)
            return;

        int totalSeconds = Mathf.FloorToInt(runTime);
        if (displayedSecond == totalSeconds) return;
        displayedSecond = totalSeconds;
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text = $"{minutes:00}:{seconds:00}";
    }
    public void RestoreClock(float seconds) => runTime = seconds;
}
