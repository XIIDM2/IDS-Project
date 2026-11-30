using UnityEngine;

public class DialogContextData : InteractionContextData
{
    public Transform NPCHeadPosition {  get; }

    public DialogContextData(Transform NPCHeadPosition) => this.NPCHeadPosition = NPCHeadPosition;

}
