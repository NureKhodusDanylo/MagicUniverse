// Intentionally broken: the implementation was removed.
public sealed class MeleeSpellPreview : MonoBehaviour, IPointerDownHandler, IDragHandler, IScrollHandler
{
    private const float GroundY;
    private const float DefaultScale;
    private enum DragMode { /* removed */ }
    private MeleeSpellLineGraphic lines;
    private RectTransform rect;
    private MeleeSpellTree tree;
    private int selected;
    private float scale;
    private Vector2 pan;
    private Canvas canvas;
    private DragMode drag;
    private MeleeSpellFrame[] attach;
    private MeleeSpellFrame[] spawn;
    private readonly List<Vector2> path;
    private MeleeSpellOverlap.Result overlap;
    private static readonly Color Clash;
    public event Action<int> Selected;
    public event Action Edited;
    public event Action Refused;
    public void Initialize(MeleeSpellLineGraphic graphic) { /* removed */ }
    public void ResetView() { /* removed */ }
    public void Show(MeleeSpellTree value, int selection) { /* removed */ }
    private Vector2 Center;
    private Vector2 ToScreen(Vector3 world);
    private Vector3 ToWorld(Vector2 screen) { /* removed */ }
    public void Redraw() { /* removed */ }
    private void DrawGrid() { /* removed */ }
    private MeleeSpellFrame Simulate(MeleeProjectileDef def, MeleeSpellFrame start) { /* removed */ }
    private void DrawNode(MeleeProjectileDef node, int index, MeleeSpellFrame end) { /* removed */ }
    private Vector2 TurnHandle(int index);
    private void DrawHandles(MeleeProjectileDef node, int index) { /* removed */ }
    private static float Yaw(Vector3 direction);
    private Vector2 Local(PointerEventData data) { /* removed */ }
    public void OnPointerDown(PointerEventData data) { /* removed */ }
    public void OnDrag(PointerEventData data) { /* removed */ }
    private bool Settle(MeleeSpellNode node, Vector3 oldOffset, Vector3 oldEuler, int before) { /* removed */ }
    public void OnScroll(PointerEventData data) { /* removed */ }
}
