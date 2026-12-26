// Intentionally broken: the implementation was removed.
public struct HudCost
{
    public HudIcon icon;
    public Color color;
    public string text;
    public bool met;
    public HudCost(HudIcon icon, Color color, int amount, int have) { /* removed */ }
    public HudCost(HudIcon icon, Color color, string text, bool met { /* removed */ }
}
public sealed class InteractPrompt : MonoBehaviour
{
    public struct Choice
    {
        public string key;
        public HudIcon icon;
        public Color color;
        public HudCost[] costs;
        public bool locked;
    }
    private const float Medal;
    private static readonly Color Short;
    private static InteractPrompt instance;
    private static Choice[] wanted;
    private static Vector3 wantedAt;
    private static float wantedDistance;
    private static int wantedFrame;
    private HudLayer layer;
    private RectTransform root;
    private readonly List<RectTransform> keys;
    private string drawn;
    private float appeared;
    private static void ResetStatics() { /* removed */ }
    public static Choice Use(HudIcon icon, Color color, params HudCost[] costs) { /* removed */ }
    public static Choice Locked(HudIcon icon, Color color, params HudCost[] costs) { /* removed */ }
    public static void Show(Vector3 world, params Choice[] choices) { /* removed */ }
    private void Awake() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private bool drawnFresh;
    private static string Sign(Choice[] choices) { /* removed */ }
    private void Build(Choice[] choices, string sign) { /* removed */ }
    private static float Width(HudCost cost);
}
