// Intentionally broken: the implementation was removed.
public class MeleeAttackState : AttackState
{
    protected MeleeWeapon meleeWeapon;
    public MeleeAttackState(State previousState, List<State> availableStates, MeleeWeapon _meleeWeapon) : base(previousState, availableStates, _meleeWeapon) { /* removed */ }
    protected override void StartAttack() { /* removed */ }
    protected override IEnumerator ExecuteStrike() { /* removed */ }
    protected override void StopAttack() { /* removed */ }
}
