// Intentionally broken: the implementation was removed.
public sealed class AmethystFlora : MonoBehaviour
{
    public enum Kind { /* removed */ }
    public static readonly List<AmethystFlora> All;
    private const int Seed;
    private const int GiantsPerThousand;
    public Kind kind;
    public bool giant;
    public Vector3 crown;
    public float crownRadius, crownHeight;
    public float debt;
    public MeshFilter leafFilter;
    private static Material stillLeaves;
    private static void ResetStatics();
    private void OnEnable();
    private void OnDisable();
    private static Kind? KindOf(string prefab) { /* removed */ }
    public static void Dress(GameObject instance, GameObject prefab) { /* removed */ }
    public static float Clear(Vector3 from, Vector3 to) { /* removed */ }
    private static bool Measure(GameObject instance, out Bounds bounds) { /* removed */ }
    private static bool Walkable(GameObject instance, AmethystFlora flora) { /* removed */ }
    public static bool Landing(Vector3 foot, out Vector3 landing, out float through);
    public static float Ceiling(Vector3 foot);
    private static void Trunk(GameObject instance, Bounds bounds) { /* removed */ }
}
