
using UnityEngine;
using UnityEngine.UI;

public class PauseSettingsMenu : MonoBehaviour
{
    [Header("Settings Panel")]
    [SerializeField] private GameObject settingsPanel;

    [Header("Toggles")]
    [SerializeField] private Toggle hapticsToggle;
    [SerializeField] private Toggle fpsToggle;

    [Header("Performance Overlay")]
    [SerializeField] private PerformanceOverlay performanceOverlay;

    private void Awake()
    {
        if (settingsPanel != null)
        {
            var template = settingsPanel.transform.Find("TestHapticsButton")?.GetComponent<Button>();
            if (template != null)
            {
                AddPerformanceButton(template, "Tier", .04f, .29f, DeviceTier.NextTier,
                    () => $"Tier: {DeviceTier.OverrideName} ({DeviceTier.CurrentName})");
                AddPerformanceButton(template, "Frame rate", .71f, .96f, DeviceTier.ToggleFrameRate,
                    () => DeviceTier.HighFPS ? "High FPS" : "Balanced");
            }
        }
        if (hapticsToggle != null)
        {
            hapticsToggle.onValueChanged.AddListener(
                OnHapticsChanged
            );
        }

        if (fpsToggle != null)
        {
            fpsToggle.onValueChanged.AddListener(
                OnFPSChanged
            );
        }
    }

    private static void AddPerformanceButton(Button template, string title, float left, float right,
        UnityEngine.Events.UnityAction changeSetting, System.Func<string> caption)
    {
        Button button = Instantiate(template, template.transform.parent);
        button.name = title;
        button.onClick = new Button.ButtonClickedEvent();
        var bounds = (RectTransform)button.transform;
        bounds.anchorMin = new Vector2(left, .31f);
        bounds.anchorMax = new Vector2(right, .42f);
        bounds.offsetMin = bounds.offsetMax = Vector2.zero;
        var label = button.GetComponentInChildren<TMPro.TMP_Text>();
        label.text = caption();
        button.onClick.AddListener(() => { changeSetting(); label.text = caption(); });
    }

    private void OnEnable()
    {
        // Always return to the main Pause screen.
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        RefreshToggles();
    }

    private void OnDestroy()
    {
        if (hapticsToggle != null)
        {
            hapticsToggle.onValueChanged.RemoveListener(
                OnHapticsChanged
            );
        }

        if (fpsToggle != null)
        {
            fpsToggle.onValueChanged.RemoveListener(
                OnFPSChanged
            );
        }
    }

    private void RefreshToggles()
    {
        if (hapticsToggle != null)
        {
            hapticsToggle.SetIsOnWithoutNotify(
                GameSettings.HapticsEnabled
            );
        }

        if (fpsToggle != null)
        {
            fpsToggle.SetIsOnWithoutNotify(
                GameSettings.ShowFPS
            );
        }
    }

    public void OpenSettings()
    {
        RefreshToggles();

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
        else
        {
            Debug.LogError(
                "PauseSettingsMenu: SettingsPanel " +
                "is not assigned."
            );
        }
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }

    private void OnHapticsChanged(bool enabled)
    {
        GameSettings.SetHaptics(enabled);
    }

    private void OnFPSChanged(bool enabled)
    {
        GameSettings.SetShowFPS(enabled);

        if (performanceOverlay != null)
        {
            performanceOverlay.SetVisible(enabled);
        }
        else
        {
            Debug.LogWarning(
                "PauseSettingsMenu: PerformanceOverlay " +
                "is not assigned."
            );
        }
    }

    public void TestHaptics()
    {
        GameSettings.Vibrate();
    }
}
