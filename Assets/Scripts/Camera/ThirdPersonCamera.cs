using UnityEngine;

/// <summary>
/// LAST IMPRINT - Prototipo de pre-entrega
///
/// Cámara en tercera persona simple: orbita alrededor de Lena usando
/// el mouse y mantiene una distancia fija con colisión básica contra
/// paredes (evita que la cámara atraviese geometría).
///
/// Cómo usarlo en Unity:
/// 1. Crear un GameObject vacío "CameraRig" como hijo de "Lena" o en la escena.
/// 2. Poner la Main Camera como hija de "CameraRig" (opcional) o asignarla en "cam".
/// 3. Asignar "target" = Transform de Lena.
/// 4. En PlayerMovement, asignar cameraTransform = Transform de esta cámara.
/// </summary>
public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Referencias")]
    public Transform target;       // Lena
    public Camera cam;             // Main Camera

    [Header("Distancia y altura")]
    public float distance = 4.5f;
    public float height = 1.8f;
    public float minDistance = 1.2f;

    [Header("Sensibilidad del mouse")]
    public float mouseSensitivity = 3f;
    public float minPitch = -25f;
    public float maxPitch = 60f;

    [Header("Colisión de cámara")]
    public LayerMask collisionMask;
    public float collisionRadius = 0.25f;

    private float yaw;
    private float pitch = 15f;

    private void Start()
    {
        if (cam == null) cam = Camera.main;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // Rotación con el mouse
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focusPoint = target.position + Vector3.up * height;

        Vector3 desiredPosition = focusPoint - rotation * Vector3.forward * distance;

        // Evita que la cámara atraviese paredes
        float finalDistance = distance;
        if (Physics.SphereCast(focusPoint, collisionRadius, -(rotation * Vector3.forward),
                                out RaycastHit hit, distance, collisionMask))
        {
            finalDistance = Mathf.Clamp(hit.distance, minDistance, distance);
        }

        Vector3 finalPosition = focusPoint - rotation * Vector3.forward * finalDistance;

        transform.position = finalPosition;
        transform.rotation = rotation;
    }
}
