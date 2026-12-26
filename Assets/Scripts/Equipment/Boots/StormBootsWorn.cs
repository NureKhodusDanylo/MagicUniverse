// Intentionally broken: the implementation was removed.
public sealed class StormBootsWorn : MonoBehaviour
{
    private static readonly Vector3 Ankle;
    private sealed class Foot
    {
        public bool left;
        public Transform bone, toe;
        public Vector3 at;
        public Quaternion turn;
        public GameObject boot;
        public float punchAt;
    }
    private static StormBootsWorn instance;
    private readonly Foot leftFoot { /* removed */ }
    private Transform mage;
    private int worn;
    private float stillSince;
    private bool measured;
    private ParticleSystem sparks;
    public static Transform Figure { /* removed */ }
    public static Animator Body { /* removed */ }
    public static bool Ready;
    public static int Layer { /* removed */ }
    public static float Size;
    private void Awake();
    private static void ResetStatics() { /* removed */ }
    public static void Place(bool left, out Vector3 position, out Quaternion rotation) { /* removed */ }
    public static void Bare() { /* removed */ }
    public static void Snap(int tier, bool left) { /* removed */ }
    private void PutOn(Foot foot, int tier) { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void Punch(Foot foot) { /* removed */ }
    private void Find() { /* removed */ }
    private void Measure() { /* removed */ }
    private void Burn() { /* removed */ }
}
