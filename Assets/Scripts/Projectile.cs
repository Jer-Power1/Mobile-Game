
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 12f;
    [SerializeField] private float lifetime = 3f;

    [Header("Visual Rotation")]
    [SerializeField] private float rotationOffset = 0f;

    private Vector2 direction = Vector2.right;
    private int damage;
    private bool isSetup;

    private readonly System.Collections.Generic.List<RaycastHit2D> contacts = new(12);
    private ContactFilter2D hitFilter;
    private float hitRadius;
    public float Speed => speed;

    private void Awake()
    {
        var circle = GetComponent<CircleCollider2D>();
        hitRadius = circle.radius * Mathf.Abs(transform.lossyScale.x);
        hitFilter.useTriggers = true;
        hitFilter.SetLayerMask(Physics2D.GetLayerCollisionMask(gameObject.layer));
    }

    private float remainingLifetime;
    private UnityEngine.Pool.IObjectPool<Projectile> pool;

    public void Setup(Vector2 newDirection, int newDamage, UnityEngine.Pool.IObjectPool<Projectile> owner = null)
    {
        if (newDirection.sqrMagnitude < 0.0001f)
        {
            newDirection = Vector2.right;
        }

        direction = newDirection.normalized;
        damage = newDamage;
        pool = owner;
        remainingLifetime = lifetime;
        isSetup = true;

        // The blue lightning sprite points right by default.
        // Rotate its tip towards the firing direction.
        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(
            0f,
            0f,
            angle + rotationOffset
        );
    }

    private void Retire()
    {
        if (!isSetup) return;
        isSetup = false;
        if (pool != null) pool.Release(this);
        else Destroy(gameObject);
    }

    private void Update()
    {
        if (!isSetup)
            return;

        float step = Mathf.Min(Time.deltaTime, remainingLifetime);
        if (step <= 0f) return;
        float distance = speed * step;
        Vector2 origin = transform.position;
        Physics2D.CircleCast(origin, hitRadius, direction, hitFilter, contacts, distance);
        foreach (var contact in contacts)
        {
            if (TryHit(contact.collider)) return;
        }

        transform.position = origin + direction * distance;
        remainingLifetime -= step;
        if (remainingLifetime <= 0f) Retire();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isSetup) TryHit(other);
    }

    private bool TryHit(Collider2D other)
    {
        if (!other.gameObject.activeInHierarchy) return false;
        if (other.TryGetComponent<HostileShot>(out var shot)) shot.Break();
        else if (other.TryGetComponent<EnemyHealth>(out var enemy) && enemy.RemainingHealth > 0)
            enemy.TakeDamage(damage);
        else return false;
        Retire();
        return true;
    }
}
