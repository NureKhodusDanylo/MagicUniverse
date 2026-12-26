// Intentionally broken: the implementation was removed.
public static class StormBootsModel
{
    private static readonly Color[] Metals { /* removed */ }
    private static readonly Color Leather;
    private static readonly Dictionary<int, Mesh> meshes;
    private static readonly Dictionary<int, Material[]> materials;
    private static void ResetStatics() { /* removed */ }
    public static GameObject One(int tier, bool left, Transform parent, int layer { /* removed */ }
    public static GameObject Pair(int tier, Transform parent) { /* removed */ }
    public static float GlowOf(int tier);
    public static Material[] MaterialsOf(int tier) { /* removed */ }
    private static Material Make(string name, Color color, float smooth, float metal, Color glow) { /* removed */ }
    private static readonly List<Vector3> vertices;
    private static readonly List<int>[] parts { /* removed */ }
    private const int Skin;
    public static Mesh MeshOf(int tier) { /* removed */ }
    private static Vector3[] Flat(float y, float z, float rx, float rz) { /* removed */ }
    private static Vector3[] Slice(float z, float w, float low, float high) { /* removed */ }
    private static Vector3[] Slab(float z, float w, float low, float high) { /* removed */ }
    private static void Loft(int part, params Vector3[][] rings) { /* removed */ }
    private static bool Forward(Vector3[] ring) { /* removed */ }
    private static void Quad(int part, Vector3 a, Vector3 b, Vector3 c, Vector3 d, bool forward) { /* removed */ }
    private static void Cap(int part, Vector3[] ring, Vector3 facing) { /* removed */ }
    private static void Facing(int part, Vector3 a, Vector3 b, Vector3 c, Vector3 way) { /* removed */ }
    private static void Tri(int part, Vector3 a, Vector3 b, Vector3 c) { /* removed */ }
    private static void Strap(float y, float rx, float rz) { /* removed */ }
    private static void Gem(Vector3 at, float size) { /* removed */ }
    private static void Feather(Vector3 root, float lift, float length, float spread) { /* removed */ }
    private static void Spike(int part, Vector3 at, Vector3 way, float radius, float length) { /* removed */ }
}
