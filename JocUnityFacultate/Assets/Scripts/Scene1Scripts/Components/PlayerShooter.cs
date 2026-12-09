using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private ProjectileSpawner spawner;
    [SerializeField] ProjectileData projectile;
    [SerializeField] Transform firePoint;
    [SerializeField] float fireRate = 5f;
    [SerializeField] float maxConeAngle = 90f;

    InputAction attackAction;
    float nextFireTime;
    [SerializeField] float gizmoLength = 5f;

    private void Start()
    {
        attackAction = InputSystem.actions.FindAction("Attack");
    }

    private void Update()
    {
        if(attackAction.IsPressed() && Time.time >= nextFireTime)
        { 

            //targetul este chiar punctul din 3D world unde a pointat mouseul, directia este vectorul de la firepoint la target
            Vector3 target = GetMouseWorldPosition();
            Vector3 dir = (target - firePoint.position);
            dir.y = 0f;

            if (dir.sqrMagnitude < 0.001f) return;

            dir.Normalize();

            //calcuma unghiul dintre directia caracterului si unde vrea playerul sa traga
            float angle = Vector3.Angle(transform.forward, dir);
            if (angle < maxConeAngle)
            {
                nextFireTime = Time.time + 1f / fireRate;
                spawner.ShootProjectile(projectile, firePoint.position, dir);
            }
        }
    }


    Vector3 GetMouseWorldPosition()
    {
        //luam pozitia de pe ecran al mouseului
        Vector2 mouseScreen = Mouse.current.position.ReadValue();

        //tragem ray de la camera spre punct
        Ray ray = Camera.main.ScreenPointToRay( mouseScreen );

        //facem un plan paralel cu podeaua pt fire point ca sa aibe traiectorie paralela cu groundul si proiectia din camera sa fie doar pana la acesta
        Plane plane = new Plane(Vector3.up, firePoint.position);

        //daca avem raza de la camera la plan atunci calculam exact punctul in 3D world
        if(plane.Raycast(ray, out float distance)){
            return ray.GetPoint(distance);
        }

        //fail net
        return firePoint.position + transform.forward;
    }


    private void OnDrawGizmos()
    {
        if (firePoint == null) return;

        Vector3 origin = firePoint.position;
        Vector3 forward = transform.forward;

        // marginile conului: "înainte" rotit cu ±maxAngle în jurul axei Y
        Vector3 left = Quaternion.AngleAxis(-maxConeAngle, Vector3.up) * forward;
        Vector3 right = Quaternion.AngleAxis(maxConeAngle, Vector3.up) * forward;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(origin, origin + left * gizmoLength);
        Gizmos.DrawLine(origin, origin + right * gizmoLength);

        Gizmos.color = Color.green;
        Gizmos.DrawLine(origin, origin + forward * gizmoLength);
    }

}
