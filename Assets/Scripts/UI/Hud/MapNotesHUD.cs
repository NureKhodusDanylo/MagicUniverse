// Intentionally broken: the implementation was removed.
public sealed class MapNotesHUD : MonoBehaviour
{
    private const float CentreX;
    private static MapNotesHUD instance;
    private static bool mapWasOpen;
    private HudLayer layer;
    private RectTransform row, sign;
    private readonly HudGlyph[] skulls;
    private TMP_Text distance;
    private HudKey key;
    private string drawn;
    private static void ResetStatics() { /* removed */ }
    public static void Show(int gap, MapSymbolGraphic.Kind? target, Color color, float metres, bool mapOpen) { /* removed */ }
    private void Awake() { /* removed */ }
    private void Set(int gap, MapSymbolGraphic.Kind? target, Color color, float metres) { /* removed */ }
}
