// Intentionally broken: the implementation was removed.
public sealed class PinkBubblePopulation : MonoBehaviour
{
    public GameObject bubblePrefab;
    public GenerateEnvironmental source;
    public DayNightCycleController cycle;
    public int maximumBubbles;
    public float radius;
    public const float CellSize;
    private readonly Dictionary<Vector2Int,PinkBubbleLantern> live;
    private readonly List<Vector2Int> stale;
    private readonly List<PinkBubbleLantern> nearest;
    private Camera viewCamera;
    private float nextScan;
    public int LiveCount;
    public IEnumerable<PinkBubbleLantern> Lanterns;
    public static float NightWeight(float hour) { /* removed */ }
    public static bool IsPink(Vector3 p,GenerateEnvironmental settings) { /* removed */ }
    public static uint Hash(int x,int z) { /* removed */ }
    private void Update() { /* removed */ }
    private void Scan(Vector3 player,float night) { /* removed */ }
    private void Clear() { /* removed */ }
    private void OnDisable();
}
