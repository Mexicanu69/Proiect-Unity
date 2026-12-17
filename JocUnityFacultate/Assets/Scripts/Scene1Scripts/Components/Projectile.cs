using UnityEngine;
using UnityEngine.Pool;

public class Projectile : MonoBehaviour
{
    ProjectileData projectileData;

    IObjectPool<Projectile> projectilePool;
    float timer;
    Rigidbody rb;

    bool released;
    float damage;

    private void Awake() => rb = GetComponent<Rigidbody>();

    public void InitProjectile(ProjectileData d, IObjectPool<Projectile> p, Vector3 pos, Vector3 dir, float? damageOverride = null)
    {
        projectileData = d;
        projectilePool = p;
        damage = damageOverride ?? d.damage;
        released = false;
        transform.SetPositionAndRotation(pos, Quaternion.LookRotation(dir));
        rb.linearVelocity = dir * projectileData.speed;
    }

    private void Update()
    {
        if (released || projectileData == null) return;

        timer += Time.deltaTime;
        if (timer >= projectileData.lifetime)
        {
            ReturnToPool();
        }
    }
    void ReturnToPool()
    {
        if (released) return;                
        released = true;
        projectilePool.Release(this);
    }

    private void OnEnable()
    {
        timer = 0f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (released || projectileData == null) return;

        if (other.TryGetComponent<IDamageable>(out var damageable))
            damageable.TakeDamage(damage);

        ReturnToPool();
    }
}
