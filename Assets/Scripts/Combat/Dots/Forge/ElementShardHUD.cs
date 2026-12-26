// Intentionally broken: the implementation was removed.
public sealed class ElementShardHUD : MonoBehaviour
{
    public const float Left;
    private const float Crystal;
    private sealed class Entry
    {
        public RectTransform rect;
        public RawImage picture;
        public TMP_Text count;
        public int shown;
        public float popAt;
        public Color color;
        public float x;
    }
    private static ElementShardHUD instance;
    private static Material silhouette;
    public static void Deny(ShardType type) { /* removed */ }
    public static Vector2 ScreenPoint(ShardType type);
    public static string Short(int count);
    public static Material Silhouette { /* removed */ }
    private readonly Dictionary<ShardType, Entry> entries;
    private static void RegisterSceneBinding() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Bootstrap() { /* removed */ }
    private void Start() { /* removed */ }
    private static Entry Create(RectTransform row, ShardType type, int index) { /* removed */ }
    private void LateUpdate() { /* removed */ }
}
