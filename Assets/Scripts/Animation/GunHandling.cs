// Intentionally broken: the implementation was removed.
public class GunHandling : MonoBehaviour
{
    private Weapon weapon;
    private Animator animator;
    private Transform muzzle;
    public string aimState;
    public float aimSpeed;
    public float maxTurn;
    public float maxLean;
    public float chestPitch;
    public float armPitch;
    public float headPitch;
    public float shove;
    public float settle;
    private EnemyStateManager manager;
    private Transform chest, spine, head, upperArm, lowerArm, body, gun;
    private RangeWeapon gunWeapon;
    private LaserWeapon beamWeapon;
    private Vector3 bodyRest, barrelLocal;
    private Quaternion bodyRestRotation;
    private float firedAt;
    private void Awake() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void Kick();
    private void LateUpdate() { /* removed */ }
    private bool Aiming { /* removed */ }
    private void Aim() { /* removed */ }
    private Vector3 Goal() { /* removed */ }
    private void Recoil() { /* removed */ }
    private static Vector3 Flat(Vector3 v) { /* removed */ }
    private static float Pitch(Vector3 v);
    private static void Bend(Transform bone, Vector3 axis, float degrees) { /* removed */ }
}
