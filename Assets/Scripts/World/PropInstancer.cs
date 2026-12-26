// Intentionally broken: the implementation was removed.
namespace MagicUniverse.World
{
    public sealed class PropInstancer : MonoBehaviour
    {
        private const float CellSize;
        private const float ShadowMinSize;
        private const float FineMaxSize;
        private const int MaxPerCall;
        public static PropInstancer Instance { /* removed */ }
        public static bool Enabled;
        private sealed class Part
        {
            public MeshRenderer renderer;
            public Mesh mesh;
            public int submesh;
            public Material material;
        }
        private sealed class Prop
        {
            public GameObject go;
            public List<Part> parts;
            public LODGroup lod;
            public Vector2Int cell;
            public bool taken;
            public float size;
            public float cullHeight;
            public Vector3 center;
        }
        private sealed class Batch
        {
            public Mesh mesh;
            public int submesh;
            public RenderParams parameters;
            public readonly List<Matrix4x4> matrices;
            public readonly List<Prop> owners;
            public readonly List<Vector4> spheres;
            public bool shadows;
            public Matrix4x4[] visible;
            public int visibleCount;
            public Bounds bounds;
        }
        private sealed class Cell
        {
            public readonly List<Prop> props;
            public readonly List<Batch> batches;
            public bool dirty;
            public Bounds bounds;
        }
        private readonly Dictionary<int, Prop> props;
        private readonly Dictionary<Vector2Int, Cell> cells;
        private readonly Dictionary<Material, Material> instancedMaterials;
        private readonly List<int> gone;
        private readonly Plane[] frustum;
        private Transform world;
        private float nextSweep, nextVisibility;
        private bool wasEnabled;
        public int TakenProps { /* removed */ }
        public int BatchCount { /* removed */ }
        public int DrawnInstances { /* removed */ }
        public float CostMs { /* removed */ }
        private readonly System.Diagnostics.Stopwatch watch;
        private static void Register() { /* removed */ }
        private static void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode);
        private static void Bootstrap() { /* removed */ }
        private void Awake() { /* removed */ }
        private void OnDestroy() { /* removed */ }
        private void Update() { /* removed */ }
        private void Tick() { /* removed */ }
        private void Sweep() { /* removed */ }
        private static bool Settled(GameObject go) { /* removed */ }
        private void Take(Prop prop) { /* removed */ }
        public void Exclude(GameObject go) { /* removed */ }
        public void Readmit(GameObject go) { /* removed */ }
        private void Release(Prop prop) { /* removed */ }
        private void MarkDirty(Prop prop) { /* removed */ }
        private bool Describe(Prop prop) { /* removed */ }
        private static bool Instanceable(Shader shader) { /* removed */ }
        private static Vector2Int CellOf(Vector3 position);
        private void Rebuild(Cell cell) { /* removed */ }
        private static Bounds WorldBounds(Bounds local, Matrix4x4 matrix) { /* removed */ }
        private Material Instanced(Material source) { /* removed */ }
        private void UpdateVisibility(Camera camera) { /* removed */ }
        private bool InView(Vector3 center, float radius) { /* removed */ }
        private void Draw(Camera camera) { /* removed */ }
    }
}
