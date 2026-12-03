using UnityEngine;

public class AutoAttack : MonoBehaviour
{
    [Header("Weapon")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private int baseDamage = 1;
    [SerializeField] private float baseAttackInterval = 1f;
    [SerializeField] private float attackRange = 8f;

    private UnityEngine.Pool.ObjectPool<Projectile> boltPool;
    private PlayerStats stats;
    private float timer;

    // Magic Bolt starts as the player's first weapon at Level 1
    private int weaponLevel = 1;

    public int Level => weaponLevel;

    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
        boltPool = new UnityEngine.Pool.ObjectPool<Projectile>(
            () => Instantiate(projectilePrefab).GetComponent<Projectile>(),
            actionOnRelease: bolt => bolt.gameObject.SetActive(false),
            actionOnDestroy: bolt => Destroy(bolt.gameObject), maxSize: 32);
    }

    private void Update()
    {
        timer += Time.deltaTime;

        float currentInterval =
            baseAttackInterval / (stats.AttackSpeedMultiplier * (1f + .12f * (weaponLevel - 1)));

        if (timer >= currentInterval)
        {
            Attack();
            timer = 0f;
        }
    }

    public void UpgradeWeapon()
    {
        if (weaponLevel >= 8)
            return;

        weaponLevel++;

        Debug.Log($"Magic Bolt upgraded to Level {weaponLevel}");
    }

    private void Attack()
    {
        var target = EnemyMovement.NearestTo(transform.position, attackRange);

        if (target == null)
            return;

        Projectile bolt = boltPool.Get();
        Vector2 offset = target.transform.position - transform.position;
        float leadTime = Mathf.Min(.45f, offset.magnitude / bolt.Speed);
        Vector2 direction = (offset + target.Velocity * leadTime).normalized;
        ArenaAudio.Play(Cue.Bolt);
        bolt.transform.SetPositionAndRotation(transform.position, Quaternion.identity);
        bolt.gameObject.SetActive(true);

        // Magic Bolt gains +1 base damage every other weapon level
        int weaponDamage =
            baseDamage + (weaponLevel - 1) / 2;

        // Might passive affects Magic Bolt damage
        int finalDamage = Mathf.Max(
            1,
            Mathf.RoundToInt(
                weaponDamage * stats.DamageMultiplier
            )
        );

        bolt.Setup(direction, finalDamage, boltPool);
    }
}
