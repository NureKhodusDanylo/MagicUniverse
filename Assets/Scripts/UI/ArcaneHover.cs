// Intentionally broken: the implementation was removed.
public class ArcaneHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler, ISubmitHandler
{
    public float hoverScale;
    public float pressScale;
    public float response;
    private Button button;
    private ArcanePanelGraphic panel;
    private Vector3 baseScale;
    private bool hasBaseScale;
    private bool pointerInside;
    private bool focused;
    private bool pressed;
    private float submitUntil;
    private float hover;
    private float press;
    private float lastMultiplier;
    private float availability;
    private TMP_Text[] labels;
    private Text[] legacyLabels;
    private CrystalIconGraphic[] icons;
    public void RefreshReferences() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void Update() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void SetAvailability(float alpha) { /* removed */ }
    public void OnPointerEnter(PointerEventData eventData) { /* removed */ }
    public void OnPointerExit(PointerEventData eventData) { /* removed */ }
    public void OnPointerDown(PointerEventData eventData) { /* removed */ }
    public void OnPointerUp(PointerEventData eventData) { /* removed */ }
    public void OnSelect(BaseEventData eventData) { /* removed */ }
    public void OnDeselect(BaseEventData eventData) { /* removed */ }
    public void OnSubmit(BaseEventData eventData) { /* removed */ }
}
