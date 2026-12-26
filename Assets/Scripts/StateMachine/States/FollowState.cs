// Intentionally broken: the implementation was removed.
public class FollowState : State
{
    private float smoothTime;
    private float maxSpeed;
    private float runSpeed;
    private IHaveFollowStateRefs _refs;
    private Rigidbody rb;
    private Transform transform;
    public Transform Target;
    private float separationRadius;
    private float separationWeight;
    private static Collider[] overlapBuffer;
    private static int enemyLayerMask;
    private int updateInterval;
    private int frameCounter;
    private Vector3 lastSeparationForce;
    public float currentMaxSpeed;
    private Vector3 currentVelocity;
    public FollowState(State previousState, List<State> availableStates, IHaveFollowStateRefs followStateRefs) : base(previousState, availableStates) { /* removed */ }
    public override void EveryTick() { /* removed */ }
    private Vector3 GetSeparationForce() { /* removed */ }
}
