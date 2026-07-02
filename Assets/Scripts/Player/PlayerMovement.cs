using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Transform de la cámara en tercera persona que sigue a Lena.")]
    public Transform cameraTransform;

    [Header("Velocidades")]
    [Tooltip("Velocidad al caminar (m/s).")]
    public float walkSpeed = 3.5f;

    [Tooltip("Velocidad al correr (m/s).")]
    public float runSpeed = 6.5f;

    [Tooltip("Velocidad de giro del personaje hacia la dirección de movimiento.")]
    public float turnSmoothSpeed = 12f;

    [Header("Salto y gravedad")]
    public float jumpHeight = 1.4f;
    public float gravity = -18f;

    [Header("Escalada (mecánica simple)")]
    [Tooltip("Capa asignada a las superficies que Lena puede escalar.")]
    public LayerMask climbableLayer;

    [Tooltip("Distancia del raycast frontal que detecta superficies escalables.")]
    public float climbCheckDistance = 0.6f;

    [Tooltip("Velocidad de ascenso mientras se escala.")]
    public float climbSpeed = 2.5f;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private bool isClimbing;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f; 
        }

        HandleClimbCheck();

        if (isClimbing)
        {
            HandleClimbMovement();
        }
        else
        {
            HandleGroundMovement();
            HandleJump();
        }

        // Gravedad
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void HandleGroundMovement()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        bool isRunning = Input.GetKey(KeyCode.LeftShift);

        Vector3 inputDir = new Vector3(horizontal, 0f, vertical).normalized;

        if (inputDir.magnitude >= 0.1f)
        {
            // Mueve a Lena en relación a la dirección de la cámara (3ra persona)
            float targetAngle = Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg
                                 + (cameraTransform != null ? cameraTransform.eulerAngles.y : 0f);

            Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation,
                                                   turnSmoothSpeed * Time.deltaTime);

            Vector3 moveDirection = (Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward).normalized;
            float currentSpeed = isRunning ? runSpeed : walkSpeed;

            controller.Move(moveDirection * currentSpeed * Time.deltaTime);
        }
    }

    private void HandleJump()
    {
        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            // v = sqrt(h * -2 * g)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    private void HandleClimbCheck()
    {
        Vector3 origin = transform.position + Vector3.up * 1f;
        bool hitWall = Physics.Raycast(origin, transform.forward, climbCheckDistance, climbableLayer);
        Debug.Log("hitWall: " + hitWall);

        if (hitWall && Input.GetKey(KeyCode.E))
        {
            isClimbing = true;
        }
        else if (!hitWall)
        {
            isClimbing = false;
        }
    }

    private void HandleClimbMovement()
    {
        float vertical = Input.GetAxisRaw("Vertical");
        velocity = Vector3.zero; // anula gravedad mientras escala

        Vector3 climbMove = Vector3.up * vertical * climbSpeed;
        controller.Move(climbMove * Time.deltaTime);

        // Salir de la escalada con Espacio (salto) o si suelta "E"
        if (Input.GetKeyUp(KeyCode.E) || Input.GetButtonDown("Jump"))
        {
            isClimbing = false;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector3 origin = transform.position + Vector3.up * 1f;
        Gizmos.DrawLine(origin, origin + transform.forward * climbCheckDistance);
    }
}
