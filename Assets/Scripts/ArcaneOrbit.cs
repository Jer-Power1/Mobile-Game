using System.Collections.Generic;
using UnityEngine;

public class ArcaneOrbit : MonoBehaviour
{
    [SerializeField] private GameObject orbitProjectilePrefab;
    [SerializeField] private float bladeSpinSpeed = 360f;
    [SerializeField] private float orbitRadius = 2f;
    [SerializeField] private float rotationSpeed = 120f;
    [SerializeField] private int baseDamage = 1;
    private readonly List<OrbitProjectile> blades = new();
    private PlayerStats playerStats;
    private float angle;
    public int Level { get; private set; }
    public bool Unlocked => Level > 0;
    private void Awake() => playerStats = GetComponent<PlayerStats>();

    private void Update()
    {
        if (!Unlocked) return;
        angle = Mathf.Repeat(angle + rotationSpeed * Time.deltaTime, 360f);
        PositionBlades();
    }

    private void PositionBlades()
    {
        for (int i = 0; i < blades.Count; i++)
        {
            float radians = (angle + i * 360f / blades.Count) * Mathf.Deg2Rad;
            var blade = blades[i].transform;
            blade.position = (Vector2)transform.position + new Vector2(Mathf.Cos(radians),Mathf.Sin(radians)) * orbitRadius;
            blade.Rotate(0, 0, bladeSpinSpeed * Time.deltaTime);
        }
    }

    public void UpgradeWeapon()
    {
        if (Level >= 8) return;
        Level++;
        if (blades.Count < 6)
        {
            var blade = Instantiate(orbitProjectilePrefab,transform.position,Quaternion.identity);
            blades.Add(blade.GetComponent<OrbitProjectile>());
            PositionBlades();
        }
        UpdateDamage();
    }

    public void UpdateDamage()
    {
        int damage = Mathf.Max(1, Mathf.RoundToInt((baseDamage + Mathf.Max(0, Level - 6)) * playerStats.DamageMultiplier));
        foreach (var blade in blades) blade.SetDamage(damage);
    }
}
