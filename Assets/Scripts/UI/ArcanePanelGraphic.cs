// Intentionally broken: the implementation was removed.
public class ArcanePanelGraphic : MaskableGraphic
{
    public enum Variant { /* removed */ }
    public static bool SoftStyle;
    public Variant variant;
    public Color accent;
    public Color fillColor;
    public bool selected;
    public bool drawFill;
    public bool drawBorder;
    public bool drawAccents;
    public float inset;
    public float cornerSize;
    public float borderWidth;
    public float outlineWidth;
    public float edgeSoftness;
    public Color outlineColor;
    public float gradientStrength;
    public bool glass;
    public float glassTint;
    public float refraction;
    private readonly Vector2[] outer;
    private readonly Vector2[] inner;
    private readonly Vector2[] feather;
    private readonly Vector2[] strokePoints;
    private readonly Vector2[] strokeOuter;
    private readonly Vector2[] strokeFeather;
    private float pixelSize;
    private float hoverAmount;
    private float pressAmount;
    private float glassMark;
    private Vector2 glassBend;
    private bool IsGlass;
    public override Material defaultMaterial;
    protected override void Reset() { /* removed */ }
    public void SetSelected(bool value) { /* removed */ }
    public void SetInteraction(float hover, float press) { /* removed */ }
    protected override void OnPopulateMesh(VertexHelper vh) { /* removed */ }
    private void DrawFacetedFill(VertexHelper vh, Rect rect, float cut, Color fill) { /* removed */ }
    private void DrawBevel(VertexHelper vh, Rect rect, float cut, float width, Color tint) { /* removed */ }
    private void DrawShoulder(VertexHelper vh, Rect rect, float cut, float width, Color tint) { /* removed */ }
    private void DrawCornerFacets(VertexHelper vh, Rect rect, float cut, float line, Color tint) { /* removed */ }
    private void DrawCrystalCluster(VertexHelper vh, Rect rect, Color fill, Color tint) { /* removed */ }
    private void DrawCrystal(VertexHelper vh, Vector2 center, float width, float height, float angle, Color tint, float line) { /* removed */ }
    private void DrawLine(VertexHelper vh, Vector2 from, Vector2 to, float width, Color tint) { /* removed */ }
    private void DrawPanelOutline(VertexHelper vh, Rect rect, float cut, float width, Color tint) { /* removed */ }
    private void DrawBand(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color inside, Color outside) { /* removed */ }
    private void DrawPolygonCoverage(VertexHelper vh, float expansion, Color tint, bool fill) { /* removed */ }
    private void OffsetStroke(float distance, Vector2[] target) { /* removed */ }
    private void DrawQuad(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color tint) { /* removed */ }
    private void DrawTriangle(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Color tint) { /* removed */ }
    private void DrawTriangle(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Color tintA, Color tintB, Color tintC) { /* removed */ }
    private void AddVertex(VertexHelper vh, Vector2 position, Color tint) { /* removed */ }
    private static Color Alpha(Color value, float alpha) { /* removed */ }
    private static Color WithAlpha(Color value, float alpha) { /* removed */ }
    private static Rect Inset(Rect rect, float amount) { /* removed */ }
    private static void Corners(Rect rect, float cut, Vector2[] points) { /* removed */ }
    protected override void OnValidate() { /* removed */ }
}
