
using UnityEngine;

public class PlayerXP : MonoBehaviour
{
    [Header("Level")]
    [SerializeField] private int level = 1;

    [Header("XP")]
    [SerializeField] private int currentXP = 0;
    [SerializeField] private int xpToNextLevel = 5;

    [Header("UI")]
    [SerializeField] private LevelUpUI levelUpUI;

    private int totalXPCollected;

    public static PlayerXP Collector { get; private set; }
    public int MagnetRank { get; set; }
    public float GrabRadius => 1.5f + .8f * MagnetRank;
    private void OnEnable() => Collector = this;
    private void OnDisable() { if (Collector == this) Collector = null; }

    public int Level => level;
    public int CurrentXP => currentXP;
    public int XPToNextLevel => xpToNextLevel;
    public int TotalXPCollected => totalXPCollected;

    private void Awake()
    {
        xpToNextLevel = Mathf.Max(1, xpToNextLevel);
    }

    public void AddXP(int amount)
    {
        if (amount <= 0)
            return;

        currentXP += amount;
        totalXPCollected += amount;

        if (currentXP >= xpToNextLevel)
        {
            LevelUp();
        }
    }

    public void GrantBossLevel() => LevelUp(true);

    private void LevelUp(bool bossReward = false)
    {
        ArenaAudio.Play(Cue.Level);
        int xpCost = bossReward ? 0 : xpToNextLevel;

        // Spend the XP needed for this level.
        // Any extra XP is carried forward.
        currentXP -= xpCost;

        level++;

        // Increase the next level requirement.
        xpToNextLevel += 3;

        Debug.Log(
            $"LEVEL UP! Level {level}"
        );

        // CA2 local telemetry.
        // Records the XP spent to reach the level.
        Telemetry.Log(
            "level_up",
            "level=" + level +
            " xp_spent=" + xpCost +
            " xp_remaining=" + currentXP +
            " next_xp_cost=" + xpToNextLevel +
            " total_xp_collected=" + totalXPCollected
        );

        if (levelUpUI != null)
        {
            levelUpUI.ShowLevelUp();
        }
        else
        {
            Debug.LogError(
                "PlayerXP: LevelUpUI has not been assigned!"
            );
        }
    }

    public void Restore(ArenaCheckpoint data)
    {
        level = data.level;
        currentXP = data.xp;
        xpToNextLevel = data.nextXP;
        totalXPCollected = data.collected;
    }

}
