using UnityEngine;

public sealed class HealthPickup : MonoBehaviour
{
    private const int HealAmount = 20;
    private static Sprite flask;

    public static void Drop(Vector2 position)
    {
        if (flask == null) flask = Resources.Load<Sprite>("HealthFlask");
        var item = new GameObject("Healing flask");
        item.transform.position = position;
        var art = item.AddComponent<SpriteRenderer>();
        art.sprite = flask;
        art.sortingOrder = 5;
        var trigger = item.AddComponent<CircleCollider2D>();
        trigger.radius = .34f;
        trigger.isTrigger = true;
        item.AddComponent<HealthPickup>();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!gameObject.activeSelf || !other.TryGetComponent<PlayerHealth>(out var player) ||
            player.IsDead || player.CurrentHealth >= player.MaxHealth) return;
        player.Heal(HealAmount);
        ArenaAudio.Play(Cue.Heal);
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
