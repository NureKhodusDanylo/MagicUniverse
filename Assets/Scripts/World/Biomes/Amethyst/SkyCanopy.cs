// Intentionally broken: the implementation was removed.
public sealed class SkyCanopy : MonoBehaviour
{
    private const float SurveyRadius;
    private const float MaxRise;
    private const float Headroom;
    public const float PadDepth;
    public static readonly List<SkyCanopy> All;
    private AmethystFlora flora;
    private MeshCollider floor;
    private Mesh floorMesh;
    private AirTrap entrance;
    private bool surveyed;
    private float surveyAt;
    private int tries;
    private sealed class Pad
    {
        public readonly Dictionary<Vector2Int, Vector3> cells;
        public float height;
        public Vector3 middle;
        public bool reached;
        public List<Vector3> Inner() { /* removed */ }
    }
    private static void ResetStatics() { /* removed */ }
    private void OnEnable();
    private void OnDisable();
    private void Start() { /* removed */ }
    private static CollisionDetectionMode? mageDetection;
    private static SkyCanopy holding;
    private void Update() { /* removed */ }
    private void Guard() { /* removed */ }
    private void FixedUpdate() { /* removed */ }
    private static void Release(Rigidbody body) { /* removed */ }
    private bool Survey() { /* removed */ }
    private static List<Pad> FindPads(MeshCollider leaves) { /* removed */ }
    private void BuildFloor(List<Pad> pads) { /* removed */ }
    private int LayWayUp(List<Pad> pads) { /* removed */ }
    private void BuildEntrance(List<Pad> pads) { /* removed */ }
    private bool LowestTop(Vector3 foot, out float top) { /* removed */ }
    public static bool Landing(Vector3 foot, out Vector3 landing, out float through) { /* removed */ }
    public static float Ceiling(Vector3 foot) { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private static Vector3 Nearest(List<Vector3> points, Vector3 to) { /* removed */ }
    private static bool Near(Pad a, Pad b, float gap, float rise) { /* removed */ }
}
