// Intentionally broken: the implementation was removed.
public class EnemyStateManager : StateManager, IHaveFollowStateRefs, IInitializable, IDisposable
{
    private Transform _transform;
    private Transform _target;
    private GameObject _model;
    private Rigidbody _rb;
    private EnemyFormationAgent formationAgent;
    private bool isDead;
    private Vector3 cooldownVelocity;
    private bool initialized;
    private bool returnAfterAttack;
    private bool squadPursuit;
    private Transform priorityTarget;
    private EnemyLevelData levelData;
    private CapsuleCollider bodyCapsule;
    private static PhysicMaterial movementMaterial;
    private readonly HashSet<Collider> attackContacts;
    private readonly HashSet<Collider> followContacts;
    public bool IsDead;
    public bool IsAttacking;
    public Transform Transform { /* removed */ }
    public Transform Target { /* removed */ }
    public GameObject Model { /* removed */ }
    public Rigidbody Rb { /* removed */ }
    public EnemyFormationAgent FormationAgent;
    protected FollowState followState;
    protected StayState stayState;
    protected AttackState attackState;
    protected LookAtState lookAtState;
    public ColliderCheker followCheker;
    public ColliderCheker attackCheker;
    protected float rotationSpeed;
    public float maximumMovementSpeed;
    public float movementAcceleration;
    public float speedScale;
    public float statusSpeedMultiplier;
    public float environmentSpeedMultiplier;
    public float slip;
    public bool flying;
    public float cruiseHeight;
    public float attackHeight;
    public float diveDistance;
    public float climbSpeed;
    protected GameObject MyEnemy;
    public event Action Run;
    public event Action Stay;
    public event Action AttackStart;
    public event Action AttackEnd;
    public event Action Die;
    protected override void FixedUpdate() { /* removed */ }
    private void MaintainAltitude() { /* removed */ }
    public override void Init() { /* removed */ }
    public void TriggerDie() { /* removed */ }
    protected virtual void InitStates() { /* removed */ }
    public void Dispose() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    public void FollowSquadTarget(Transform sharedTarget) { /* removed */ }
    public void SetPriorityTarget(Transform value) { /* removed */ }
    private void FollowPlayer(Collider other) { /* removed */ }
    private void EnemyStay(Collider other) { /* removed */ }
    protected virtual Transform FacingTarget;
    public void FaceTarget() { /* removed */ }
    public Vector3 GetFollowTargetPosition() { /* removed */ }
    public bool Hunting;
    public void StartHunt(Transform mage) { /* removed */ }
    public void StopHunt() { /* removed */ }
    public void MoveEnemy(Vector3 targetMovement, float speed, ref Vector3 currentVelocityRef, float smoothTime) { /* removed */ }
    private void AttackPlayer(Collider other) { /* removed */ }
    private void LeaveAttackRange(Collider other) { /* removed */ }
    private void StartAttackState() { /* removed */ }
    protected virtual bool FormationAllowsAttack();
    public virtual bool TryGetFollowVelocity(out Vector3 velocity) { /* removed */ }
    protected virtual bool CanBeginAttack();
    private void DoAnAttack() { /* removed */ }
    private void StayAfterAttack() { /* removed */ }
    private IEnumerator StopRb(Rigidbody rb, float duration) { /* removed */ }
}
