using UnityEngine;

public class StateMachine<T>
{
    private State<T> currentState;
 
    public void Initialize(State<T> state)
    {
        Debug.Assert(currentState == null, "State machine is already initialized!");

        currentState = state;
        currentState.Enter();
    }

    public void Update()
    {
        State<T> newState = currentState?.HandleTransition();

        if (newState != null) ChangeState(newState);
        else currentState?.Update();

        Debug.Log(currentState);
    }
    public void FixedUpdate() => currentState?.FixedUpdate();
    
    public void ChangeState(State<T> state)
    {
        Debug.Assert(currentState != null, "State machine not initialized, use <Initialize> method");

        if (currentState == state || state == null) return;

        currentState.Exit();
        currentState = state;
        currentState.Enter();
    }
}
