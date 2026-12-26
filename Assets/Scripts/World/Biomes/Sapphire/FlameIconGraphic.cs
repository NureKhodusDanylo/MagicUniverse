// Intentionally broken: the implementation was removed.
public sealed class FlameIconGraphic : MaskableGraphic
{
    public Color outer;
    public Color ink;
    public float lit;
    private readonly List<Vector2> shape;
    private void Update();
    protected override void OnPopulateMesh(VertexHelper vh) { /* removed */ }
    private static void Facets(VertexHelper vh, List<Vector2> outline, Color tint, Vector2 centre) { /* removed */ }
    private static void Ring(VertexHelper vh, List<Vector2> outline, float from, float to, Color innerColor, Color outerColor) { /* removed */ }
}
