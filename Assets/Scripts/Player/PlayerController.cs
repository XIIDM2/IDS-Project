using UnityEngine;
using VContainer;

[RequireComponent(typeof(PlayerLook))]
[RequireComponent(typeof(PlayerMovement))]
public class PlayerController : MonoBehaviour
{
    public PlayerMovement Movement {  get; private set; }
    public PlayerLook Look { get; private set; }
    private PlayerInputController input;
    private StateMachine<PlayerController> stateMachine;
    private ExploringState exploringState;

    [Inject]
    public void Construct(PlayerInputController input)
    {
        this.input = input;

        exploringState = new ExploringState(this, input);
        stateMachine = new StateMachine<PlayerController>();
    }

    private void Awake()
    {
        Movement = GetComponent<PlayerMovement>();
        Look = GetComponent<PlayerLook>();
    }

    private void OnEnable()
    {
        input.InteractionButtonTriggered += Interact;
    }

    private void OnDisable()
    {
        input.InteractionButtonTriggered -= Interact;
    }
    private void Start()
    {
        stateMachine.Initialize(exploringState);
    }

    private void Update()
    {
        stateMachine.Update();
    }

    private void FixedUpdate()
    {
        stateMachine.FixedUpdate();
    }

    private void Interact()
    {
        if (Look.Interactable == null) return;

        Look.Interactable.Interact();
    }


}
