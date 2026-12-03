
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform player;

    [Header("Spawn Settings")]
    [SerializeField] private float startingSpawnInterval = 2f;
    [SerializeField] private float minimumSpawnInterval = 0.4f;
    [SerializeField] private float spawnDistance = 8f;

    [Header("Difficulty")]
    [SerializeField] private float difficultyIncreaseEvery = 20f;
    [SerializeField] private float spawnIntervalReduction = 0.2f;

    [Header("Maximum Active Enemies")]
    [SerializeField] private int maxEnemiesStage1 = 8;
    [SerializeField] private int maxEnemiesStage2 = 12;
    [SerializeField] private int maxEnemiesStage3 = 16;
    [SerializeField] private int maxEnemiesStage4 = 22;

    [Header("Stage Times (Seconds)")]
    [SerializeField] private float stage2Start = 30f;
    [SerializeField] private float stage3Start = 60f;
    [SerializeField] private float stage4Start = 120f;

    [Header("End Screens (Optional)")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject gameOverPanel;

    private float approachAngle;
    private float spawnTimer;
    private float difficultyTimer;
    private float elapsedTime;
    private float currentSpawnInterval;

    private int currentMaxEnemies;
    private int currentStage;
    private int bossesSpawned;
    private readonly System.Collections.Generic.List<EnemyHealth> wardens = new();
    public bool WardensCleared => bossesSpawned >= 3 && !wardens.Exists(b => b != null && b.RemainingHealth > 0);

    public int CurrentStage => Mathf.Max(1, currentStage);

    private void Start()
    {
        approachAngle = Random.Range(0f, Mathf.PI * 2f);
        spawnTimer = 0f;
        difficultyTimer = 0f;
        elapsedTime = 0f;

        currentSpawnInterval =
            Mathf.Max(0.1f, startingSpawnInterval);

        currentMaxEnemies =
            Mathf.Max(1, maxEnemiesStage1);

        currentStage = 1;
        EnemyMovement.WaveSpeed = 1f;
    }

    private void Update()
    {
        if (Time.timeScale <= 0f)
            return;

        if (winPanel != null &&
            winPanel.activeInHierarchy)
            return;

        if (gameOverPanel != null &&
            gameOverPanel.activeInHierarchy)
            return;

        elapsedTime += Time.deltaTime;
        spawnTimer += Time.deltaTime;
        difficultyTimer += Time.deltaTime;

        UpdateDifficultyStage();
        int minute = Mathf.FloorToInt(elapsedTime / 60f);
        int due = ArenaCheckpoint.Endless ? minute : Mathf.Min(3, minute);
        if (ArenaCheckpoint.Endless)
        {
            EnemyMovement.WaveSpeed = 1f + .08f * Mathf.Min(minute, 6);
            currentMaxEnemies = Mathf.Min(24, currentMaxEnemies + Mathf.Max(0, minute - 2));
        }
        while (bossesSpawned < due)
            SpawnEnemy(DemonKind.Warden, ++bossesSpawned);
        if (!ArenaCheckpoint.Endless && elapsedTime >= 180f) return;

        if (difficultyIncreaseEvery > 0f)
        {
            while (difficultyTimer >= difficultyIncreaseEvery)
            {
                difficultyTimer -= difficultyIncreaseEvery;
                IncreaseDifficulty();
            }
        }

        if (spawnTimer >= currentSpawnInterval)
        {
            spawnTimer = 0f;

            // No new enemies while the arena is crowded.
            if (EnemyMovement.ActiveCount < currentMaxEnemies)
            {
                var kind = elapsedTime >= 15f && Random.value < .23f ? DemonKind.Slinger : DemonKind.Basic;
                SpawnEnemy(kind, 0);
            }
        }
    }

    private void UpdateDifficultyStage()
    {
        int newStage;

        if (elapsedTime >= stage4Start)
        {
            newStage = 4;
            currentMaxEnemies = Mathf.Max(1, maxEnemiesStage4);
        }
        else if (elapsedTime >= stage3Start)
        {
            newStage = 3;
            currentMaxEnemies = Mathf.Max(1, maxEnemiesStage3);
        }
        else if (elapsedTime >= stage2Start)
        {
            newStage = 2;
            currentMaxEnemies = Mathf.Max(1, maxEnemiesStage2);
        }
        else
        {
            newStage = 1;
            currentMaxEnemies = Mathf.Max(1, maxEnemiesStage1);
        }

        if (newStage != currentStage)
        {
            currentStage = newStage;
            EnemyMovement.WaveSpeed = newStage >= 4 ? 1.2f : newStage >= 3 ? 1.1f : 1f;

            Debug.Log(
                $"Difficulty Stage {currentStage} reached. " +
                $"Maximum enemies: {currentMaxEnemies}"
            );
        }
    }

    private void SpawnEnemy(DemonKind kind, int minute)
    {
        if (enemyPrefab == null || player == null)
            return;

        approachAngle = Mathf.Repeat(approachAngle + 2.4f, Mathf.PI * 2f);
        float angle = approachAngle + Random.Range(-.22f, .22f);

        Vector2 randomDirection = new Vector2(
            Mathf.Cos(angle),
            Mathf.Sin(angle)
        );

        Vector2 spawnPosition =
            (Vector2)player.position +
            randomDirection * spawnDistance;

        var spawned = CreateEnemy(spawnPosition, kind, minute);
        if (ArenaCheckpoint.Endless && kind != DemonKind.Warden)
            spawned.ApplyEndlessHealth(Mathf.FloorToInt(elapsedTime / 60f));
        if (kind == DemonKind.Warden) ArenaAudio.Play(Cue.Warden);
    }

    private EnemyHealth CreateEnemy(Vector2 position, DemonKind kind, int minute)
    {
        var enemy = Instantiate(enemyPrefab, position, Quaternion.identity).GetComponent<EnemyHealth>();
        enemy.Configure(kind, minute);

        if (kind == DemonKind.Warden && !ArenaCheckpoint.Endless) wardens.Add(enemy);
        return enemy;
    }

    private void IncreaseDifficulty()
    {
        currentSpawnInterval -= spawnIntervalReduction;

        currentSpawnInterval = Mathf.Max(
            currentSpawnInterval,
            Mathf.Max(0.1f, minimumSpawnInterval)
        );

        Debug.Log(
            $"Spawn interval: {currentSpawnInterval:F1}s"
        );
    }

    public void Capture(ArenaCheckpoint data)
    {
        data.bossesSpawned = bossesSpawned;
        data.flasks = System.Array.ConvertAll(FindObjectsByType<HealthPickup>(FindObjectsSortMode.None),
            flask => (Vector2)flask.transform.position);
        data.spawnTimer = spawnTimer;
        data.difficultyTimer = difficultyTimer;
        data.interval = currentSpawnInterval;
        var active = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);
        data.enemies = System.Array.ConvertAll(active, enemy =>
            new ArenaCheckpoint.EnemyState {position = enemy.transform.position, health = enemy.RemainingHealth, kind = enemy.Kind, bossMinute = enemy.BossMinute, endlessBonus = enemy.EndlessBonus, shotDelay = enemy.Slinger != null ? enemy.Slinger.ShotDelay : 0f});
        data.enemies = System.Array.FindAll(data.enemies, enemy => enemy.health > 0);
        data.gems = System.Array.ConvertAll(FindObjectsByType<XPGem>(FindObjectsSortMode.None),
            gem => (Vector2)gem.transform.position);
    }

    public void Restore(ArenaCheckpoint data)
    {
        elapsedTime = data.seconds;
        bossesSpawned = data.ranks.Length == 6 ? Mathf.Min(2, Mathf.FloorToInt(data.seconds / 60f)) : data.bossesSpawned;
        spawnTimer = data.spawnTimer;
        difficultyTimer = data.difficultyTimer;
        currentSpawnInterval = data.interval;
        UpdateDifficultyStage();
        // The scene contains a starter demon. A continued run owns its entire population.
        foreach (var starter in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {
            starter.gameObject.SetActive(false);
            Destroy(starter.gameObject);
        }
        foreach (var starter in FindObjectsByType<XPGem>(FindObjectsSortMode.None))
        {
            starter.gameObject.SetActive(false);
            Destroy(starter.gameObject);
        }
        foreach (var enemy in data.enemies)
        {
            var restored = CreateEnemy(enemy.position, enemy.kind, enemy.bossMinute);
            if (enemy.endlessBonus > 0) restored.ApplyEndlessHealth(enemy.endlessBonus);
            restored.RestoreHealth(enemy.health);
            if (restored.Slinger != null) restored.Slinger.ShotDelay = enemy.shotDelay;
        }
        var gemPrefab = enemyPrefab.GetComponent<EnemyHealth>().GemPrefab;
        if (data.flasks != null)
            foreach (var position in data.flasks) HealthPickup.Drop(position);
        foreach (var position in data.gems)
            Instantiate(gemPrefab, position, Quaternion.identity);
    }

}
