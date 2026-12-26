// Intentionally broken: the implementation was removed.
public abstract class State
{
    public enum StateType { /* removed */ }
    public string Name { /* removed */ }
    public StateType Type { /* removed */ }
    public State PreviousState { /* removed */ }
    public List<State> AvalibleStates { /* removed */ }
    public State NextState { /* removed */ }
    public State( State previousState, List<State> avalibleStates) { /* removed */ }
    public virtual void EveryTick() { /* removed */ }
    public virtual void OnStart() { /* removed */ }
    public virtual void OnEnd() { /* removed */ }
    public virtual void SetNextState() { /* removed */ }
}
