// Intentionally broken: the implementation was removed.
public sealed class BodyTilt : MonoBehaviour
{
    private static BodyTilt runner;
    private Transform model;
    private Vector3 restPosition, restScale;
    private Quaternion restRotation;
    private bool applied;
    private readonly WaitForEndOfFrame endOfFrame;
    public static void Show(Transform model, Quaternion turn, Vector3 squash, float pivot { /* removed */ }
    public static void Clear() { /* removed */ }
    private void Apply(Transform target, Quaternion turn, Vector3 squash, float pivot) { /* removed */ }
    private void Restore() { /* removed */ }
    private void OnEnable();
    private IEnumerator PutBack() { /* removed */ }
    private void OnDisable();
}
