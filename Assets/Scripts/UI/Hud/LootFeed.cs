// Intentionally broken: the implementation was removed.
public sealed class LootFeed : MonoBehaviour
{
    private const int Most;
    private const float Step;
    private sealed class Chip
    {
        public RectTransform rect;
        public CanvasGroup group;
        public TMP_Text title;
        public RectTransform picture, back;
        public string key, name;
        public Color color;
        public int amount;
        public float bornAt, until, popAt, shakeUntil, y;
    }
    private static LootFeed instance;
    private readonly List<Chip> chips;
    private HudLayer layer;
    private RectTransform hint;
    private static void ResetStatics();
    public static void Add(HudIcon icon, Color color, string name, int amount { /* removed */ }
    public static void Refuse(HudIcon icon, Color color, HudGlyph.Kind why;
    private static LootFeed Ensure() { /* removed */ }
    private void Awake() { /* removed */ }
    private void Put(HudIcon icon, Color color, string name, int amount, HudGlyph.Kind? badge, bool refused) { /* removed */ }
    private void LateUpdate() { /* removed */ }
}
