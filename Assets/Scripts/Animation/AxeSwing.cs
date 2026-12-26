// Intentionally broken: the implementation was removed.
public class AxeSwing : MonoBehaviour
{
    private MeleeWeapon weapon;
    private Animator animator;
    private Transform axe;
    private Vector3 haftLocal;
    private Vector3 edgeLocal;
    private float axeLength;
    public string attackState;
    public bool chop;
    public float swingRoll;
    public float chopDip;
    public float offHandGrip;
    public float turnSpeed;
    public float commit;
    public float lunge;
    public float strikeDistance;
    public GameObject impactEffect;
    public float impactScale;
    public float hitStop;
    private EnemyStateManager manager;
    private Transform rightHand, rightForearm, leftUpper, leftLower, leftHand, leftShoulder, rightShoulder;
    private Vector3 restPosition;
    private Quaternion restRotation, axeBasis;
    private float previousPhase, hitchUntil;
    private bool struck;
    private void Awake() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private bool Phase(out float phase) { /* removed */ }
    private void Update() { /* removed */ }
    private void FixedUpdate() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private static Vector3 Flat(Vector3 v) { /* removed */ }
}
