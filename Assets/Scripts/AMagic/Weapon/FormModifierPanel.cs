// Intentionally broken: the implementation was removed.
public sealed class FormModifierPanel : MonoBehaviour
{
    private const float Width;
    private static readonly Color LockedColor;
    public enum RowState { /* removed */ }
    public enum Refusal { /* removed */ }
    private sealed class Row
    {
        public RectTransform rect;
        public ArcanePanelGraphic back;
        public TMP_Text name, price;
        public HudGlyph tag;
        public CanvasGroup group;
        public float refusedAt;
    }
    private static FormModifierPanel instance;
    public static bool Open;
    private RectTransform root, pips;
    private TMP_Text total, rule;
    private GameObject hint;
    private readonly List<Row> rows;
    private Color element;
    private static void ResetStatics();
    public static FormModifierPanel Ensure() { /* removed */ }
    public void Show(ShardType form, IReadOnlyList<FormModifier> modifiers) { /* removed */ }
    private static TMP_Text Text(Transform parent, string value, float x, float y, float width, float height, float size, Color color) { /* removed */ }
    private Row BuildRow(FormModifier modifier, ShardType form, float y) { /* removed */ }
    public void Refresh(IReadOnlyList<FormModifier> modifiers, IReadOnlyList<RowState> states, IReadOnlyList<Refusal> refusals, int lockedCount, int maxLocked, int price, bool affordable) { /* removed */ }
    public void Refuse(int row) { /* removed */ }
    private void Update() { /* removed */ }
    public bool Contains(Vector2 screen);
    public int RowAt(Vector2 screen) { /* removed */ }
    public void Hide() { /* removed */ }
}
