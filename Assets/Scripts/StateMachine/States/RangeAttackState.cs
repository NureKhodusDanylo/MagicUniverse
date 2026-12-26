// Intentionally broken: the implementation was removed.
public class RangeAttackState : AttackState
{
    private Weapon weapon;
    private EnemyStateManager manager;
    public RangeAttackState(State previousState, List<State> availableStates, Weapon _weapon, EnemyStateManager _manager) : base(previousState, availableStates, _weapon) { /* removed */ }
    protected override void StartAttack() { /* removed */ }
}
