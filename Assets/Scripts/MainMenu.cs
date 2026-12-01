using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private TMP_Text versionLabel;
    private GameObject aboutPanel;

    private void Start()
    {
        versionLabel.text = $"Version {Application.version}";
    }

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }

    public void ShowCredits()
    {
        if (aboutPanel == null)
            CreateAboutPanel();

        aboutPanel.SetActive(true);
    }

    private void CreateAboutPanel()
    {
        aboutPanel = new GameObject("About", typeof(RectTransform), typeof(Image), typeof(Button));
        RectTransform panel = aboutPanel.GetComponent<RectTransform>();
        panel.SetParent(versionLabel.canvas.transform, false);
        panel.anchorMin = Vector2.zero;
        panel.anchorMax = Vector2.one;
        panel.offsetMin = panel.offsetMax = Vector2.zero;
        aboutPanel.GetComponent<Image>().color = new Color(0.055f, 0.045f, 0.10f, 1f);
        aboutPanel.GetComponent<Button>().onClick.AddListener(CloseAbout);

        TMP_Text info = Instantiate(versionLabel, panel);
        info.rectTransform.anchorMin = new Vector2(0.10f, 0.08f);
        info.rectTransform.anchorMax = new Vector2(0.90f, 0.92f);
        info.rectTransform.offsetMin = info.rectTransform.offsetMax = Vector2.zero;
        info.alignment = TextAlignmentOptions.Center;
        info.raycastTarget = false;
        info.enableAutoSizing = true;
        info.fontSizeMin = 18;
        info.fontSizeMax = 36;
        info.color = Color.white;
        info.text = "<b>Arcane Survivor</b>\nBy Jerry Power\n\n" +
            "Survive the arena for three minutes. Drag on the left to move.\n" +
            "Your staff fires automatically. Collect blue gems to choose upgrades.\n\n" +
            $"Version {Application.version}  •  Unity {Application.unityVersion}\n" +
            $"{Application.identifier}\n\nTap to return";
    }

    private void Update()
    {
        if (aboutPanel != null && aboutPanel.activeSelf &&
            Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            CloseAbout();
    }

    private void CloseAbout()
    {
        aboutPanel.SetActive(false);
    }
}
