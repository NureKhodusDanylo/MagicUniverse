// Intentionally broken: the implementation was removed.
public sealed class LegendaryAltarWorld : MonoBehaviour
{
    private Transform player;
    private LegendaryAnvil anvil;
    private readonly List<(int location, Vector3 point)> pending;
    private float nextCheck;
    public static LegendaryAltarWorld Instance { /* removed */ }
    public static Vector3? ReturnPoint { /* removed */ }
    private static void RegisterSceneBinding() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Bootstrap() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void OnLocationEntered(int location, int biome, bool firstVisit) { /* removed */ }
    private Vector3 AltarPoint(int location) { /* removed */ }
    private void Update() { /* removed */ }
    public Vector3 AnvilPoint;
    public void Teleport(Vector3 target) { /* removed */ }
    private static IEnumerator Carry(Transform root, Vector3 target) { /* removed */ }
    private static void Place(Transform root, Rigidbody[] bodies, Vector3 at) { /* removed */ }
    public static float Flat(Vector3 offset);
    private static Shader lit;
    public static Material Glow(Color color, float emission) { /* removed */ }
    public static GameObject Part(PrimitiveType type, Transform parent, Vector3 position, Vector3 scale, Material material, bool solid { /* removed */ }
    public static LineRenderer Beam(Transform parent, Color color, float height, float width) { /* removed */ }
    public static bool WindowOpen;
}
public sealed class LegendaryAltar : MonoBehaviour
{
    private enum State { /* removed */ }
    public const float UseRadius;
    private static readonly Color Amber;
    private int location, ring, loop;
    private State state;
    private Transform player, shard;
    private LineRenderer beam;
    private readonly List<Enemy> trial;
    private bool launched;
    private float awaySince;
    public static readonly HashSet<LegendaryAltar> All;
    public bool Won;
    public bool InTrial;
    public static bool IsTrialEnemy(Enemy enemy) { /* removed */ }
    private void OnEnable();
    private void OnDisable();
    public void Interact() { /* removed */ }
    public static LegendaryAltar Build(Vector3 at, int location) { /* removed */ }
    private void Update() { /* removed */ }
    private void Begin() { /* removed */ }
    private void Fail() { /* removed */ }
    private void Win() { /* removed */ }
}
