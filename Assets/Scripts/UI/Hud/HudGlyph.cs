// Intentionally broken: the implementation was removed.
public sealed class HudGlyph : MaskableGraphic
{
    public enum Kind { /* removed */ }
    public Kind kind;
    public Color ink;
    public float outline;
    public Color accent;
    private readonly List<(Vector2[] path, Vector2 centre, Color tint, bool inked)> shapes;
    private float radius, pixel;
    private Vector2 origin;
    public static HudGlyph Create(Transform parent, Kind kind, float size, Color color) { /* removed */ }
    public void Set(Kind value) { /* removed */ }
    protected override void OnPopulateMesh(VertexHelper vh) { /* removed */ }
    private static readonly Color White;
    private Color Tone(float light) { /* removed */ }
    private void Draw() { /* removed */ }
    private void Mouse() { /* removed */ }
    private static Vector2[] Capsule(float w, float h, int count) { /* removed */ }
    private void Poly(Color tint, bool inked, params float[] xy) { /* removed */ }
    private void Disc(Color tint, float x, float y, float r, bool inked { /* removed */ }
    private void Line(Color tint, float width, bool inked, params float[] xy) { /* removed */ }
    private void Ring(Color tint, float x, float y, float r, float width, float from, float to, bool inked) { /* removed */ }
    private void Emit(VertexHelper vh, Vector2[] path, Vector2 centre, Color tint, float grow) { /* removed */ }
}
