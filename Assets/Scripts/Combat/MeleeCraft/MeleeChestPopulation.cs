// Intentionally broken: the implementation was removed.
public sealed class MeleeChestPopulation : MonoBehaviour
{
    private readonly Dictionary<Vector2Int, MeleeLootChest> live;
    private readonly List<Vector2Int> stale;
    private GenerateEnvironmental source;
    private float nextScan;
    public int LiveCount;
    public IEnumerable<MeleeLootChest> Chests;
    private static void RegisterSceneBinding() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Bootstrap() { /* removed */ }
    private void Update() { /* removed */ }
    private void Scan(Vector3 player, MeleeLootSettings loot) { /* removed */ }
    private void TryPlace(Vector2Int cellKey, Vector3 player, MeleeLootSettings loot) { /* removed */ }
    private static float Flat(Vector3 v);
    private void Clear() { /* removed */ }
    private void OnDisable();
}
