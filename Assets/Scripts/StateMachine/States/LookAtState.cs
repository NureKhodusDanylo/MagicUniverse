// Intentionally broken: the implementation was removed.
public class LookAtState : State
{
    private EnemyStateManager manager;
    public LookAtState(State previousState, List<State> availableStates, EnemyStateManager _manager) : base(previousState, availableStates) { /* removed */ }
    public override void EveryTick() { /* removed */ }
}
