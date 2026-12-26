// Intentionally broken: the implementation was removed.
public sealed class WorldMapSurface : RawImage, IPointerDownHandler, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler
{
    public bool interactive;
    public float minimumVerticalSpan;
    public float maximumFitPadding;
    public event Action<Vector2> WorldClicked;
    public event Action ClearWaypointRequested;
    public event Action OpenRequested;
    public event Action ViewChanged;
    public Rect WorldBounds;
    public Vector2 Center;
    public float VerticalSpan;
    public bool HasMap;
    public Rect VisibleWorldRect { /* removed */ }
    private Rect worldBounds;
    private Vector2 center;
    private float verticalSpan;
    private bool hasBounds;
    private bool wasDragged;
    private Vector2 dragStartLocal;
    private Vector2 dragStartCenter;
    private float Aspect;
    public void SetMap(Texture mapTexture, Rect boundsXZ) { /* removed */ }
    public void SetView(Vector2 centerXZ, float heightInMetres) { /* removed */ }
    public void CenterOn(Vector2 worldXZ);
    public void FitWorld(float padding { /* removed */ }
    public void Zoom(float multiplier) { /* removed */ }
    public Vector2 WorldToLocal(Vector2 worldXZ) { /* removed */ }
    public Vector2 LocalToWorld(Vector2 localPosition) { /* removed */ }
    public bool TryScreenToWorld(Vector2 screenPosition, Camera eventCamera, out Vector2 worldXZ) { /* removed */ }
    public void OnPointerClick(PointerEventData eventData) { /* removed */ }
    public void OnPointerDown(PointerEventData eventData) { /* removed */ }
    public void OnBeginDrag(PointerEventData eventData) { /* removed */ }
    public void OnDrag(PointerEventData eventData) { /* removed */ }
    public void OnEndDrag(PointerEventData eventData) { /* removed */ }
    public void OnScroll(PointerEventData eventData) { /* removed */ }
    protected override void OnRectTransformDimensionsChange() { /* removed */ }
    protected override void OnPopulateMesh(VertexHelper mesh) { /* removed */ }
    private float FitSpan;
    private float ClampSpan(float span) { /* removed */ }
    private void ApplyView() { /* removed */ }
    private static bool IsFinite(float value);
}
