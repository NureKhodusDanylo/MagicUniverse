// Intentionally broken: the implementation was removed.
public sealed class HudCrystal : MaskableGraphic
{
    public Color plate;
    public float thickness;
    public bool bare;
    public float glow;
    private float fill;
    private static readonly Vector2[] from;
    public float Fill { /* removed */ }
    public float Glow { /* removed */ }
    public static HudCrystal Create(Transform parent, float size, Color color, float thickness;
    public static HudCrystal Create(Transform parent, float width, float height, Color color, float thickness { /* removed */ }
    protected override void OnPopulateMesh(VertexHelper vh) { /* removed */ }
    private static void Outline(Rect r, float inset, Vector2[] into) { /* removed */ }
    private static void Facets(VertexHelper vh, Rect r, float inset, Color tint) { /* removed */ }
    private static void Band(VertexHelper vh, Rect r, float outer, float inner, Color outerTint, Color innerTint, float part) { /* removed */ }
}
