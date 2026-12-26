// Intentionally broken: the implementation was removed.
public sealed class SapphireBiome : MonoBehaviour
{
    public const int Biome;
    private const float FireCell;
    private const int Seed;
    private const float FillSeconds;
    public const float EmberSeconds;
    private static readonly HashSet<Vector2Int> litFires;
    public static readonly List<IcePatch> Patches;
    public static readonly List<Campfire> Fires;
    public static int LitFires { /* removed */ }
    public static float Frost { /* removed */ }
    public static bool Here { /* removed */ }
    public static bool MageOnIce { /* removed */ }
    public static bool MageWarm { /* removed */ }
    public static float Ember { /* removed */ }
    public static float? FrostOverride { /* removed */ }
    public static float? EmberOverride { /* removed */ }
    public static SapphireBiome Instance { /* removed */ }
    private readonly Dictionary<Vector2Int, Campfire> fires;
    private readonly Dictionary<Vector2Int, IcePatch> ice;
    private readonly HashSet<Vector2Int> rejected;
    private readonly List<Vector2Int> far;
    private readonly HashSet<EnemyStateManager> sliding;
    private readonly object speedKey;
    private Transform mage;
    private ParticleSystem shavings;
    private float nextBuild, nextEnemyCheck, frostBite;
    private Transform carried;
    private Light carriedLight;
    private static readonly Color Icy;
    public static void ResetRun();
    private static void ResetStatics() { /* removed */ }
    private static void RegisterSceneBinding() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Bootstrap() { /* removed */ }
    private void OnEnable();
    private void OnDisable() { /* removed */ }
    public static bool InSapphire(Vector3 point);
    private void Start() { /* removed */ }
    private void Update() { /* removed */ }
    private void PlaceFires() { /* removed */ }
    private void PlaceIce() { /* removed */ }
    private static Vector2Int Tag(Vector2Int cell);
    private void Drop<T>(Dictionary<Vector2Int, T> built, float cellSize, System.Action<T> forget) where T : Component { /* removed */ }
    public static bool IceSpec(Vector2Int cell, out Vector3 centre, out float radius) { /* removed */ }
    public static bool OnIceSpec(Vector3 point, float margin) { /* removed */ }
    public static bool Reserved(Vector3 point) { /* removed */ }
    private static Vector2Int Cell(Vector3 point, float size);
    private static Vector3 Spot(Vector2Int cell, float size, int salt);
    private static bool? Steep(Vector3 spot, float radius, float tolerance) { /* removed */ }
    private static bool Crowded(Vector3 spot, float radius) { /* removed */ }
    private void OnIgnited(Campfire fire) { /* removed */ }
    public void LightAround(float radius) { /* removed */ }
    private static bool OnIce(Vector3 point) { /* removed */ }
    private void UpdateIce() { /* removed */ }
    private void UpdateCold() { /* removed */ }
    private void UpdateEnemies() { /* removed */ }
    private static void Release(EnemyStateManager manager) { /* removed */ }
    private void UpdateEmber() { /* removed */ }
    private Transform CarriedFlame() { /* removed */ }
    public Campfire NearestFire(out float metres) { /* removed */ }
}
public sealed class BiomeKitSpin : MonoBehaviour
{
    private void Update();
}
