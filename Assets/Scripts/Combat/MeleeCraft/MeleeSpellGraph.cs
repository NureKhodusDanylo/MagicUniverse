// Intentionally broken: the implementation was removed.
public sealed class MeleeSpellGraphView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler, IPointerClickHandler
{
    public const float MinZoom;
    private RectTransform viewport;
    private MeleeSpellLineGraphic grid;
    private Canvas canvas;
    private bool panning;
    public RectTransform Content { /* removed */ }
    public float Zoom { /* removed */ }
    public Vector2 Pan { /* removed */ }
    public event Action BackgroundClicked;
    public event Action ViewChanged;
    public void Initialize() { /* removed */ }
    public Vector2 Size;
    public Vector2 ToGraph(Vector2 screen) { /* removed */ }
    public bool Contains(Vector2 screen);
    public void SetView(Vector2 pan, float zoom) { /* removed */ }
    public void Fit(Rect bounds, float margin { /* removed */ }
    private void Apply() { /* removed */ }
    private void DrawGrid() { /* removed */ }
    public void OnScroll(PointerEventData data) { /* removed */ }
    public void OnBeginDrag(PointerEventData data);
    public void OnDrag(PointerEventData data) { /* removed */ }
    public void OnEndDrag(PointerEventData data);
    public void OnPointerClick(PointerEventData data) { /* removed */ }
}
public sealed class MeleeSpellGraphHandle : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Action Clicked;
    public Action<PointerEventData> DragStarted, Dragged, DragEnded;
    public Action<bool> Hovered;
    private bool dragging;
    public void OnPointerClick(PointerEventData data) { /* removed */ }
    public void OnBeginDrag(PointerEventData data) { /* removed */ }
    public void OnDrag(PointerEventData data) { /* removed */ }
    public void OnEndDrag(PointerEventData data) { /* removed */ }
    public void OnPointerEnter(PointerEventData data);
    public void OnPointerExit(PointerEventData data);
}
