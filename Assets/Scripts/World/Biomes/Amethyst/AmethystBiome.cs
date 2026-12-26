// Intentionally broken: the implementation was removed.
public sealed class AmethystBiome : MonoBehaviour
{
    public const int Biome;
    private const float TrapCell;
    private const int Seed;
    private const float EnemyLaunchHeight;
    private const float EnemyFallSpeed;
    public static readonly List<AirTrap> Traps;
    public static bool Here { /* removed */ }
    public static AmethystBiome Instance { /* removed */ }
    public static readonly Color Wind;
    private readonly Dictionary<Vector2Int, AirTrap> traps;
    private readonly HashSet<Vector2Int> rejected;
    private readonly List<Vector2Int> far;
    private readonly List<Thrown> thrown;
    private Transform mage;
    private float nextBuild, nextEnemyCheck;
    private struct Thrown
    {
        public Enemy enemy;
        public EnemyStateManager manager;
        public float since;
        public Vector3 spin;
    }
    private static void ResetStatics() { /* removed */ }
    private static void RegisterSceneBinding() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Bootstrap() { /* removed */ }
    private void OnEnable();
    private void OnDisable() { /* removed */ }
    public static bool InAmethyst(Vector3 point);
    private void Update() { /* removed */ }
    private void PlaceTraps() { /* removed */ }
    private static Vector2Int Cell(Vector3 point);
    private static Vector3 Spot(Vector2Int cell);
    public static bool? Steep(Vector3 spot, float radius, float tolerance) { /* removed */ }
    public static bool Crowded(Vector3 spot, float radius) { /* removed */ }
    public static AirTrap Nearest(Vector3 point) { /* removed */ }
    private void SpringUnderMage() { /* removed */ }
    private void SpringUnderEnemies() { /* removed */ }
    public void Pull(AirTrap trap) { /* removed */ }
    public void Throw(AirTrap trap) { /* removed */ }
    private void UpdateThrown() { /* removed */ }
}
