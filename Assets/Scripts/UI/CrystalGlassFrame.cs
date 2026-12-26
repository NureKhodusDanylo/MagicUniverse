// Intentionally broken: the implementation was removed.
public class CrystalGlassFrame : MaskableGraphic
{
    public Color rimFrom;
    public Color rimTo;
    public Color glass;
    public Color outlineColor;
    public float tip;
    public float rimWidth;
    public float outlineWidth;
    public float haloSize;
    public int seed;
    public float targetGlow;
    public float glow;
    public bool frosted;
    public float refraction;
    private readonly List<Vector2> shape;
    private readonly List<Vector2> offsetA;
    protected override void Reset() { /* removed */ }
    public override Material defaultMaterial;
    private void Update() { /* removed */ }
    protected override void OnPopulateMesh(VertexHelper vh) { /* removed */ }
    private Color Rim(float x) { /* removed */ }
    private void Band(VertexHelper vh, float from, float to, Color inner, Color outerColor, bool byX { /* removed */ }
    private void Offset(float distance, List<Vector2> target);
    private void Inset(float distance, List<Vector2> target) { /* removed */ }
    private static Vector2 Inward(Vector2 edge) { /* removed */ }
    private static void Tri(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Color tint, Vector4 uv) { /* removed */ }
    private static void Line(VertexHelper vh, Vector2 a, Vector2 b, float width, Color tint) { /* removed */ }
}
