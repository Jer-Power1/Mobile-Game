using UnityEngine;

public class XPGem : MonoBehaviour
{
    [SerializeField] private int xpValue = 1;

    private float speed;
    private void Update()
    {
        var player = PlayerXP.Collector;
        if (player == null || Time.timeScale <= 0f) return;
        Vector2 offset = player.transform.position - transform.position;
        if (speed == 0f && offset.sqrMagnitude > player.GrabRadius * player.GrabRadius) return;
        speed = Mathf.Min(14f, Mathf.Max(3f, speed) + 24f * Time.deltaTime);
        transform.position = Vector2.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
        if (Vector2.Distance(transform.position, player.transform.position) < .16f) Collect(player);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerXP playerXP = other.GetComponent<PlayerXP>();

        if (playerXP == null)
            return;

        Collect(playerXP);
    }

    private void Collect(PlayerXP playerXP)
    {
        if (!gameObject.activeSelf || Time.timeScale <= 0f) return;
        gameObject.SetActive(false);
        playerXP.AddXP(xpValue);
        ArenaAudio.Play(Cue.Gem);
        Destroy(gameObject);
    }
}