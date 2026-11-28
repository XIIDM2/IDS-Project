using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 0.2f;

    private const float MAX_CAMERA_ROTATION_OFFSET = 90.0f;
    private float verticalRotationOffset;

    public void Rotate(Vector3 lookDirection)
    {
        transform.Rotate(Vector3.up, rotationSpeed * lookDirection.x);

        verticalRotationOffset = Mathf.Clamp(verticalRotationOffset - rotationSpeed * lookDirection.y, -MAX_CAMERA_ROTATION_OFFSET, MAX_CAMERA_ROTATION_OFFSET);

        Camera.main.transform.localRotation = Quaternion.Euler(verticalRotationOffset, 0, 0);
    }
}
