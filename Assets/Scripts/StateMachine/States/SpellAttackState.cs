// Intentionally broken: the implementation was removed.
public class SpellAttackState : AttackState
{
    private Weapon weapon;
    private EnemyStateManager manager;
    public SpellAttackState(State previousState, List<State> availableStates, Weapon _weapon, EnemyStateManager _manager) : base(previousState, availableStates, _weapon) { /* removed */ }
    public override void EveryTick() { /* removed */ }
    protected override void StartAttack() { /* removed */ }
}
