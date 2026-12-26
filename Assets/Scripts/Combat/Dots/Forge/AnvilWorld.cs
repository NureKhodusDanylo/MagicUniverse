// Intentionally broken: the implementation was removed.
public sealed class AnvilWorld : MonoBehaviour
{
    public const float CellSize;
    private const int Percent;
    private readonly Dictionary<Vector2Int, AnvilGlade> built;
    private readonly List<Vector2Int> far;
    private Transform player;
    private static readonly Vector2Int StarterCell;
    private Vector3? starter;
    private float nextCheck;
    private static void RegisterSceneBinding() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Bootstrap() { /* removed */ }
    public static AnvilGlade SpawnNear(Transform mage) { /* removed */ }
    private void Update() { /* removed */ }
    private static Vector2Int Cell(Vector3 position);
    private static bool HasAnvil(Vector2Int cell, out Vector3 spot) { /* removed */ }
    private static int Hash(Vector2Int cell, int salt) { /* removed */ }
    private static float Flat(Vector3 offset);
    public static bool TryGround(float x, float z, out float y) { /* removed */ }
}
