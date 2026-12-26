// Intentionally broken: the implementation was removed.
public sealed class BorderVeil : MonoBehaviour
{
    private const int Columns;
    private const float HalfArc;
    public static float Severity { /* removed */ }
    public static int BeyondGap { /* removed */ }
    public static float ToBorder { /* removed */ }
    private Mesh mesh;
    private Material material;
    private MeshRenderer view;
    private ParticleSystem sparks;
    private AudioSource rumble;
    private Light flash;
    private readonly Vector3[] vertices;
    private readonly Vector2[] uv;
    private readonly Color[] colors;
    private float border;
    private int beyond, lastBeyond;
    private Color tint;
    private static void ResetStatics() { /* removed */ }
    public static float SeverityFor(int location);
    private void OnEnable();
    private void OnDisable();
    private void OnDestroy() { /* removed */ }
    private void Update() { /* removed */ }
    private void Hide() { /* removed */ }
    private void Measure(Transform mage) { /* removed */ }
    private Vector3 Point(float u, float beyond) { /* removed */ }
    private void Shape() { /* removed */ }
    private static float Ground(Vector3 p) { /* removed */ }
    private void Paint(float dt) { /* removed */ }
    private void Bolts(Transform mage) { /* removed */ }
    private void OnBroken(int location) { /* removed */ }
    private void Open(Transform mage) { /* removed */ }
    private void Build() { /* removed */ }
}
