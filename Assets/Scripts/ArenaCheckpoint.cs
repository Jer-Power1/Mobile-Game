using System;
using UnityEngine;

[Serializable]
public class ArenaCheckpoint
{
    private const string Key = "ArcaneSurvivor_Run_v1";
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
        public int bossMinute;
    }

    public static ArenaCheckpoint Read()
    {
        if (!PlayerPrefs.HasKey(Key)) return null;
        try
        {
            var data = JsonUtility.FromJson<ArenaCheckpoint>(PlayerPrefs.GetString(Key));
            if (data != null && data.version == 1 && data.health > 0 && data.nextXP > 0 &&
                (data.ranks?.Length == 6 || data.ranks?.Length == 7 || data.ranks?.Length == 8) && data.enemies != null && data.gems != null)
                return data;
        }
        catch (ArgumentException error) { Debug.LogWarning(error.Message); }
        return null;
    }

    public void Store()
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(this));
        PlayerPrefs.Save();
    }

    public static void Clear() => PlayerPrefs.DeleteKey(Key);
}
