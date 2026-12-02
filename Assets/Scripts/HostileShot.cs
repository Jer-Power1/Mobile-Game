using UnityEngine;

public sealed class HostileShot : MonoBehaviour
{
    private static Sprite sprite;
    private bool spent;

    public static void Fire(Vector2 position, Vector2 direction)
    {
        ArenaAudio.Play(Cue.Shard);
        if (sprite == null) sprite = Resources.Load<Sprite>("EmberShard");
        var shot = new GameObject("Ember shard");
        shot.transform.SetPositionAndRotation(position, Quaternion.Euler(0, 0,
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg));
        var art = shot.AddComponent<SpriteRenderer>();
        art.sprite = sprite;
        art.sortingOrder = 8;
        var hit = shot.AddComponent<CircleCollider2D>();
        hit.radius = .17f;
        hit.isTrigger = true;
        var body = shot.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.linearVelocity = direction * 3.2f;
        shot.AddComponent<HostileShot>();
        Destroy(shot, 3.2f);
    }

    public void Break(bool intercepted = true)
    {
        if (spent) return;
        spent = true;
        if (intercepted) ArenaAudio.Play(Cue.Break);
        gameObject.SetActive(false);
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (spent || !other.TryGetComponent<PlayerHealth>(out var player)) return;
        player.TakeDamage(6);
        Break(false);
    }
}
