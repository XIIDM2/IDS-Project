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
        return base.HandleTransition();
    }

    public override void Enter() 
    {
        CursorUtility.HideCursor();

        controller.Input.InteractionButtonTriggered += controller.TryInteract;
    }

    public override void Update() 
    {
        controller.Movement.Move(input.MoveDirection);
        controller.Look.Rotate(input.LookDirection);

        controller.InteractionDetector.CheckInteractionVisible();
    }

    public override void Exit() 
    {
        controller.Input.InteractionButtonTriggered -= controller.TryInteract;
    }
}
