// Intentionally broken: the implementation was removed.
public sealed class AnvilGlade : MonoBehaviour
{
    public const float Radius;
    private static readonly Color Gold;
    public static readonly HashSet<AnvilGlade> All;
    private readonly List<Transform> crystals;
    private Transform anvilTop, player;
    private Light forgeLight;
    private float nextStrike, nextClear, seed;
    public static AnvilGlade Build(Vector3 center, int seedValue) { /* removed */ }
    private void OnEnable();
    private void OnDisable();
    private void OnDestroy();
    private void Compose(System.Random rng) { /* removed */ }
    private void ClearProps() { /* removed */ }
    private void BuildLawn(System.Random rng) { /* removed */ }
    private static SO_GrassSettings gladeStyle;
    private void BuildGrass(System.Random rng) { /* removed */ }
    private GrassData Tuft(Vector3 local, float width, float height, Color color) { /* removed */ }
    private static Color ElementTint(float angle) { /* removed */ }
    private static SO_GrassSettings GladeGrassStyle(out int layer) { /* removed */ }
    private void BuildStones(System.Random rng) { /* removed */ }
    private void BuildDais() { /* removed */ }
    private void BuildAnvil() { /* removed */ }
    private void BuildCrystals() { /* removed */ }
    private void BuildBeam() { /* removed */ }
    private void Update() { /* removed */ }
    private Vector3 Ground(Vector3 local) { /* removed */ }
    private Transform Box(string name, Vector3 local, Vector3 size, Color color, float glow);
    private Transform Ball(string name, Vector3 local, Vector3 size, Color color, float glow);
    private Transform Cylinder(string name, Vector3 local, Vector3 size, Color color, float glow);
    private Transform Shape(PrimitiveType type, string name, Vector3 local, Vector3 size, Color color, float glow) { /* removed */ }
    private void Piece(string name, Mesh mesh, Material material) { /* removed */ }
    private Light Light(string name, Vector3 local, Color color, float range, float intensity) { /* removed */ }
    private static Material vertexColor;
    private static Material VertexColorMaterial() { /* removed */ }
}
