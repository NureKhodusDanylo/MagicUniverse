// Intentionally broken: the implementation was removed.
public class SummonerStateManager : RangeEnemyStateManager
{
    private enum Phase { /* removed */ }
    public float chargeSpeed;
    public float slamReach;
    public float slamRadius;
    public float slamDamage;
    public float slamEdgeFraction;
    public float slamWindUp;
    public float slamRecovery;
    public int slams;
    public float retreatDistance;
    public float retreatTime;
    public float retreatSpeed;
    public string slamTrigger;
    public string standState;
    public GameObject slamEffect;
    public Color slamRingColor;
    private Phase phase;
    private float phaseStarted, brace;
    private int slamsLeft;
    private bool struck, resummon;
    private GroundRing ring;
    private Animator animator;
    private SummonerWeapon Summoner;
    private bool Wiped;
    private float BaseSpeed;
    protected override void InitStates() { /* removed */ }
    protected override bool CanBeginAttack();
    protected override void FixedUpdate() { /* removed */ }
    private void Enter(Phase next) { /* removed */ }
    private void Slam() { /* removed */ }
    private Vector3 SlamCentre() { /* removed */ }
    public override bool TryGetFollowVelocity(out Vector3 velocity) { /* removed */ }
    private void HideRing() { /* removed */ }
    private void OnDisable();
    private static Vector3 Flat(Vector3 v) { /* removed */ }
}
