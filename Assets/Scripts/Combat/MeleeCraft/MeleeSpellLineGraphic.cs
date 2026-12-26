// Intentionally broken: the implementation was removed.
public class MeleeSpellLineGraphic : MaskableGraphic
{
    private struct Quad
    {
        public Vector2 a, b, c, d;
        public Color color;
    }
    private readonly List<Quad> quads;
    private static readonly Color Contour;
    public float contour;
    public void Clear() { /* removed */ }
    public void Fit(float side, float thinnest) { /* removed */ }
    private static void Widen(ref Quad q, float by) { /* removed */ }
    public void Line(Vector2 from, Vector2 to, float width, Color tint) { /* removed */ }
    public void Polyline(IList<Vector2> points, float width, Color tint) { /* removed */ }
    public void Arc(Vector2 center, float radius, float fromDeg, float toDeg, float width, Color tint) { /* removed */ }
    public void Disc(Vector2 center, float radius, Color tint) { /* removed */ }
    public void Bezier(Vector2 from, Vector2 to, float width, Color tint) { /* removed */ }
    public static Vector2 Polar(Vector2 center, float radius, float degrees) { /* removed */ }
    protected override void OnPopulateMesh(VertexHelper vh) { /* removed */ }
    private static Vector3 Map(Vector2 origin, Vector2 p);
}
