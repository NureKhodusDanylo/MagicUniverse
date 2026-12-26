// Intentionally broken: the implementation was removed.
public sealed class CrystalFrostView : MonoBehaviour
{
    private const string PreviewLayer;
    private static readonly Vector3 StudioOrigin;
    private static readonly Color Fire;
    public int textureSize;
    private sealed class Piece
    {
        public readonly List<Vector3> vertices;
    }
    private struct Shard
    {
        public Vector3 direction;
        public float length, width, threshold, spin;
        public int variant;
    }
    private RawImage image;
    private RenderTexture texture;
    private Camera studioCamera;
    private Transform studio;
    private Material glass, outline;
    private Mesh mesh;
    private Piece spike, gem;
    private readonly List<Shard> shards;
    private readonly List<Vector3> vertices;
    private readonly List<Vector4> tangents;
    private readonly List<Color> colors;
    private readonly List<Vector2> data;
    private readonly List<int> triangles;
    private float frost, warm, ember, shownFrost, shownWarm, flare;
    private void Awake() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    public void Set(float frostLevel, bool byFire, float carried) { /* removed */ }
    private void Update() { /* removed */ }
    private void Rebuild(float time) { /* removed */ }
    private void Append(Piece piece, Vector3 position, Quaternion rotation, Vector3 scale, Color tint, float alpha) { /* removed */ }
    private static Piece Gem() { /* removed */ }
    private static Piece Spike() { /* removed */ }
    private static void Tri(Piece piece, Vector3 a, Vector3 b, Vector3 c) { /* removed */ }
    private void BuildShards() { /* removed */ }
    private void BuildStudio() { /* removed */ }
}
