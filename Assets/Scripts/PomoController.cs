using UnityEngine;

public class PomoController : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform headPosition;
    public InteractableType Type { get; private set; } = InteractableType.NPC;

    private DialogContextData dialogData;

    private void Start()
    {
        dialogData = new DialogContextData(headPosition.transform.position);
    }

    public void Interact(IInteractor interactor)
    {
        interactor.RequestStateTransition(dialogData);
    }
}
