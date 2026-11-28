using TMPro;
using UnityEngine;

public class InteractionPromptView : MonoBehaviour
{
    [SerializeField] private TMP_Text interactionPromptText;

    private void Start() => HideInteractionText();

    public void ShowInteractionText(InteractableType interactionType)
    {
        switch (interactionType)
        {
            case InteractableType.NPC:
                interactionPromptText.text = "E - Поговорить";
                break;
            case InteractableType.Item:
                interactionPromptText.text = "E - Подобрать";
                break;
        }

        interactionPromptText.gameObject.SetActive(true);
    }

    public void HideInteractionText() => interactionPromptText.gameObject.SetActive(false);
}
