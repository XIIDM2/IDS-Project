using UnityEngine.InputSystem;
using static Utilities;

public class DialogState : State<PlayerController>
{
    protected DialogContextData data;
    public DialogState(PlayerController controller, DialogContextData data) : base(controller)
    {
        this.data = data;
    }

    public override State<PlayerController> HandleTransition()
    {
        if (Keyboard.current.escapeKey.isPressed) return controller.ExploringState;
        return base.HandleTransition();
    }

    public override void Enter()
    {
        CursorUtility.ShowCursor();
    }

    public override void Update()
    {
        controller.Look.LookAtTarget(data.NPCHeadPosition);
    }

    public override void Exit()
    {
        CursorUtility.HideCursor();
    }
}
