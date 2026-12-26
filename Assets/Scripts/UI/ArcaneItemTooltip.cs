// Intentionally broken: the implementation was removed.
public class ArcaneItemTooltip : MonoBehaviour, IPointerEnterHandler, IPointerMoveHandler, IPointerExitHandler, IBeginDragHandler
{
    public RectTransform tooltipRoot;
    public TMP_Text titleText;
    public TMP_Text countText;
    public Image icon;
    public string displayName;
    public Vector2 offset;
    private static ArcaneItemTooltip owner;
    private DraggableItem item;
    public void OnPointerEnter(PointerEventData eventData) { /* removed */ }
    public void OnPointerMove(PointerEventData eventData) { /* removed */ }
    private void Place(PointerEventData eventData) { /* removed */ }
    public void OnPointerExit(PointerEventData eventData) { /* removed */ }
    public void OnBeginDrag(PointerEventData eventData) { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void Hide() { /* removed */ }
}
