// Intentionally broken: the implementation was removed.
public static class BiomeFeatures
{
    public const int Ruby;
    public static float ChestChance(int biome, float baseChance);
    public static int MaxChests(int biome, int baseCount);
    public static int HerbPercent(int biome, int basePercent);
    public static int HerbClusterSize(int biome, System.Random rng);
    public static bool DenseMills(int biome);
    public const float DenseMillCell;
    public const int DenseMillPercent;
    public static bool HasFireVents(int biome);
}
public sealed class FireVentWorld : MonoBehaviour
{
    private const float CellSize;
    private const int Percent;
    private readonly Dictionary<Vector2Int, FireVent> built;
    private readonly List<Vector2Int> far;
    private Transform mage;
    private float nextCheck;
    private static void RegisterSceneBinding() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Bootstrap() { /* removed */ }
    private void Update() { /* removed */ }
    private static bool Crowded(Vector3 spot) { /* removed */ }
    private static float Flat(Vector3 v);
    private static int Hash(Vector2Int cell, int salt) { /* removed */ }
}
public sealed class FireVent : MonoBehaviour
{
    public const float Radius;
    private static readonly Color Fire;
    private enum Phase { /* removed */ }
    private Phase phase;
    private float nextAt;
    private int level;
    private Light glow;
    private Renderer crack;
    private MaterialPropertyBlock block;
    private System.Random rng;
    private static readonly Collider[] hits;
    public static FireVent Build(Vector3 at, int seed) { /* removed */ }
    public static float DamageAt(int level);
    private void Update() { /* removed */ }
    private void Tint(float strength) { /* removed */ }
    private void Erupt() { /* removed */ }
}
