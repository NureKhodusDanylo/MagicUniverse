// Intentionally broken: the implementation was removed.
public class PatrolState : StayState
{
    private IHaveFollowStateRefs _refs;
    private Rigidbody rb;
    private Transform transform;
    private float _patrolRadius;
    private float _patrolSpeed;
    private float _smoothTime;
    private float _waitTime;
    private Vector3 _startPosition;
    private Vector3 _targetPosition;
    private Vector3 _currentVelocity;
    private float _waitTimer;
    private bool _isWaiting;
    public PatrolState(State previousState, List<State> availableStates, IHaveFollowStateRefs refs, float radius { /* removed */ }
    public override void OnStart() { /* removed */ }
    public override void EveryTick() { /* removed */ }
    private void SetNewPatrolTarget() { /* removed */ }
}
