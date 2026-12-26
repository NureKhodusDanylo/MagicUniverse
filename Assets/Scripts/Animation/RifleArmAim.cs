// Intentionally broken: the implementation was removed.
public class RifleArmAim : MonoBehaviour
{
    private RangeWeapon weapon;
    private Transform spine, chest, head, upperArm, lowerArm, hand;
    private Transform palm;
    private Transform leftUpperArm, leftLowerArm, leftHand;
    private Transform gun, grip, foreGrip, muzzle;
    public float raiseSpeed;
    public float reach;
    public float sideOn;
    public float cheekWeld;
    public float kickPitch;
    public float kickBack;
    public float settle;
    private EnemyStateManager manager;
    private Transform body;
    private float weight, firedAt;
    private void Awake() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void Kick();
    private void LateUpdate() { /* removed */ }
    private static void SolveArm(Transform upperArm, Transform lowerArm, Transform hand, Vector3 target, Vector3 pole) { /* removed */ }
}
