// Intentionally broken: the implementation was removed.
public class CrystalHealthBar : MaskableGraphic
{
    public float fill;
    public float lag;
    public float danger;
    public RectTransform valueLabel;
    public Color ice;
    public Color amethyst;
    public Color glass;
    public bool frosted;
    public Color ink;
    public Color hurt;
    public int seed;
    private readonly List<Vector2> frame;
    private readonly List<Vector2> work;
    private Rect labelAnchor;
    protected override void Reset() { /* removed */ }
    public override Material defaultMaterial;
    private float shownFill;
    private void LateUpdate() { /* removed */ }
    private void PlaceLabel() { /* removed */ }
    protected override void OnPopulateMesh(VertexHelper vh) { /* removed */ }
    private void Facets(VertexHelper vh, float left, float right, float fillX, float cy, float h, float a) { /* removed */ }
    private void Plate(VertexHelper vh, List<Vector2> shape, Rect r, float strength) { /* removed */ }
    private void Band(VertexHelper vh, List<Vector2> shape, float from, float to, Color innerLeft, Color outerLeft, Color innerRight, Color outerRight, Rect r, bool byX) { /* removed */ }
    private static void Hexagon(List<Vector2> target, float x0, float x1, float y0, float y1, float leftTip, float rightTip) { /* removed */ }
    private static void Inset(List<Vector2> source, float distance, List<Vector2> target) { /* removed */ }
    private static void ClipX(List<Vector2> polygon, float min, float max, List<Vector2> target) { /* removed */ }
    private static void ClipConvex(List<Vector2> subject, List<Vector2> clip, List<Vector2> target) { /* removed */ }
    private static void HalfPlane(List<Vector2> polygon, System.Func<Vector2, float> side, List<Vector2> target) { /* removed */ }
    private static void Fan(VertexHelper vh, List<Vector2> polygon, Color tint, Vector4 uv { /* removed */ }
    private static void Quad(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color tint) { /* removed */ }
    private static void Line(VertexHelper vh, Vector2 a, Vector2 b, float width, Color tint) { /* removed */ }
}
