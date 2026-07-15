public class StateMachine<T>
{
    private T _owner;

    public State<T> CurrentState { get; private set; }

    public StateMachine(T owner)
    {
        _owner = owner;
    }

    public void ChangeState(State<T> newState)
    {
        CurrentState?.Exit();
        CurrentState = newState;
        newState.Enter(_owner);
    }

    public void Execute()
    {
        CurrentState.Execute();
    }
}
