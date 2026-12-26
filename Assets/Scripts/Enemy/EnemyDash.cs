// Intentionally broken: the implementation was removed.
public class EnemyDash : MonoBehaviour
{
    public Vector2 range;
    public float windup;
    public float speed;
    public float maxDuration;
    public float stopDistance;
    public Vector2 cooldown;
    public Color color;
    private enum Phase { /* removed */ }
    private EnemyStateManager enemy;
    private Rigidbody body;
    private DashVfx vfx;
    private Phase phase;
    private float phaseEnd;
    private float nextDash;
    private Vector3 direction;
    private GameObject windupGlow;
    private void Awake() { /* removed */ }
    private void OnDisable();
    private void FixedUpdate() { /* removed */ }
    private void ShowWindup() { /* removed */ }
    private void HideWindup() { /* removed */ }
    private void Cancel() { /* removed */ }
}
