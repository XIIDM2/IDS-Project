using UnityEngine;
using UnityEngine.Events;

public class InteractionDetector : MonoBehaviour
{
    [SerializeField] private float interactableDistance = 2f;
    public IInteractable CurrentInteractable { get; private set; }
    public event UnityAction<IInteractable> InteractableChanged;

    public void CheckInteractionVisible()
    {
        // Ray from screen center
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        IInteractable interactable = null;

        if (Physics.Raycast(ray, out RaycastHit hit, interactableDistance)) interactable = hit.transform.GetComponent<IInteractable>();

        if (CurrentInteractable == interactable) return;

        CurrentInteractable = interactable;
        InteractableChanged?.Invoke(CurrentInteractable);
    }

    private void OnDrawGizmos()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(ray);
    }
}
