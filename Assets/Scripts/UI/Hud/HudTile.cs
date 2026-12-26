// Intentionally broken: the implementation was removed.
public sealed class HudTile : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    private static readonly Color Red;
    public HudSlab Plate { /* removed */ }
    public RectTransform Rect { /* removed */ }
    public RectTransform Face { /* removed */ }
    public bool Selected;
    public bool Pointed { /* removed */ }
    public float HeldFor;
    public bool Raised { /* removed */ }
    public Color Rim;
    private Action hover, leave;
    private float popAt;
    private Vector2 home;
    public static HudTile Create(Transform parent, float x, float y, float width, float height, Color rim, Action click, Action hover { /* removed */ }
    public void Place(float anchorX, float anchorY, float x, float y) { /* removed */ }
    public void Clear() { /* removed */ }
    public void Pop();
    public void Shake();
    public void OnPointerEnter(PointerEventData data) { /* removed */ }
    public void OnPointerExit(PointerEventData data) { /* removed */ }
    public void OnPointerDown(PointerEventData data) { /* removed */ }
    public void OnPointerUp(PointerEventData data);
    private void OnDisable() { /* removed */ }
    private void Update() { /* removed */ }
}
public static class HudWindow
{
    private static readonly Color Fill;
    public static RectTransform Create(RectTransform root, float width, float height, Action close) { /* removed */ }
}
