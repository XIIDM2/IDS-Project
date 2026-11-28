using UnityEngine;
using VContainer;

[RequireComponent(typeof(PlayerLook))]
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(InteractionDetector))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private InteractionPromptView interactionView;
    public PlayerMovement Movement {  get; private set; }
    public PlayerLook Look { get; private set; }
    public InteractionDetector InteractionDetector { get; private set; }
    public ExploringState ExploringState {  get; private set; }
    private StateMachine<PlayerController> stateMachine;
    private PlayerInputController input;

    [Inject]
    public void Construct(PlayerInputController input)
    {
        this.input = input;

        ExploringState = new ExploringState(this, input);
        stateMachine = new StateMachine<PlayerController>();
    }

    private void Awake()
    {
        Movement = GetComponent<PlayerMovement>();
        Look = GetComponent<PlayerLook>();
        InteractionDetector = GetComponent<InteractionDetector>();
    }

    private void OnEnable()
    {
        InteractionDetector.InteractableChanged += TestSetInteractionPrompt;
    }

    private void OnDisable()
    {
        InteractionDetector.InteractableChanged -= TestSetInteractionPrompt;
    }

    private void Start()
    {
        stateMachine.Initialize(ExploringState);
    }

    private void Update()
    {
        stateMachine.Update();
    }

    private void FixedUpdate()
    {
        stateMachine.FixedUpdate();
    }

    private void TestSetInteractionPrompt(IInteractable interactable)
    {
        if (interactable == null) interactionView.HideInteractionText();
        else interactionView.ShowInteractionText(interactable.Type);
    }

}
