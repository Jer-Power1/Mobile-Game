using UnityEngine;

public enum DemonKind { Basic, Slinger, Warden }

public sealed class DemonSlinger : MonoBehaviour
{
    private Transform player;
    public float ShotDelay { get; set; } = 1.8f;

    private void Start() => player = GameObject.FindGameObjectWithTag("Player")?.transform;

    private void Update()
    {
        if (player == null || Time.timeScale <= 0f) return;
        ShotDelay = Mathf.Max(0f, ShotDelay - Time.deltaTime);
        Vector2 offset = player.position - transform.position;
        if (ShotDelay > 0f || offset.sqrMagnitude > 64f) return;
        HostileShot.Fire(transform.position, offset.normalized);
        ShotDelay = 2.8f;
    }
}
