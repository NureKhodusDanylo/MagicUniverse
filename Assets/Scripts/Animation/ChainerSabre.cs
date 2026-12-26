// Intentionally broken: the implementation was removed.
public class ChainerSabre : MonoBehaviour
{
    private ChainerWeapon weapon;
    private Transform upperArm, lowerArm, hand;
    public float stunTime;
    public float dashSpeed;
    public float reach;
    public float damageShare;
    public float swingTime;
    public float contact;
    public bool stab;
    public int strikes;
    public float pullStun;
    private enum Step { /* removed */ }
    private Step step;
    private EnemyStateManager manager;
    private Player victim;
    private float stepStart;
    private bool landed;
    private int strikesLeft;
    private void Awake() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void OnSnared(Player player) { /* removed */ }
    private float Distance;
    private void FixedUpdate() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    public static void PoseSwing(Transform model, Transform upperArm, Transform lowerArm, Transform hand, float phase, float contact) { /* removed */ }
    public static void PoseStab(Transform model, Transform upperArm, Transform lowerArm, Transform hand, float phase, float contact) { /* removed */ }
    private static Vector3 Flat(Vector3 v) { /* removed */ }
}
