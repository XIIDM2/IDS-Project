using UnityEngine.InputSystem;
using static Utilities;

public class DialogState : State<PlayerController>
{
    public DialogState(PlayerController controller) : base(controller)
    {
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

    public override void Exit()
    {
        CursorUtility.HideCursor();
    }
}
