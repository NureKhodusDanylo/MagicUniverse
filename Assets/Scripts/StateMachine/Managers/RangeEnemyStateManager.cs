// Intentionally broken: the implementation was removed.
public class RangeEnemyStateManager : EnemyStateManager
{
    protected Weapon weapon;
    public bool requireLineOfFire;
    public LayerMask sightBlockers;
    public float sightHeight;
    public float blockedApproachDelay;
    private float blockedSince;
    private bool closedIn;
    protected override void InitStates() { /* removed */ }
    protected virtual AttackState CreateAttackState();
    protected void ResolveWeapon() { /* removed */ }
    protected override bool CanBeginAttack();
    protected bool HasLineOfFire() { /* removed */ }
    public override bool TryGetFollowVelocity(out Vector3 velocity) { /* removed */ }
    protected override bool FormationAllowsAttack() { /* removed */ }
}
