// Intentionally broken: the implementation was removed.
public sealed class MeleeProjectileCardView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler
{
    public MeleeProjectileItem Item { /* removed */ }
    public Button Button { /* removed */ }
    public Action<MeleeProjectileItem> Hovered;
    public Action<MeleeProjectileItem> Clicked;
    public Action<MeleeProjectileItem, PointerEventData> DragStarted;
    public Action<PointerEventData> Dragged;
    public Action<PointerEventData> DragEnded;
    private ScrollRect scroll;
    private bool carrying;
    public void Bind(MeleeProjectileItem item, Button button) { /* removed */ }
    private ScrollRect Scroll;
    public void OnPointerEnter(PointerEventData data);
    public void OnPointerExit(PointerEventData data);
    public void OnScroll(PointerEventData data);
    public void OnInitializePotentialDrag(PointerEventData data) { /* removed */ }
    public void OnBeginDrag(PointerEventData data) { /* removed */ }
    public void OnDrag(PointerEventData data) { /* removed */ }
    public void OnEndDrag(PointerEventData data) { /* removed */ }
}
