// Intentionally broken: the implementation was removed.
public static class HerbCatalog
{
    public enum Shape { /* removed */ }
    public static readonly string[] TierNames { /* removed */ }
    public sealed class Herb
    {
        public int biome, tier;
        public string name, lore;
        public Color color;
        public Shape shape;
        public string ItemId;
        public int Yield;
        public ShardType Element;
        public string Hex;
    }
    private static readonly Herb[] herbs { /* removed */ }
    public static IReadOnlyList<Herb> All;
    public static Herb Of(int biome);
    public static Herb Of(int biome, int tier);
    public static int Count(Herb herb);
    private static readonly Dictionary<PrimitiveType, Mesh> primitives;
    private static Mesh Primitive(PrimitiveType type) { /* removed */ }
    private static Transform Part(Transform parent, PrimitiveType type, Vector3 position, Vector3 scale, Quaternion rotation, Material material) { /* removed */ }
    private static Transform Kit(Transform parent, Mesh mesh, Vector3 position, Vector3 scale, Material material, Vector3 euler { /* removed */ }
    public static Transform CreateModel(Herb herb, Transform parent, System.Random rng) { /* removed */ }
    private static void Pose(Transform root, Herb herb, float turn, float growth) { /* removed */ }
    private static float Size(Herb herb, float growth);
    private static readonly Dictionary<Shape, float> reaches;
    public static float Footprint(Herb herb) { /* removed */ }
}
public sealed class HerbPlant : MonoBehaviour
{
    public const float PickRadius;
    public HerbCatalog.Herb Herb { /* removed */ }
    public string Key { /* removed */ }
    public bool Picked { /* removed */ }
    public Vector3 Head;
    private Transform model, ring;
    private float sway, yaw, headHeight;
    private readonly List<Renderer> parts;
    public static readonly HashSet<HerbPlant> Live;
    public static HerbPlant Grow(HerbCatalog.Herb herb, Vector3 at, string key, System.Random rng, Transform parent) { /* removed */ }
    private void OnEnable();
    private void Register() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void Dress() { /* removed */ }
    private void Update() { /* removed */ }
    public void Pick(Transform mage) { /* removed */ }
    private System.Collections.IEnumerator Wither(Transform mage) { /* removed */ }
}
public sealed class HerbPicker : MonoBehaviour
{
    private HerbPlant target;
    private void Update() { /* removed */ }
    private static bool NearStation(Vector3 at) { /* removed */ }
}
public sealed class HerbWorld : MonoBehaviour
{
    private const float CellSize;
    private const int Percent;
    private static readonly HashSet<string> picked;
    public static Transform Mage { /* removed */ }
    private readonly Dictionary<Vector2Int, GameObject> built;
    private readonly List<Vector2Int> far;
    private float nextCheck;
    public static void ResetRun();
    public static void MarkPicked(string key);
    public static bool WasPicked(string key);
    private static HerbCatalog.Herb Choose(int biome, int neighbour, System.Random rng) { /* removed */ }
    private static int Neighbour(Vector3 center, int biome) { /* removed */ }
    private static void RegisterSceneBinding() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Bootstrap() { /* removed */ }
    private void Awake();
    private void Update() { /* removed */ }
    private GameObject BuildCluster(Vector2Int cell, Vector3 center) { /* removed */ }
    private const float Snug;
    private static bool Place(Vector3 center, float reach, List<(Vector3 at, float reach)> taken, System.Random rng, ref float spread, out Vector3 at) { /* removed */ }
    public static bool Crowded(Vector3 at, float reach, List<(Vector3 at, float reach)> taken) { /* removed */ }
    private static Vector2Int Cell(Vector3 position);
    private static int Hash(Vector2Int cell, int salt) { /* removed */ }
    private static float Flat(Vector3 offset);
}
public static class HerbToast
{
    public static void Picked(HerbCatalog.Herb herb, int amount;
}
