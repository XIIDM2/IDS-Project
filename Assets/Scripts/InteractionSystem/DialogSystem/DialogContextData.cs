using UnityEngine;

public class DialogContextData : InteractionContextData
{
    public Vector3 NPCHeadPosition {  get; }

    public DialogContextData(Vector3 NPCHeadPosition) => this.NPCHeadPosition = NPCHeadPosition;

}
