public abstract class State<T>
{
    protected T controller;
    public State(T controller) => this.controller = controller;
    public virtual State<T> HandleTransition() => null;
    public virtual void Enter() { }
    public virtual void Update() { }
    public virtual void FixedUpdate() { }
    public virtual void Exit() { }
}
