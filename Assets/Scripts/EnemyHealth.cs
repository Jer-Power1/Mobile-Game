
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 3;

    [Header("XP Drop")]
    [SerializeField] private GameObject xpGemPrefab;

    private int currentHealth;
    private bool isDead;
    public DemonKind Kind { get; private set; }
    public int BossMinute { get; private set; }
    public DemonSlinger Slinger { get; private set; }
    private static Material goldPalette, redPalette;

    public void Configure(DemonKind kind, int minute)
    {
        Kind = kind;
        if (kind == DemonKind.Basic) return;
        bool boss = kind == DemonKind.Warden;
        BossMinute = boss ? minute : 0;
        maxHealth = boss ? 18 + 8 * minute : 2;
        currentHealth = maxHealth;
        transform.localScale *= boss ? 1.85f : .72f;
        GetComponent<EnemyMovement>().Configure(boss ? .54f : .88f, boss ? .65f : 4.2f);
        if (!boss) Slinger = gameObject.AddComponent<DemonSlinger>();
        ref Material palette = ref (boss ? ref redPalette : ref goldPalette);
        if (palette == null)
        {
            palette = new Material(Resources.Load<Shader>("DemonPalette"));
            palette.color = boss ? new Color(1f,.12f,.09f) : new Color(1f,.84f,.12f);
        }
        foreach (var renderer in GetComponentsInChildren<SpriteRenderer>())
            renderer.sharedMaterial = palette;
    }

    private void OnEnable()
    {
        currentHealth = maxHealth;
        isDead = false;
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
            return;

        currentHealth -= damage;
        if (currentHealth > 0) ArenaAudio.Play(Cue.Hit);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        bool boss = Kind == DemonKind.Warden;
        ArenaAudio.Play(boss ? Cue.Boss : Cue.Death);
        if (boss || Random.value < .10f)
            HealthPickup.Drop((Vector2)transform.position + Vector2.right * .35f);
        if (Kind == DemonKind.Warden) FindAnyObjectByType<PlayerXP>()?.GrantBossLevel();

        if (xpGemPrefab != null)
        {
            Instantiate(
                xpGemPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        Destroy(gameObject);
    }
    public int RemainingHealth => currentHealth;
    public GameObject GemPrefab => xpGemPrefab;
    public void RestoreHealth(int hp) => currentHealth = Mathf.Clamp(hp, 1, maxHealth);
}
