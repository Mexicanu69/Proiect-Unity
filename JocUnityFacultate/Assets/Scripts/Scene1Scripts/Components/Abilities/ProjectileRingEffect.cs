using System;
using UnityEngine;
using UnityEngine.AI;

[Serializable]
public class ProjectileRingEffect : Effect<Transform>
{
    public ProjectileData projectile;
    [Min(1)] public int count = 12;
    [Min(0)] public float spawnRadius = 3.5f;
    [Min(0)] public float spawnHeight = 3f;
    [Min(0)] public float groundSearchDistance = 20f;
    public bool randomStartAngle = true;

    protected override void ApplyTo(GameObject caster, Transform target, GameObject targetObject)
    {
        ProjectileSpawner spawner = ProjectileSpawner.Current;

        if (projectile == null || spawner == null)
        {
            Complete(targetObject);
            return;
        }

        Vector3 origin = target.position;

        if (NavMesh.SamplePosition(target.position, out NavMeshHit ground, groundSearchDistance, NavMesh.AllAreas))
            origin = ground.position;

        origin.y += spawnHeight;

        float damage = projectile.damage * EnemyCreation.DamageMultiplierOf(caster);
        float startAngle = randomStartAngle ? UnityEngine.Random.Range(0f, 360f) : 0f;
        float step = 360f / count;

        for (int i = 0; i < count; i++)
        {
            Vector3 direction = Quaternion.Euler(0f, startAngle + step * i, 0f) * Vector3.forward;
            spawner.ShootProjectile(projectile, origin + direction * spawnRadius, direction, damage);
        }

        Complete(targetObject);
    }
}
