using UnityEngine;
using UnityEngine.InputSystem;
using static Utilities;

public class ExploringState : State<PlayerController>
{
    protected PlayerInputController input;

    public ExploringState(PlayerController controller, PlayerInputController input) : base(controller)
    {
        this.input = input;
    }

    public override State<PlayerController> HandleTransition()
    {
        if (Keyboard.current.eKey.isPressed) return new DialogState(controller);
        return base.HandleTransition();
    }

    public override void Enter() 
    {
        CursorUtility.HideCursor();
    }

    public override void Update() 
    {
        controller.Movement.Move(input.MoveDirection);
        controller.Look.Rotate(input.LookDirection);

        controller.InteractionDetector.CheckInteractionVisible();
    }

    public override void FixedUpdate() { }

    public override void Exit() 
    {
    }
}
