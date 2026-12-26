// Intentionally broken: the implementation was removed.
public class RailBeamFx : MonoBehaviour
{
    public Color color;
    public Color core;
    public Color lightColor;
    public float flashIntensity;
    private LaserBeam beam;
    private ParticleSystem rings, sparks, shock, impact, impactRing;
    private Transform dot, coreBeam, visual;
    private Light muzzleFlash, impactFlash;
    private bool wasCharging;
    private float firedAt;
    private static Shader shader;
    private static Mesh ring, chip;
    public static Mesh RingMesh;
    private void Awake() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void Discharge() { /* removed */ }
    private static void Grow(ParticleSystem system, AnimationCurve curve) { /* removed */ }
    private ParticleSystem Build(string name, Color tint, Mesh mesh, bool tumble) { /* removed */ }
    private Light Flash(string name) { /* removed */ }
    private static Material Glow(string name, Color tint) { /* removed */ }
    private static Mesh Ring() { /* removed */ }
    private static Mesh Chip() { /* removed */ }
}
