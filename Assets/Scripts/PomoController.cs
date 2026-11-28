using UnityEngine;

public class PomoController : MonoBehaviour, IInteractable
{
    public InteractableType Type { get; private set; } = InteractableType.NPC;
    public void Interact()
    {
        Debug.Log("Hi, Im Pomo!");
    }
}
