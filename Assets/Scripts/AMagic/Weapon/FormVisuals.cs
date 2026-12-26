// Intentionally broken: the implementation was removed.
public static class FormVisuals
{
    private const float BodySize;
    private static readonly Dictionary<string, Material> materials;
    private static readonly Dictionary<Mesh, Mesh> edgeMeshes;
    private static Mesh ring, dashedRing, crystal;
    public static GameObject Create(GameObject prefab, ShardType type, Vector3 position, Quaternion rotation) { /* removed */ }
    public static GameObject CreatePicture(GameObject prefab, ShardType type) { /* removed */ }
    public static Color PictureBack(ShardType type);
    public static void SetHighlighted(GameObject form, bool highlighted) { /* removed */ }
    private static Transform Part(string name, Transform parent, Mesh mesh, Material material) { /* removed */ }
    private static void Fit(Transform body, Mesh mesh) { /* removed */ }
    internal static Material Glass(ShardType type) { /* removed */ }
    private static Material Material(string key, Color color, float emission) { /* removed */ }
    internal static Material Additive(string key, Color color) { /* removed */ }
    internal static Mesh Crystal() { /* removed */ }
    private static Mesh Edges(Mesh source, Matrix4x4 place) { /* removed */ }
    private static void Beam(Vector3 from, Vector3 to, float width, List<Vector3> vertices, List<int> indices) { /* removed */ }
    internal static Mesh Ring(bool dashed) { /* removed */ }
    internal static ParticleSystem Particles(string name, Transform root, int max, float rate, Material material { /* removed */ }
    internal static void Warm(ParticleSystem ps) { /* removed */ }
    internal static void Halo(Transform root, Color color) { /* removed */ }
    internal static void Fire(Transform root, Color color) { /* removed */ }
    internal static void Water(Transform root, Color color) { /* removed */ }
    internal static void Air(Transform root, Color color) { /* removed */ }
    internal static void Earth(Transform root, Color color) { /* removed */ }
}
public sealed class FormAura : MonoBehaviour
{
    public bool highlighted;
    private Transform core, ringA, ringB;
    private Light formLight;
    private float glow, phase;
    private Vector3 coreScale;
    public void Bind(Transform core, Transform ringA, Transform ringB, Light light, ShardType type) { /* removed */ }
    private void LateUpdate() { /* removed */ }
}
