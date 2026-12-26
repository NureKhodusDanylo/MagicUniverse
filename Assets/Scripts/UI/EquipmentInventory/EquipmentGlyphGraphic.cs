// Intentionally broken: the implementation was removed.
public sealed class EquipmentGlyphGraphic : MaskableGraphic
{
    public bool amulet;
    public Color crystalColor;
    public int variant;
    protected override void OnPopulateMesh(VertexHelper mesh) { /* removed */ }
    private void Crystal(VertexHelper mesh, Vector2 o, float u, Vector2 center, float width, float height) { /* removed */ }
    private void Line(VertexHelper m, Vector2 o, float u, Vector2 a, Vector2 b, float width, Color c) { /* removed */ }
    private void Triangle(VertexHelper m, Vector2 o, float u, Vector2 a, Vector2 b, Vector2 c, Color tint) { /* removed */ }
    private void Quad(VertexHelper m, Vector2 o, float u, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color tint) { /* removed */ }
}
