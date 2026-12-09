using UnityEngine;

public class PlayerAimAtMouse : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float rotationSpeed = -2f; // 0 pentru rotație instantă
    [SerializeField] private LayerMask groundLayer;      // Opțional, dacă vrei Raycast pe un Layer

    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (mainCamera == null) return;

        RotateTowardsMousePlane();
    }

    private void RotateTowardsMousePlane()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        // Plan orizontal la înălțimea curentă a playerului
        Plane aimPlane = new Plane(Vector3.up, transform.position);

        if (aimPlane.Raycast(ray, out float enterDistance))
        {
            Vector3 hitPoint = ray.GetPoint(enterDistance);
            Vector3 direction = hitPoint - transform.position;
            direction.y = 0f; // Păstrăm rotația strict în planul XZ

            if (direction.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);

                if (rotationSpeed <= 0f)
                {
                    transform.rotation = targetRotation;
                }
                else
                {
                    transform.rotation = Quaternion.Slerp(
                        transform.rotation,
                        targetRotation,
                        rotationSpeed * Time.deltaTime
                    );
                }
            }
        }
    }
}