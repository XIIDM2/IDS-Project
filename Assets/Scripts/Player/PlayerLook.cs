using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [SerializeField] private float mouseSensivity = 0.2f;
    [SerializeField] private float autoRotationSpeed = 180;
    private const float MAX_CAMERA_Y_ROTATION_OFFSET = 90.0f;
    private float verticalRotationOffset;
    private Camera currentCamera;

    private void Start()
    {
        currentCamera = Camera.main;
    }

    public void Rotate(Vector3 lookDirection)
    {
        transform.Rotate(Vector3.up, mouseSensivity * lookDirection.x);

        verticalRotationOffset = Mathf.Clamp(verticalRotationOffset - mouseSensivity * lookDirection.y, -MAX_CAMERA_Y_ROTATION_OFFSET, MAX_CAMERA_Y_ROTATION_OFFSET);

        currentCamera.transform.localRotation = Quaternion.Euler(verticalRotationOffset, 0, 0);
    }

    public void LookAtTarget(Vector3 targetPosition)
    {
        Vector3 lookDirection = targetPosition - currentCamera.transform.position;
        Quaternion requiredRotation = Quaternion.LookRotation(lookDirection);

        Quaternion requiredRotationForPlayer = Quaternion.Euler(0, requiredRotation.eulerAngles.y, 0);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, requiredRotationForPlayer, autoRotationSpeed * Time.deltaTime);

        Quaternion requiredRotationForCamera = Quaternion.Euler(requiredRotation.eulerAngles.x, 0, 0);
        currentCamera.transform.localRotation = Quaternion.RotateTowards(currentCamera.transform.localRotation, requiredRotationForCamera, autoRotationSpeed * Time.deltaTime);

        verticalRotationOffset = Mathf.DeltaAngle(0f, currentCamera.transform.localEulerAngles.x);
    }
}
