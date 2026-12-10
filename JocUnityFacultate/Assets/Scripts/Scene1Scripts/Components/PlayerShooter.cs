using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private ProjectileSpawner spawner;
    [SerializeField] ProjectileData projectile;
    [SerializeField] Transform firePoint;
    [SerializeField] float fireRate = 5f;

    InputAction attackAction;
    float nextFireTime;

    private void Start()
    {
        attackAction = InputSystem.actions.FindAction("Attack");
    }

    private void Update()
    {
        if (attackAction != null && attackAction.IsPressed() && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + 1f / fireRate;
            spawner.ShootProjectile(projectile, firePoint.position, firePoint.forward);
        }
    }

}
