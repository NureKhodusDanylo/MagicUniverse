// Intentionally broken: the implementation was removed.
public class StateManager : MonoBehaviour, IInitializable
{
    public List<State> OmniStates;
    public State CurrentState { /* removed */ }
    public virtual void Init() { /* removed */ }
    protected virtual void FixedUpdate() { /* removed */ }
    protected virtual void GoToNextState() { /* removed */ }
    protected virtual void GoToNextState(State newState) { /* removed */ }
}
