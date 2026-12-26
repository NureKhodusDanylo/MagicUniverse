// Intentionally broken: the implementation was removed.
public class OrbCaster : MonoBehaviour
{
    private LaserWeapon weapon;
    private Animator animator;
    private Transform orb;
    public string castState;
    public Color inner;
    public Color outer;
    public Color lightColor;
    public float fullSize;
    public float chestPitch;
    public float armPitch;
    public float headPitch;
    public float shove;
    public float settle;
    private Transform leftHand, rightHand, chest, spine, head, leftArm, rightArm, body;
    private Transform core, ringA, ringB;
    private ParticleSystem swirl, inflow, burst;
    private LineRenderer leftArc, rightArc;
    private Light glow;
    private Vector3 bodyRest;
    private float presence, height;
    private bool wasCasting;
    private static Shader shader;
    private void Awake() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void Fire();
    private void LateUpdate() { /* removed */ }
    private void Show(bool visible) { /* removed */ }
    private void Crackle(float size, float charge) { /* removed */ }
    private void Strike(LineRenderer arc, Vector3 from, float size, float charge) { /* removed */ }
    private void Kick(float sinceShot) { /* removed */ }
    private static Vector3 Flat(Vector3 v) { /* removed */ }
    private static void Bend(Transform bone, Vector3 axis, float degrees) { /* removed */ }
    private Transform Blob(string name, Color color, Mesh mesh) { /* removed */ }
    private void Configure() { /* removed */ }
    private ParticleSystem Particles(string name, Color color, bool local) { /* removed */ }
    private LineRenderer Arc(string name) { /* removed */ }
    private static Material Glow(string name, Color color) { /* removed */ }
}
