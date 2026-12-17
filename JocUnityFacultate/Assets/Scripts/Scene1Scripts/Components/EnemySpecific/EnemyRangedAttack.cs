using UnityEngine;

public class EnemyRangedAttack : EnemyAutoAttack
{
    [SerializeField] private ProjectileData projectile;
    [SerializeField] private Transform firePoint;
    [SerializeField] private ProjectileSpawner spawner;
    [SerializeField, Range(0f, 1f)] private float leadFactor = 0f;

    private static bool missingSpawnerLogged;
    private static bool missingProjectileLogged;

    protected override bool PerformAttack(Health targetHealth)
    {
        if (projectile == null)
        {
            if (!missingProjectileLogged)
            {
                Debug.LogWarning($"{name} are EnemyRangedAttack fara ProjectileData si nu va trage", this);
                missingProjectileLogged = true;
            }
            return false;
        }

        ProjectileSpawner activeSpawner = ResolveSpawner();

        if (activeSpawner == null)
            return false;

        Vector3 origin = firePoint != null ? firePoint.position : transform.position;
        Vector3 direction = GetAimPoint(targetHealth, origin) - origin;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.0001f)
            return false;

        activeSpawner.ShootProjectile(projectile, origin, direction.normalized, Damage);
        return true;
    }

    private Vector3 GetAimPoint(Health targetHealth, Vector3 origin)
    {
        Vector3 point = targetHealth.transform.position;

        if (leadFactor <= 0f || projectile.speed <= 0f)
            return point;

        if (!targetHealth.TryGetComponent(out Rigidbody targetBody))
            return point;

        Vector3 velocity = targetBody.linearVelocity;
        velocity.y = 0f;

        float travelTime = Vector3.Distance(origin, point) / projectile.speed;
        return point + velocity * travelTime * leadFactor;
    }

    private ProjectileSpawner ResolveSpawner()
    {
        if (spawner != null)
            return spawner;

        ProjectileSpawner sceneSpawner = ProjectileSpawner.Current;

        if (sceneSpawner == null && !missingSpawnerLogged)
        {
            Debug.LogError($"{name} nu gaseste niciun ProjectileSpawner in scena", this);
            missingSpawnerLogged = true;
        }

        return sceneSpawner;
    }
}
