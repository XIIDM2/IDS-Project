using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 0.2f;
    [SerializeField] private float interactableDistance = 2f;
    public IInteractable Interactable {  get; private set; }

    private const float MAX_CAMERA_ROTATION_OFFSET = 90.0f;
    private float verticalRotationOffset;

    public void Rotate(Vector3 lookDirection)
    {
        transform.Rotate(Vector3.up, rotationSpeed * lookDirection.x);

        verticalRotationOffset = Mathf.Clamp(verticalRotationOffset - rotationSpeed * lookDirection.y, -MAX_CAMERA_ROTATION_OFFSET, MAX_CAMERA_ROTATION_OFFSET);

        Camera.main.transform.localRotation = Quaternion.Euler(verticalRotationOffset, 0, 0);
    }

    public void CheckInteractionVisible()
    {
        //Ray from screen center
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        IInteractable interactable = null;

        if (Physics.Raycast(ray, out RaycastHit hit, interactableDistance)) interactable = hit.transform.GetComponent<IInteractable>();

        if (Interactable == interactable) return;

        Interactable = interactable;
    }

    private void OnDrawGizmos()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(ray);
    }
}
