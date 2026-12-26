// Intentionally broken: the implementation was removed.
public sealed class MapMarkerInput : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public event Action<PointerEventData.InputButton, int> Clicked;
    public bool Hovered { /* removed */ }
    public void OnPointerClick(PointerEventData eventData);
    public void OnPointerEnter(PointerEventData eventData);
    public void OnPointerExit(PointerEventData eventData);
    private void OnDisable();
}
