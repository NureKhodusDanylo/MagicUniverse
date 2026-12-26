// Intentionally broken: the implementation was removed.
public interface IHaveFollowStateRefs
{
    Transform Transform { /* removed */ }
    Transform Target { /* removed */ }
    GameObject Model { /* removed */ }
    Rigidbody Rb { /* removed */ }
    Vector3 GetFollowTargetPosition();
    void MoveEnemy(Vector3 targetMovement, float speed, ref Vector3 currentVelocityRef, float smoothTime);
}
