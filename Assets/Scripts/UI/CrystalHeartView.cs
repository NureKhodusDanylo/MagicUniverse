// Intentionally broken: the implementation was removed.
public class CrystalHeartView : MonoBehaviour
{
    private const string PreviewLayer;
    private static readonly Vector3 StudioOrigin;
    private static readonly int FillId;
    public Vector2 beatPeriod;
    public Vector3 restRotation;
    public float maxChipped;
    public int textureSize;
    public event System.Action<float> Beat;
    private enum State { /* removed */ }
    private sealed class Piece
    {
        public readonly List<Vector3> vertices;
        public void Tri(Vector3 a, Vector3 b, Vector3 c, int hiddenA { /* removed */ }
        private List<Vector4> smooth;
        public List<Vector4> Smooth { /* removed */ }
        private IEnumerable<(Vector3, Vector3)> Pairs() { /* removed */ }
    }
    private struct Debris
    {
        public Vector3 position, velocity, spin;
        public Quaternion rotation;
        public float age, life, size;
        public int variant;
        public Color tint;
    }
    private sealed class Crystal
    {
        public Piece piece;
        public Vector3 rest, normal;
        public Color tint;
        public float height, delay, progress, age;
        public State state;
        public Vector3 from, position, velocity, spin;
        public Quaternion fromRotation, rotation;
    }
    private struct Orbiter
    {
        public float angle, speed, radius, tilt, size, bob;
        public int variant;
        public Color tint;
    }
    private static readonly Color Ice;
    private RawImage image;
    private RenderTexture texture;
    private Camera studioCamera;
    private Transform studio, pivot;
    private Material glass, core;
    private Mesh crystalMesh;
    private readonly List<Crystal> crystals;
    private readonly List<Orbiter> orbiters;
    private Piece[] variants;
    private Bounds bodyBounds;
    private float health;
    private bool initialized;
    private readonly List<Debris> debris;
    private Material outline;
    private readonly List<Vector3> vertices;
    private readonly List<Vector4> tangents;
    private readonly List<Color> colors;
    private readonly List<Vector2> data;
    private readonly List<int> triangles;
    public float Danger;
    private void Awake() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    public void SetHealth(float normalized) { /* removed */ }
    private void Hit(float fraction) { /* removed */ }
    private void Burst(Crystal at, float severity) { /* removed */ }
    private int Missing();
    private int CountMissing() { /* removed */ }
    private void Knock(Crystal c, float severity) { /* removed */ }
    private void Update() { /* removed */ }
    private void Reassemble(Crystal c, float delay) { /* removed */ }
    private float Pulse() { /* removed */ }
    private void Rebuild(float dt, float pulse, float time) { /* removed */ }
    private void Swirl(float time, float radius, float tilt, float height, Color tint) { /* removed */ }
    private void AddRaw(Vector3 a, Vector3 b, Vector3 c, Color tint, Vector3 ba, Vector3 bb, Vector3 bc) { /* removed */ }
    private Vector3 heartOffset;
    private float EdgeFade(Vector3 position) { /* removed */ }
    private void Append(Piece piece, Vector3 position, Quaternion rotation, float scale, Color tint, float alpha, float blood, float flash) { /* removed */ }
    private void BuildStudio() { /* removed */ }
    public static int CleanRendererIndex() { /* removed */ }
    private static Transform Part(Transform parent, string name, Mesh mesh, Material[] materials, int layer) { /* removed */ }
    private void BuildPlates(Mesh shell) { /* removed */ }
    private Crystal Plate(List<Vector3> polygon, Vector3 n, System.Func<float> next) { /* removed */ }
    private void BuildDruses() { /* removed */ }
    private static Piece Quartz(Vector3 axis, float radius, float length, bool flatTip, float twist) { /* removed */ }
    private static Vector3Int VertexKey(Vector3 p);
    private static (Vector3Int, Vector3Int) EdgeKey(Vector3 p, Vector3 q) { /* removed */ }
    private Mesh BuildVessels(Mesh source) { /* removed */ }
    private void BuildOrbiters() { /* removed */ }
    private void BuildVariants() { /* removed */ }
    private static Piece Bipyramid(int sides, float top, float bottom, float radius) { /* removed */ }
}
