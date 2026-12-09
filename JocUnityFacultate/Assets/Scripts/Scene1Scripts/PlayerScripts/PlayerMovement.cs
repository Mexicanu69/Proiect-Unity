using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 15f;
    private InputAction moveAction;

    private Transform cameraTransform;
    private Rigidbody rb;
    private Camera cam;

    private Animator animator;

    void Start()
    {
        //Movementul playerului se face in functie de directia camerei
        cam = Camera.main;
        cameraTransform = cam.transform;
        rb = GetComponent<Rigidbody>();

        moveAction = InputSystem.actions.FindAction("Move") ;
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        // Vector3 mousePos = (Vector2)cam.ScreenToWorldPoint(Input.mousePosition);
        // Debug.Log(mousePos);
        // float angleRad = Mathf.Atan2(mousePos.y - transform.position.y, mousePos.x - transform.position.x);
        // float angleDeg = (180 / Mathf.PI) * angleRad - 90; // Offset de 90 de grade

        // transform.rotation = Quaternion.Euler(0f,0f, angleDeg);
        // Debug.DrawLine(transform.position, mousePos, Color.blue, Time.deltaTime);
    }

    void FixedUpdate()
    {
        //Axele de miscare ale playerului
        Vector2 input = moveAction.ReadValue<Vector2>();
        float moveZ = input.y;
        float moveX = input.x;


        //Directia in functie de camera
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        //Forward si right sunt vectori

        forward.y = 0f;
        right.y = 0f;

        //Normalizam vectorii pentru o miscare uniforma
        forward.Normalize();
        right.Normalize();
        Vector3 moveDirection = (forward * moveZ + right * moveX).normalized;

        //nu stiu ce face ascest if
        if (moveDirection.magnitude > 0.1f)
        {
            //Aplicam o forta asupra rigidBody pentru a misca playerul
            rb.AddForce(moveDirection * moveSpeed, ForceMode.VelocityChange);
            // Accelereaza la infinit?? Raspuns: NU. De ce? Playerul are Drag.

            //Quaternion.Slerp face o rotatie continua frumoasa. Nu stiu matematica din spate
            //Quaternion.Slerp(Quaternion from, Quaternion to, float t) , unde t este viteza de rotatie
            //Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            //transform.rotation = Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
            
        }
        
        if(animator!=null)
        {
            Vector3 localVelocity = transform.InverseTransformDirection(rb.linearVelocity);
            Vector3 animDir = Vector3.ClampMagnitude(localVelocity / moveSpeed, 1f);
            animator.SetFloat("MoveX", animDir.x, 0.1f, Time.deltaTime);
            animator.SetFloat("MoveZ", animDir.z, 0.1f, Time.deltaTime);
        }
    }
}