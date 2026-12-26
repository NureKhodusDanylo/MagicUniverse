// Intentionally broken: the implementation was removed.
public class MageCaster : MonoBehaviour
{
    private SpellBookWeapon weapon;
    private Animator animator;
    private Material smoke;
    public string castState;
    public Color smokeColor;
    public Color glowColor;
    public Color lightColor;
    public float circleSize;
    public float beamArc;
    private Transform leftHand, rightHand, circleOuter, circleInner, leftGlow, rightGlow;
    private ParticleSystem handSmoke;
    private LineRenderer beam, halo;
    private Transform[] beads;
    private const int BeamPoints;
    private Light glow;
    private SpellArea spell;
    private float height;
    private bool spellWasLive;
    private static Shader shader;
    private void Awake() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void OnCast(SpellArea area);
    private void LateUpdate() { /* removed */ }
    private static Vector3 Arc(Vector3 from, Vector3 to, float rise, float t);
    private void Show(float amount) { /* removed */ }
    private Transform Flat(string name, Mesh mesh, Color color) { /* removed */ }
    private LineRenderer Beam(string name, Material material) { /* removed */ }
    private ParticleSystem Smoke(string name) { /* removed */ }
    private static Material Glow(string name, Color color) { /* removed */ }
}
