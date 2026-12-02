using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private TMP_Text versionLabel;
    [SerializeField] private TMP_Text playLabel;
    private GameObject aboutPanel;

    private void Start()
    {
        versionLabel.text = $"Version {Application.version}";
        if (playLabel != null) playLabel.text = ArenaCheckpoint.Read() == null ? "Begin run" : "Continue run";
    }

    private bool loading;

    public async void PlayGame()
    {
        if (loading) return;
        loading = true;
        versionLabel.text = "Entering the arena...";
        Time.timeScale = 1f;
        try
        {
            await SceneManager.LoadSceneAsync("Game");
        }
        catch (System.Exception error)
        {
            loading = false;
            versionLabel.text = "Arena unavailable. Try again.";
            Debug.LogException(error);
        }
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
            "Defeat the red wardens at minutes 1, 2 and 3. Drag on the left to move.\n" +
            "Your staff fires automatically. Collect blue gems to choose upgrades.\nCast pulse when your mana is full to strike nearby demons.\n\n" +
            $"One sigil per minute survived, two more for victory. Every three sigils add 5 starting HP, up to 15.\n" +
            $"Sigils: {SurvivalRunGoal.Sigils}   Ward: +{SurvivalRunGoal.WardBonus} HP\n\n" +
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
