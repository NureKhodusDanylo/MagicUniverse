// Intentionally broken: the implementation was removed.
public sealed class EquipmentInventoryCard : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    public string ItemId { /* removed */ }
    public bool IsAmulet { /* removed */ }
    public Button Button { /* removed */ }
    private EquipmentInventoryPanel owner;
    private string title;
    private string description;
    private bool equipped;
    private ArcanePanelGraphic panel;
    private TMP_Text badge;
    private Image image;
    private EquipmentGlyphGraphic glyph;
    public void Initialize(EquipmentInventoryPanel parent, string id, string label, string details, bool amulet, Sprite icon, bool selected, bool canClick, int quantity, bool showName { /* removed */ }
    public void Activate() { /* removed */ }
    public void OnPointerEnter(PointerEventData eventData);
    public void OnPointerExit(PointerEventData eventData);
    public void OnSelect(BaseEventData eventData);
    public void OnDeselect(BaseEventData eventData);
    private void OnDisable() { /* removed */ }
    private void ShowDetails() { /* removed */ }
    private static int StableHash(string id) { /* removed */ }
    private static Color TintFor(string id) { /* removed */ }
}
