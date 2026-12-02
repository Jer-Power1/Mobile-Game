
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 8f;
    [SerializeField] private float lifetime = 3f;

    [Header("Visual Rotation")]
    [SerializeField] private float rotationOffset = 0f;

    private Vector2 direction = Vector2.right;
    private int damage;
    private bool isSetup;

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

        remainingLifetime -= Time.deltaTime;
        if (remainingLifetime <= 0f)
        {
            Retire();
            return;
        }

        // Move in WORLD space, so rotating the sprite
        // does not change the movement direction.
        transform.Translate(
            (Vector3)(direction * speed * Time.deltaTime),
            Space.World
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isSetup && other.TryGetComponent<HostileShot>(out var shot)) { shot.Break(); Retire(); return; }
        EnemyHealth enemy =
            other.GetComponent<EnemyHealth>();

        if (!isSetup || enemy == null)
            return;

        enemy.TakeDamage(damage);
        Retire();
    }
}
