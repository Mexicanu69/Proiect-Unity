using UnityEngine;
using UnityEngine.Pool;

public class Projectile : MonoBehaviour
{
    ProjectileData projectileData;

    IObjectPool<Projectile> projectilePool;
    float timer;
    Rigidbody rb;

    private void Awake() => rb = GetComponent<Rigidbody>();

    public void InitProjectile(ProjectileData d, IObjectPool<Projectile> p, Vector3 pos, Vector3 dir)
    {
        projectileData = d;
        projectilePool = p;
        transform.SetPositionAndRotation(pos, Quaternion.LookRotation(dir));
        rb.linearVelocity = dir * projectileData.speed;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= projectileData.lifetime)
        {
            projectilePool.Release(this);
        }
    }

    private void OnEnable()
    {
        timer = 0f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent<IDamageable>(out var damageable))
            damageable.TakeDamage(projectileData.damage);

        projectilePool.Release(this);
    }
}
