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
        var checkpoint = ArenaCheckpoint.Read(false);
        if (playLabel != null) playLabel.text = checkpoint == null ? "Begin run" : "Continue run";
        BuildTitleControls(checkpoint);
    }

    private void BuildTitleControls(ArenaCheckpoint checkpoint)
    {
        Transform canvas = versionLabel.canvas.transform;
        var info = Instantiate(versionLabel, canvas);
        info.name = "Run details";
        Place(info.rectTransform, .061f, .475f, .47f, .55f);
        info.alignment = TextAlignmentOptions.MidlineLeft;
        info.fontSizeMax = 32;
        info.color = new Color(1f, .84f, .62f);
        int seconds = checkpoint == null ? 0 : Mathf.FloorToInt(checkpoint.seconds);
        info.text = checkpoint == null ? "Three wardens   /   Three minutes" :
            $"Level {checkpoint.level}   /   {seconds / 60}:{seconds % 60:00} elapsed";
        info.raycastTarget = false;

        var original = playLabel.GetComponentInParent<Button>();
        var sound = new GameObject("Sound", typeof(RectTransform), typeof(Image), typeof(Button));
        var rect = (RectTransform)sound.transform;
        rect.SetParent(canvas, false);
        Place(rect, .06f, .105f, .215f, .193f);
        var skin = sound.GetComponent<Image>();
        skin.sprite = original.image.sprite;
        skin.type = original.image.type;
        skin.color = new Color(.26f, .35f, .40f);
        var button = sound.GetComponent<Button>();
        button.targetGraphic = skin;
        var label = Instantiate(playLabel, rect);
        label.text = ArenaAudio.SoundOn ? "Sound on" : "Sound off";
        button.onClick.AddListener(() =>
        {
            ArenaAudio.Toggle();
            label.text = ArenaAudio.SoundOn ? "Sound on" : "Sound off";
        });
        var endless = Instantiate(button, canvas);
        endless.name = "EndlessButton";
        endless.onClick = new Button.ButtonClickedEvent();
        endless.interactable = SurvivalRunGoal.EndlessUnlocked;
        endless.GetComponentInChildren<TMP_Text>().text = endless.interactable
            ? (ArenaCheckpoint.Read(true) == null ? "Begin Endless" : "Continue Endless")
            : "Endless - win the arena to unlock";
        endless.onClick.AddListener(() => EnterArena(true));
        Place((RectTransform)endless.transform, .06f, .246f, .38f, .335f);
        Place((RectTransform)canvas.Find("CreditsButton"), .06f, .147f, .215f, .228f);
        Place((RectTransform)canvas.Find("FeedbackButton"), .225f, .147f, .38f, .228f);
        Place(rect, .06f, .045f, .215f, .125f);
        Place(versionLabel.rectTransform, .23f, .045f, .39f, .115f);
        versionLabel.alignment = TextAlignmentOptions.MidlineLeft;
    }

    private static void Place(RectTransform rect, float left, float bottom, float right, float top)
    {
        rect.anchorMin = new Vector2(left, bottom);
        rect.anchorMax = new Vector2(right, top);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private bool loading;

    public void PlayGame() => EnterArena(false);

    private async void EnterArena(bool endless)
    {
        if (loading || (endless && !SurvivalRunGoal.EndlessUnlocked)) return;
        ArenaCheckpoint.Endless = endless;
        loading = true;
        ArenaAudio.Play(Cue.Menu);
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
        ArenaAudio.Play(Cue.Menu);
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
        info.text = "<b>Arcane Survivor</b>\nBy Jer Power\n\n" +
            "Defeat the red wardens at minutes 1, 2 and 3. Drag on the left to move.\n" +
            "Your staff fires automatically. Collect blue gems for upgrades and red flasks for health.\nCast pulse when your mana is full to strike nearby demons.\n\n" +
            $"One sigil per minute survived, two more for victory. Every three sigils add 5 starting HP, up to 15.\n" +
            $"Sigils: {SurvivalRunGoal.Sigils}   Ward: +{SurvivalRunGoal.WardBonus} HP\n\n" +
            $"Version {Application.version}  •  Unity {Application.unityVersion}\n" +
            $"{SystemInfo.deviceModel}  •  {(Debug.isDebugBuild ? "Development" : "Non-development")}\n" +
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
        ArenaAudio.Play(Cue.Menu);
    }
}
