using UnityEngine;

// A shared material preserves animated sprite silhouettes without cloning a material per hit.
public sealed class DamageFlash : MonoBehaviour
{
    private const float Duration = .105f;
    private static Material hitMaterial;
    private SpriteRenderer sprite;
    private Material original;
    private float expires;
    private bool removeAfterFlash;

    private void Awake()
    {
        sprite = GetComponentInChildren<SpriteRenderer>();
        enabled = false;
    }

    public void Show(bool removeWhenFinished = false)
    {
        if (sprite == null)
        {
            if (removeWhenFinished) Destroy(gameObject);
            return;
        }

        if (hitMaterial == null)
            hitMaterial = new Material(Resources.Load<Shader>("ImpactRed"));
        if (!enabled) original = sprite.sharedMaterial;
        sprite.sharedMaterial = hitMaterial;
        expires = Time.unscaledTime + Duration;
        removeAfterFlash = removeWhenFinished;
        enabled = true;
    }

    private void LateUpdate()
    {
        if (Time.unscaledTime < expires) return;
        enabled = false;
        if (removeAfterFlash) Destroy(gameObject);
    }

    private void OnDisable()
    {
        if (original != null && sprite != null)
            sprite.sharedMaterial = original;
    }
}
