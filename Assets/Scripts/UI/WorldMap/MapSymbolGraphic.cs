// Intentionally broken: the implementation was removed.
public sealed class MapSymbolGraphic : MaskableGraphic
{
    public enum Kind { /* removed */ }
    public Kind kind;
    public Color fillColor;
    public Color outlineColor;
    public float outlineWidth;
    public float edgeSoftness;
    private static readonly Vector2[] Arrow { /* removed */ }
    private static readonly Vector2[] Castle { /* removed */ }
    private static readonly Vector2[] Diamond { /* removed */ }
    private static readonly Vector2[] Pin { /* removed */ }
    private static readonly Vector2[] Octagon { /* removed */ }
    private static readonly Vector2[] Tent { /* removed */ }
    private static readonly Vector2[] Crystal { /* removed */ }
    private static readonly Vector2[] Anvil { /* removed */ }
    private static readonly Vector2[] MillTower { /* removed */ }
    private static readonly Vector2[] SailA { /* removed */ }
    private static readonly Vector2[] SailB { /* removed */ }
    private static readonly Vector2[] Box { /* removed */ }
    private readonly Vector2[] vertices;
    private readonly Vector2[] outer;
    private readonly Vector2[] feather;
    private readonly int[] triangulation;
    private Vector2 origin;
    private float radius;
    private float pixelSize;
    private float lastCanvasScale;
    private void LateUpdate() { /* removed */ }
    protected override void Reset() { /* removed */ }
    protected override void OnPopulateMesh(VertexHelper mesh) { /* removed */ }
    private void Polygon(VertexHelper mesh, Vector2[] path, Vector2 offset, Vector2 scale, Color tint, bool stroke { /* removed */ }
    private void Triangle(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Color tint) { /* removed */ }
    private void Fill(VertexHelper mesh, Vector2[] polygon, int count, Color tint) { /* removed */ }
    private void Band(VertexHelper mesh, Vector2[] inner, Vector2[] outside, int count, Color tint) { /* removed */ }
    private static void OffsetPolygon(Vector2[] source, Vector2[] destination, int count, float distance) { /* removed */ }
    private static float SignedArea(Vector2[] polygon, int count) { /* removed */ }
    private static bool InTriangle(Vector2 point, Vector2 a, Vector2 b, Vector2 c);
    private static float Cross(Vector2 a, Vector2 b);
}
