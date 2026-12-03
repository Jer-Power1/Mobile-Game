using System;
using UnityEngine;

[Serializable]
public class ArenaCheckpoint
{
    public static bool Endless { get; set; }
    private static string Slot(bool endless) => endless ? "ArcaneSurvivor_Endless_v1" : "ArcaneSurvivor_Run_v1";
    public int version = 1;
    public float seconds, mana, protection, spawnTimer, difficultyTimer, interval;
    public Vector2 position;
    public int health, level, xp, nextXP, collected;
    public int[] ranks;
    public int bossesSpawned;
    public EnemyState[] enemies;
    public Vector2[] gems;
    public Vector2[] flasks;

    [Serializable]
    public struct EnemyState
    {
        public Vector2 position;
        public int health;
        public DemonKind kind;
        public float shotDelay;
        public int bossMinute, endlessBonus;
    }

    public static ArenaCheckpoint Read() => Read(Endless);

    public static ArenaCheckpoint Read(bool endless)
    {
        string key = Slot(endless);
        if (!PlayerPrefs.HasKey(key)) return null;
        try
        {
            var data = JsonUtility.FromJson<ArenaCheckpoint>(PlayerPrefs.GetString(key));
            if (data != null && data.version == 1 && data.health > 0 && data.nextXP > 0 &&
                (data.ranks?.Length == 6 || data.ranks?.Length == 7 || data.ranks?.Length == 8) && data.enemies != null && data.gems != null)
                return data;
        }
        catch (ArgumentException error) { Debug.LogWarning(error.Message); }
        return null;
    }

    public void Store()
    {
        PlayerPrefs.SetString(Slot(Endless), JsonUtility.ToJson(this));
        PlayerPrefs.Save();
    }

    public static void Clear() => PlayerPrefs.DeleteKey(Slot(Endless));
}
