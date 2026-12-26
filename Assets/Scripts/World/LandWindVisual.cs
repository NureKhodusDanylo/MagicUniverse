// Intentionally broken: the implementation was removed.
public sealed class LandWindVisual : MonoBehaviour
{
    private const int Ribbons;
    private const float Length;
    private const float BreathFrom;
    private readonly List<Terrain> terrains;
    private Transform mage, figure;
    private MeshRenderer stream, front, ward;
    private Material streamMaterial, frontMaterial, wardMaterial;
    private Mesh frontMesh;
    private ParticleSystem sparks, dust;
    private readonly Vector3[] frontVertices;
    private float power, travel, along, cross, flow, ground, seed, lastHit;
    private Vector3 lastMage, gustOrigin, gustDir;
    private Vector2 slope;
    private Color tint;
    private bool broken;
    private void OnDisable();
    private void OnDestroy() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void Shatter(float since) { /* removed */ }
    private void Stream(Vector3 at, Vector3 wind, Vector3 side) { /* removed */ }
    private void Front(Vector3 at, Vector3 wind) { /* removed */ }
    private void Ward(Vector3 at) { /* removed */ }
    private void Feet(Vector3 at, Vector3 wind, float dt) { /* removed */ }
    private void Lean(Vector3 wind, float dt) { /* removed */ }
    private void Rest() { /* removed */ }
    private float Ground(Vector3 p, float otherwise) { /* removed */ }
    private void Build() { /* removed */ }
    private MeshRenderer Make(string title, Mesh mesh, string shader, out Material material) { /* removed */ }
    private static Mesh StreamMesh() { /* removed */ }
    private static Mesh WardMesh() { /* removed */ }
    private Mesh FrontMesh() { /* removed */ }
}
