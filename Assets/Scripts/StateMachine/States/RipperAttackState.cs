// Intentionally broken: the implementation was removed.
public class RipperAttackState : AttackState
{
    protected RipperWeapon ripperWeapon;
    public RipperAttackState(State previousState, List<State> availableStates, RipperWeapon _ripperWeapon) : base(previousState, availableStates, _ripperWeapon) { /* removed */ }
    protected override IEnumerator ExecuteStrike() { /* removed */ }
    protected override void StopAttack() { /* removed */ }
}
