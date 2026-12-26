// Intentionally broken: the implementation was removed.
public class AttackState : State
{
    protected Weapon baseWeapon;
    public bool IsInCooldown { /* removed */ }
    protected bool active;
    public event Action AttackStart;
    public event Action AttackEnd;
    protected Coroutine attackCoroutine;
    private float nextAttackTime;
    public bool CanStart;
    public AttackState(State previousState, List<State> availableStates, Weapon weapon) : base(previousState, availableStates) { /* removed */ }
    public override void OnStart() { /* removed */ }
    public override void OnEnd() { /* removed */ }
    private void StopAttackScript() { /* removed */ }
    protected IEnumerator Attack() { /* removed */ }
    protected virtual void StartAttack() { /* removed */ }
    protected virtual IEnumerator ExecuteStrike() { /* removed */ }
    protected virtual void StopAttack() { /* removed */ }
}
