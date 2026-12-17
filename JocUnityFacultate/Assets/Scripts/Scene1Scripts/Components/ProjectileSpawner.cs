using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ProjectileSpawner : MonoBehaviour
{
    readonly Dictionary<ProjectileData, IObjectPool<Projectile>> _projectilePools = new();

    static ProjectileSpawner current;

    public static ProjectileSpawner Current
    {
        get
        {
            if (current == null)
                current = FindAnyObjectByType<ProjectileSpawner>();
            return current;
        }
    }

    public void ShootProjectile(ProjectileData data, Vector3 pos, Vector3 dir, float? damageOverride = null) {
        if( !_projectilePools.TryGetValue(data, out var pool))
        {
            pool = new ObjectPool<Projectile>(
                createFunc: () => Instantiate(data.prefab),
                actionOnGet: p => p.gameObject.SetActive(true),
                actionOnRelease: p => p.gameObject.SetActive(false),
                actionOnDestroy: p => Destroy(p.gameObject),
                defaultCapacity: 20, maxSize: 100
                );

            _projectilePools[data] = pool;
        }

        pool.Get().InitProjectile(data, pool, pos, dir, damageOverride);
    }
}
