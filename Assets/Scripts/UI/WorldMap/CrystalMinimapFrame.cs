// Intentionally broken: the implementation was removed.
public class CrystalMinimapFrame : MaskableGraphic
{
    public enum Layer { /* removed */ }
    public Layer layer;
    public Color rimFrom;
    public Color rimTo;
    public Color glass;
    public Color outlineColor;
    public Color regionTint;
    public float bezel;
    public float outlineWidth;
    public float haloSize;
    public float vignette;
    public float targetGlow;
    public float glow;
    private const int Sides;
    private static readonly Vector2 LightDir;
    private readonly List<Vector2> ringA;
    private Vector2 center;
    public static float InnerCornerRadius(float size, float bezelWidth);
    protected override void Reset() { /* removed */ }
    private void Update() { /* removed */ }
    public void SetRegion(Color tint) { /* removed */ }
    protected override void OnPopulateMesh(VertexHelper vh) { /* removed */ }
    private float X(Vector2 p) { /* removed */ }
    private Color Rim(float x) { /* removed */ }
    private void Corners(float radius, List<Vector2> target) { /* removed */ }
    private void Fan(VertexHelper vh, float radius, Color tint) { /* removed */ }
    private void Ring(VertexHelper vh, float from, float to, Color inner, Color outerColor) { /* removed */ }
    private void Stud(VertexHelper vh, Vector2 at, Vector2 half, Color tint) { /* removed */ }
    private static void Quad(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color tint) { /* removed */ }
    private static void Line(VertexHelper vh, Vector2 a, Vector2 b, float width, Color tint) { /* removed */ }
}
