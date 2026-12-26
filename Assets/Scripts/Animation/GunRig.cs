// Intentionally broken: the implementation was removed.
public class GunRig : MonoBehaviour
{
    private Animator animator;
    private Transform gun;
    private Transform shouldered;
    private Transform lowered;
    private Transform leftGrip;
    private Quaternion rightHandTurn;
    private Quaternion leftHandTurn;
    private Vector3 rightPalm, leftPalm;
    public string lowState;
    public float raiseTime;
    private Transform rightUpper, rightLower, rightHand, leftUpper, leftLower, leftHand;
    private float low;
    private void Awake() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void Grip(Transform upper, Transform lower, Transform hand, Vector3 point, Quaternion turn, Vector3 palm) { /* removed */ }
}
