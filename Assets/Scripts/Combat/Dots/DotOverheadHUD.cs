// Intentionally broken: the implementation was removed.
public sealed class DotOverheadHUD : MonoBehaviour
{
    private const float ChipSize;
    private sealed class Chip
    {
        public RectTransform rect, bar;
        public Image back, fill, corner;
        public TMP_Text glyph, stacks;
    }
    private sealed class Widget
    {
        public RectTransform rect;
        public TMP_Text flash, state, reaction;
        public readonly List<Chip> chips;
        public readonly List<TMP_Text> arrows;
    }
    private static DotOverheadHUD instance;
    private readonly Dictionary<DotHost, Widget> widgets;
    private readonly List<DotHost> gone;
    private readonly List<DotInstance> live;
    private RectTransform canvasRect;
    private static void ResetStatics();
    public static void Ensure() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void Fill(DotHost host, Widget widget) { /* removed */ }
    private Widget CreateWidget() { /* removed */ }
    private static Chip CreateChip(RectTransform parent) { /* removed */ }
    private static RectTransform Rect(string name, Transform parent, float width, float height) { /* removed */ }
    private static TMP_Text Text(RectTransform parent, string value, float size, Color color) { /* removed */ }
}
