using UnityEngine;

public class CameraOrbit : MonoBehaviour
{
    [Header("Target and Distance")]
    public Transform target;
    public Camera mainCamera;
    public float distance = 5.0f;
    public float minDistance = 2f;
    public float maxDistance = 10f;

    [Header("Rotation Speed")]
    public float rotationSpeed = 100f;
    public float verticalSpeed = 80f;

    [Header("Vertical Rotation Limits")]
    public float minVerticalAngle = -20f;
    public float maxVerticalAngle = 60f;

    [Header("Damping")]
    public float smoothTime = 0.2f;

    private float currentYaw = 0f;
    private float currentPitch = 20f;

    private float yawVelocity = 0f;
    private float pitchVelocity = 0f;
    private float distanceVelocity = 0f;

    private float currentDistance;

    void Start()
    {
        if (target == null)
        {
            Debug.LogError("CameraOrbit: target не назначен!");
            enabled = false;
            return;
        }
        currentDistance = distance;

        // Инициализация начальных углов камеры относительно target
        Vector3 angles = transform.eulerAngles;
        currentYaw = angles.y;
        currentPitch = angles.x;
    }

    void LateUpdate()
    {
        // Ввод мыши
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        // Обновляем углы вращения с лимитами
        currentYaw += mouseX * rotationSpeed * Time.deltaTime;
        currentPitch -= mouseY * verticalSpeed * Time.deltaTime;
        currentPitch = Mathf.Clamp(currentPitch, minVerticalAngle, maxVerticalAngle);

        // Обновляем расстояние (zoom)
        float desiredDistance = Mathf.Clamp(currentDistance - scroll * 5f, minDistance, maxDistance);

        // Сглаживаем углы и расстояние, чтобы убрать рывки
        float smoothYaw = Mathf.SmoothDampAngle(transform.eulerAngles.y, currentYaw, ref yawVelocity, smoothTime);
        float smoothPitch = Mathf.SmoothDampAngle(transform.eulerAngles.x, currentPitch, ref pitchVelocity, smoothTime);
        currentDistance = Mathf.SmoothDamp(currentDistance, desiredDistance, ref distanceVelocity, smoothTime);

        // Рассчитываем позицию камеры
        Quaternion rotation = Quaternion.Euler(smoothPitch, smoothYaw, 0);
        Vector3 offset = rotation * new Vector3(0, 0, -currentDistance);

        transform.position = target.position + offset;
        transform.rotation = rotation;
        transform.LookAt(target.position);
        if (mainCamera != null)
        {
            mainCamera.transform.position = transform.position;
            mainCamera.transform.rotation = transform.rotation;
        }
    }
}
