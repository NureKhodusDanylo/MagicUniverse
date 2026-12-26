// Intentionally broken: the implementation was removed.
public class CrystalButtonHint : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    public GameObject hint;
    private bool hovered;
    private bool focused;
    public void OnPointerEnter(PointerEventData data) { /* removed */ }
    public void OnPointerExit(PointerEventData data) { /* removed */ }
    public void OnSelect(BaseEventData data) { /* removed */ }
    public void OnDeselect(BaseEventData data) { /* removed */ }
    private void Refresh() { /* removed */ }
    private void OnDisable() { /* removed */ }
}
