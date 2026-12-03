
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float stoppingDistance = 0.65f;

    [Header("Enemy Separation")]
    [SerializeField] private float separationRadius = 1.5f;
    [SerializeField] private float separationStrength = 1.5f;

    public void Configure(float speedFactor, float standOff, DemonKind variant)
    {
        kind = variant;
        moveSpeed *= speedFactor;
        stoppingDistance = standOff;
    }
    private DemonKind kind;
    private float attackCycle;
    public static float WaveSpeed { get; set; } = 1f;
    private Transform player;
    private Rigidbody2D rb;
    public Vector2 Velocity => rb.linearVelocity;

    private static readonly List<EnemyMovement> activeEnemies =
        new List<EnemyMovement>();

    private static int nextEnemyOrder;
    private int enemyOrder;
    private Vector2 sampledPosition;
    private static double sampleTime = double.NaN;

    private static void SamplePositions()
    {
        double fixedTime = Time.fixedTimeAsDouble;
        if (sampleTime == fixedTime) return;
        foreach (var enemy in activeEnemies) enemy.sampledPosition = enemy.rb.position;
        sampleTime = fixedTime;
    }

    public static EnemyMovement NearestTo(Vector2 position, float range)
    {
        EnemyMovement nearest = null;
        float limit = range * range;
        foreach (var enemy in activeEnemies)
        {
            float distance = ((Vector2)enemy.transform.position - position).sqrMagnitude;
            if (distance >= limit) continue;
            nearest = enemy;
            limit = distance;
        }
        return nearest;
    }

    public static int ActiveCount => activeEnemies.Count;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetEnemyList()
    {
        activeEnemies.Clear();
        sampleTime = double.NaN;
        nextEnemyOrder = 0;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation =
            RigidbodyInterpolation2D.Interpolate;
    }

    private void OnEnable()
    {
        if (!activeEnemies.Contains(this))
        {
            enemyOrder = nextEnemyOrder++;
            attackCycle = Mathf.Repeat(enemyOrder * 2.37f, 6f);
            activeEnemies.Add(this);
            sampleTime = double.NaN;
        }
    }

    private void OnDisable()
    {
        activeEnemies.Remove(this);
        sampleTime = double.NaN;
    }

    private void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private void FixedUpdate()
    {
        if (player == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 toPlayer =
            (Vector2)player.position - rb.position;

        float distanceToPlayer = toPlayer.magnitude;

        Vector2 chaseDirection = Vector2.zero;

        if (distanceToPlayer > stoppingDistance)
        {
            chaseDirection = toPlayer / distanceToPlayer;
        }

        attackCycle = Mathf.Repeat(attackCycle + Time.fixedDeltaTime, 6f);
        Vector2 inward = toPlayer / Mathf.Max(.01f, distanceToPlayer);
        Vector2 tangent = new Vector2(-inward.y, inward.x) * ((enemyOrder % 2 == 0) ? 1f : -1f);
        if (kind == DemonKind.Slinger)
            chaseDirection = inward * Mathf.Clamp(distanceToPlayer - stoppingDistance, -1f, 1f)
                           + tangent * .55f;
        else if (kind == DemonKind.Basic && activeEnemies.Count >= 4 && attackCycle < 3.7f)
            chaseDirection = inward * Mathf.Clamp(distanceToPlayer - 2.8f, -1f, 1f)
                           + tangent * .9f;

        Vector2 separationDirection =
            CalculateSeparation();

        Vector2 finalDirection =
            chaseDirection +
            separationDirection * separationStrength;

        finalDirection =
            Vector2.ClampMagnitude(finalDirection, 1f);

        rb.linearVelocity =
            finalDirection * moveSpeed * WaveSpeed;
    }

    private Vector2 CalculateSeparation()
    {
        SamplePositions();
        Vector2 separation = Vector2.zero;

        float radius =
            Mathf.Max(0.01f, separationRadius);

        float radiusSquared = radius * radius;

        for (int i = 0; i < activeEnemies.Count; i++)
        {
            EnemyMovement other = activeEnemies[i];

            if (ReferenceEquals(other, this))
                continue;

            Vector2 away =
                sampledPosition - other.sampledPosition;

            float distanceSquared =
                away.sqrMagnitude;

            if (distanceSquared >= radiusSquared)
                continue;

            // If two enemies overlap exactly,
            // push them in opposite directions.
            if (distanceSquared < 0.0001f)
            {
                away =
                    enemyOrder < other.enemyOrder
                        ? Vector2.right
                        : Vector2.left;
            }

            float distance = away.magnitude;

            float weight =
                1f - Mathf.Clamp01(distance / radius);

            separation += away * (weight / distance);
        }

        return Vector2.ClampMagnitude(separation, 1f);
    }
}
