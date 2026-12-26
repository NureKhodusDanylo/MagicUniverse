// Intentionally broken: the implementation was removed.
public class PlayerStateManager : MonoBehaviour
{
    private State initState;
    private List<State> playerStates;
    public State CurrentState { /* removed */ }
    public void Init(State _initstate) { /* removed */ }
    public void Init() { /* removed */ }
    void FixedUpdate() { /* removed */ }
    protected virtual void GoToNextState() { /* removed */ }
    protected void GoToNextState(State newState) { /* removed */ }
    protected void CheckTypeUpdate() { /* removed */ }
}
