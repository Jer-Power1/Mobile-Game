
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

[DefaultExecutionOrder(100)]
public class SurvivalRunGoal : MonoBehaviour
{
    [Header("Run Settings")]
    [SerializeField] private float survivalDuration = 180f;
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("UI References")]
    [SerializeField] private TMP_Text objectiveText;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Optional Statistics UI")]
    [SerializeField] private TMP_Text winStatsText;
    [SerializeField] private TMP_Text gameOverStatsText;

    private const string SigilKey = "ArcaneSurvivor_Sigils";
    public static int Sigils => Mathf.Max(0, PlayerPrefs.GetInt(SigilKey, 0));
    public static int WardBonus => Mathf.Min(3, Sigils / 3) * 5;
    private int earnedSigils;

    private const string BestTimeKey =
        "ArcaneSurvivor_BestTime";

    private const string TotalRunsKey =
        "ArcaneSurvivor_TotalRuns";

    private const string TotalVictoriesKey =
        "ArcaneSurvivor_TotalVictories";

    public static bool EndlessUnlocked => PlayerPrefs.GetInt(TotalVictoriesKey, 0) > 0;

    private const string LastResultKey =
        "ArcaneSurvivor_LastResult";

    private float elapsedTime;
    private float bestSurvivalTime;

    private int totalRuns;
    private int totalVictories;
    private int lastDisplayedSeconds = -1;

    [SerializeField] private EnemySpawner enemySpawner;
    private bool runFinished;
    private float upgradeNoticeUntil;

    public void AnnounceUpgrade(UpgradeManager.Upgrade upgrade)
    {
        if (objectiveText == null || runFinished) return;
        objectiveText.text = $"<color=#FFD772>{upgrade.upgradeName}</color>  Lv {upgrade.level}";
        upgradeNoticeUntil = elapsedTime + 2f;
        lastDisplayedSeconds = -1;
    }

    private void Start()
    {
        Time.timeScale = 1f;

        LoadProgress();

        elapsedTime = 0f;
        runFinished = false;

        var checkpoint = ArenaCheckpoint.Read();
        if (checkpoint == null)
            totalRuns++;
        else
            RestoreCheckpoint(checkpoint);

        PlayerPrefs.SetInt(TotalRunsKey, totalRuns);
        PlayerPrefs.Save();

        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }
        else
        {
            Debug.LogError(
                "SurvivalRunGoal: WinPanel not assigned!"
            );
        }

        UpdateObjectiveText();

        Debug.Log(
            "[telemetry] level_start level_id=arena_01"
        );
    }

    private void Update()
    {
        if (runFinished)
            return;

        // Existing Game Over screen takes priority.
        if (gameOverPanel != null &&
            gameOverPanel.activeInHierarchy)
        {
            FinishRun(false);
            return;
        }

        // Stop the timer during pause and level-up.
        if (Time.timeScale <= 0f)
            return;

        elapsedTime += Time.deltaTime;

        UpdateObjectiveText();

        if (!ArenaCheckpoint.Endless && elapsedTime >= survivalDuration && (enemySpawner == null || enemySpawner.WardensCleared))
        {
            FinishRun(true);
        }
    }

    private void FinishRun(bool won)
    {
        if (runFinished)
            return;

        runFinished = true;
        ArenaAudio.Play(won ? Cue.Win : Cue.Loss);
        ArenaCheckpoint.Clear();

        if (won)
        {
            elapsedTime = survivalDuration;
            totalVictories++;

            if (objectiveText != null)
            {
                objectiveText.text = totalVictories == 1 ? "ENDLESS UNLOCKED" : "SURVIVED!";
            }

            Time.timeScale = 0f;

            if (winPanel != null)
            {
                winPanel.SetActive(true);
            }

            Debug.Log(
                "[telemetry] level_complete " +
                "level_id=arena_01 " +
                "time_s=" + elapsedTime.ToString("F1")
            );
        }
        else
        {
            Debug.Log(
                "[telemetry] level_fail " +
                "level_id=arena_01 " +
                "time_s=" + elapsedTime.ToString("F1") +
                " cause=game_over"
            );
        }

        SaveRunResult(won);
        RefreshStatisticsText();
    }

    private void LoadProgress()
    {
        bestSurvivalTime =
            PlayerPrefs.GetFloat(BestTimeKey, 0f);

        totalRuns =
            PlayerPrefs.GetInt(TotalRunsKey, 0);

        totalVictories =
            PlayerPrefs.GetInt(TotalVictoriesKey, 0);

        string lastResult =
            PlayerPrefs.GetString(LastResultKey, "None");

        Debug.Log(
            "[Save] Loaded: " +
            "Best=" + bestSurvivalTime.ToString("F1") +
            " Runs=" + totalRuns +
            " Victories=" + totalVictories +
            " Last=" + lastResult
        );
    }

    private void SaveRunResult(bool won)
    {
        UpdateBestTime();
        earnedSigils = Mathf.FloorToInt(elapsedTime / 60f) + (won ? 2 : 0);
        PlayerPrefs.SetInt(SigilKey, Sigils + earnedSigils);

        PlayerPrefs.SetInt(
            TotalVictoriesKey,
            totalVictories
        );

        PlayerPrefs.SetString(
            LastResultKey,
            won ? "Victory" : "Defeat"
        );

        PlayerPrefs.Save();

        Debug.Log(
            "[Save] Run result saved successfully."
        );
    }

    private void UpdateBestTime()
    {
        if (elapsedTime > bestSurvivalTime)
        {
            bestSurvivalTime = elapsedTime;

            PlayerPrefs.SetFloat(
                BestTimeKey,
                bestSurvivalTime
            );
        }
    }

    private void SaveCheckpoint()
    {
        // Preserve the best time reached so far,
        // even if Android closes the application.
        if (!runFinished)
        {
            UpdateBestTime();
        }

        PlayerPrefs.Save();
    }

    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused)
        {
            SaveCheckpoint();
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            SaveCheckpoint();
        }
    }

    private void OnApplicationQuit()
    {
        SaveCheckpoint();
    }

    private void RefreshStatisticsText()
    {
        int seconds =
            Mathf.FloorToInt(bestSurvivalTime);

        int minutes = seconds / 60;
        int remainingSeconds = seconds % 60;

        string statistics =
            $"Best Time: {minutes:00}:{remainingSeconds:00}\n" +
            $"Runs Played: {totalRuns}\n" +
            $"Victories: {totalVictories}   Sigils: {Sigils} (+{earnedSigils})\n" +
            $"Next run ward: +{WardBonus} HP";

        if (winStatsText != null)
        {
            winStatsText.text = totalVictories == 1 ? "Endless mode unlocked!\n" + statistics : statistics;
        }

        if (gameOverStatsText != null)
        {
            gameOverStatsText.text = statistics;
        }
    }

    private void UpdateObjectiveText()
    {
        if (objectiveText == null || elapsedTime < upgradeNoticeUntil)
            return;

        float remaining = Mathf.Max(
            0f,
            survivalDuration - elapsedTime
        );

        int totalSeconds =
            ArenaCheckpoint.Endless ? Mathf.FloorToInt(elapsedTime) : Mathf.CeilToInt(remaining);

        if (totalSeconds == lastDisplayedSeconds)
            return;

        lastDisplayedSeconds = totalSeconds;

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        objectiveText.text =
            ArenaCheckpoint.Endless ? $"ENDLESS   /   WAVE {minutes + 1}   /   {minutes:00}:{seconds:00}" :
            totalSeconds == 0 ? "Defeat the red wardens" :
            enemySpawner == null ? $"SURVIVE  {minutes:00}:{seconds:00}" :
            $"WAVE {enemySpawner.CurrentStage}/4   {minutes:00}:{seconds:00}";
    }

    public void RestartRun()
    {
        ArenaCheckpoint.Clear();
        PlayerPrefs.Save();
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void ReturnToMenu()
    {
        if (!Application.CanStreamedLevelBeLoaded(
            mainMenuSceneName))
        {
            Debug.LogError(
                "Menu scene not found: " +
                mainMenuSceneName
            );

            return;
        }

        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void SaveAndQuit()
    {
        ArenaAudio.Play(Cue.Menu);
        if (runFinished) return;
        var hp = FindAnyObjectByType<PlayerHealth>();
        var xp = hp.GetComponent<PlayerXP>();
        var data = new ArenaCheckpoint {
            seconds = elapsedTime, position = hp.transform.position, health = hp.CurrentHealth, protection = hp.ProtectionRemaining,
            level = xp.Level, xp = xp.CurrentXP, nextXP = xp.XPToNextLevel, collected = xp.TotalXPCollected,
            mana = hp.GetComponent<MagicNova>().Mana, ranks = FindAnyObjectByType<UpgradeManager>().CaptureRanks()
        };
        enemySpawner.Capture(data);
        data.Store();
        ReturnToMenu();
    }

    private void RestoreCheckpoint(ArenaCheckpoint data)
    {
        elapsedTime = data.seconds;
        var hp = FindAnyObjectByType<PlayerHealth>();
        hp.GetComponent<Rigidbody2D>().position = data.position;
        hp.RestoreHealth(data.health, data.protection);
        hp.GetComponent<PlayerXP>().Restore(data);
        hp.GetComponent<MagicNova>().RestoreMana(data.mana);
        FindAnyObjectByType<UpgradeManager>().RestoreRanks(data.ranks);
        enemySpawner.Restore(data);
        FindAnyObjectByType<GameHUD>().RestoreClock(data.seconds);
    }

}
