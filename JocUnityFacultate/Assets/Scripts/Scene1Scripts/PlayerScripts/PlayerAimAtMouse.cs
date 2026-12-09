using Unity.VisualScripting;
using UnityEditor.Rendering.LookDev;
using UnityEngine;

public class PlayerAimAtMouse : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float rotationSpeed = 20f; // 0 pentru rotație instantă
    [SerializeField] private LayerMask groundLayer;      // Opțional, dacă vrei Raycast pe un Layer

    private Camera mainCamera;
    private Vector3 offset = new Vector3(0f,3f,0f); //Offset-ul depinde de marimea playerului
    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (mainCamera == null) return;

        RotateTowardsMousePlane();
    }

/// <summary>
/// Functia creaza un plan invizibil la baza playerului.
/// Se genereaza o raza din camera inspre pozitia mouse-ului.
/// Raza merge pana cand se intersecteaza cu planul invizibil.
/// Se pastreaza coordonatele punctului de intersectie.
/// Playerul se roteste in directia acelor coordonate (prin quaternion)
/// </summary>
    private void RotateTowardsMousePlane()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        // Plan orizontal la înălțimea curentă a playerului
        Plane aimPlane = new Plane(Vector3.up, transform.position - offset); // Planul este setat la nivelul picioarelor playerului, nu la centrul corpului

        if (aimPlane.Raycast(ray, out float enterDistance))
        {
            Vector3 hitPoint = ray.GetPoint(enterDistance); //Coordonate punct de intersectie
            Vector3 direction = hitPoint - transform.position; //Directia de rotire
            direction.y = 0f; // Pastram rotatia strict in planul xz

            if (direction.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);

                if (rotationSpeed <= 0f)
                {
                    transform.rotation = targetRotation;
                }
                else
                {
                    //Rotire player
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