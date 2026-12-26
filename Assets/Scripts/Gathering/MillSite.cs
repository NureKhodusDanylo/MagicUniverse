// Intentionally broken: the implementation was removed.
public sealed class MillSite : MonoBehaviour
{
    public const float Radius;
    private static readonly Color Gold;
    public static readonly HashSet<MillSite> All;
    private static GameObject model;
    private Transform sails, millstone, runner, runeRing;
    private Light lamp;
    private Transform player;
    private float spin;
    public Vector3 StonePosition;
    public static MillSite Build(Vector3 at, int seed) { /* removed */ }
    private void OnEnable();
    private void OnDisable();
    private void OnDestroy();
    private void Compose() { /* removed */ }
    public void Grind(Color color) { /* removed */ }
    private void Update() { /* removed */ }
}
public sealed class MillWorld : MonoBehaviour
{
    private const float CellSize;
    private const int Percent;
    private readonly Dictionary<Vector2Int, MillSite> built;
    private readonly List<Vector2Int> far;
    private static readonly Vector2Int StarterCell;
    private Vector3? starter;
    private Transform player;
    private float nextCheck;
    private static void RegisterSceneBinding() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Bootstrap() { /* removed */ }
    public static MillSite SpawnNear(Transform mage) { /* removed */ }
    private void Update() { /* removed */ }
    private readonly Dictionary<Vector2Int, MillSite> dense;
    private void PlaceDense() { /* removed */ }
    private static int Hash(Vector2Int cell, int salt) { /* removed */ }
    private static float Flat(Vector3 offset);
}
