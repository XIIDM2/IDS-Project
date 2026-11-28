using UnityEngine;

public class ExploringState : State<PlayerController>
{
    protected PlayerInputController input;

    public ExploringState(PlayerController controller, PlayerInputController input) : base(controller)
    {
        this.input = input;
    }

    public override State<PlayerController> HandleTransition() => null;
    public override void Enter() 
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public override void Update() 
    {
        controller.Movement.Move(input.MoveDirection);
        controller.Look.Rotate(input.LookDirection);

        controller.Look.CheckInteractionVisible();
    }
    public override void FixedUpdate() { }
    public override void Exit() { }
}
