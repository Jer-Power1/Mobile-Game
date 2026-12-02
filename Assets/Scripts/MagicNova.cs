using UnityEngine;

public class MagicNova : MonoBehaviour
{
    [Header("Weapon Stats")]
    [Header("Visual")]
    [SerializeField] private GameObject novaEffectPrefab;
    [SerializeField] private float baseCooldown = 3f;
    [SerializeField] private float baseRadius = 3f;
    [SerializeField] private int baseDamage = 2;

    private PlayerStats playerStats;

    private readonly System.Collections.Generic.List<Collider2D> hits = new(32);
    private ContactFilter2D spellFilter;
    private float timer;
    private bool unlocked = false;
    private int weaponLevel = 0;

    public int Level => weaponLevel;
    public bool Unlocked => unlocked;

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
        spellFilter = ContactFilter2D.NoFilter();
        spellFilter.SetLayerMask(Physics2D.DefaultRaycastLayers);
        spellFilter.useTriggers = Physics2D.queriesHitTriggers;
    }

    private void Update()
    {
        Mana = Mathf.Min(100f, Mana + Time.deltaTime * (8f + 1.2f * PulseRank));
        if (!unlocked)
            return;

        timer += Time.deltaTime;

        float cooldown =
            baseCooldown / playerStats.AttackSpeedMultiplier;

        if (timer >= cooldown)
        {
            FireLance();
            timer = 0f;
        }
    }

    public void UpgradeWeapon()
    {
        if (weaponLevel >= 8)
            return;

        weaponLevel++;

        if (!unlocked)
        {
            unlocked = true;
            timer = baseCooldown;
        }
    }

    public int PulseRank { get; private set; }
    public void UpgradePulse() => PulseRank = Mathf.Min(PulseRank + 1, 5);
    public float Mana { get; private set; } = 100f;
    public void RestoreMana(float mana) => Mana = Mathf.Clamp(mana, 0f, 100f);
    public void CastPulse()
    {
        if (Time.timeScale <= 0f || Mana < 100f) return;
        Mana = 0f;
        ArenaAudio.Play(Cue.Pulse);
        FireNova(baseRadius + .35f * PulseRank, Mathf.RoundToInt((4 + PulseRank) * playerStats.DamageMultiplier));
        GameSettings.Vibrate();
    }

    private void FireNova(float radius, int damage)
    {
        GameObject effect = Instantiate(novaEffectPrefab, transform.position, Quaternion.identity);

        effect.GetComponent<NovaEffect>().Setup(new Vector2(radius * 2f, radius * 2f), new Color(.2f,.9f,1f));
        Physics2D.OverlapCircle(transform.position, radius, spellFilter, hits);

        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent<HostileShot>(out var shot)) { shot.Break(); continue; }
            if (!hit.CompareTag("Enemy"))
                continue;

            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }

        Debug.Log(
            $"Pulse cast - Damage: {damage}, Radius: {radius}"
        );
    }

    private float lastSide = 1f;
    private void FireLance()
    {
        ArenaAudio.Play(Cue.Lance);
        var closest = EnemyMovement.NearestTo(transform.position, 12f);
        if (closest != null) lastSide = closest.transform.position.x < transform.position.x ? -1f : 1f;
        float length = 4f + .35f * (weaponLevel - 1);
        Vector2 centre = (Vector2)transform.position + Vector2.right * (lastSide * length * .5f);
        var size = new Vector2(length, 1.2f + .12f * weaponLevel);
        var effect = Instantiate(novaEffectPrefab, centre, Quaternion.identity);
        effect.GetComponent<NovaEffect>().Setup(size, new Color(.95f,.25f,1f));
        Physics2D.OverlapBox(centre, size, 0f, spellFilter, hits);
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<HostileShot>(out var shot)) shot.Break();
            else if (hit.TryGetComponent<EnemyHealth>(out var enemy)) enemy.TakeDamage(GetCurrentDamage());
        }
    }

    private int GetCurrentDamage()
    {
        float weaponDamage =
            baseDamage + (weaponLevel - 1);

        return Mathf.Max(
            1,
            Mathf.RoundToInt(
                weaponDamage * playerStats.DamageMultiplier
            )
        );
    }

    private float GetCurrentRadius()
    {
        return baseRadius + .35f * PulseRank;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(
            transform.position,
            GetCurrentRadius()
        );
    }
}