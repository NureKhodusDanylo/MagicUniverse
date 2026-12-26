// Intentionally broken: the implementation was removed.
public class CrystalIconGraphic : MaskableGraphic
{
    public enum Kind { /* removed */ }
    public Kind kind;
    public Color primaryColor;
    public Color secondaryColor;
    public float outlineWidth;
    public float edgeSoftness;
    public Color outlineColor;
    private static readonly System.Collections.Generic.Dictionary<Kind, Sprite> spriteCache;
    private Texture appliedTexture;
    public static Sprite SpriteFor(Kind kind) { /* removed */ }
    public override Texture mainTexture { /* removed */ }
    private void DrawSprite(VertexHelper vh, Rect rect) { /* removed */ }
    private Vector2 origin;
    private float unit;
    private int drawPass;
    private float pixelSize;
    private readonly Vector2[] polygon;
    private readonly Vector2[] expanded;
    private readonly Vector2[] feathered;
    protected override void Reset() { /* removed */ }
    protected override void OnPopulateMesh(VertexHelper vh) { /* removed */ }
    private void DrawShape(VertexHelper vh) { /* removed */ }
    private Color Light { /* removed */ }
    private Color Shade { /* removed */ }
    private void Crystal(VertexHelper vh, float x, float y, float width, float height) { /* removed */ }
    private void DrawBag(VertexHelper vh) { /* removed */ }
    private void DrawBestiary(VertexHelper vh) { /* removed */ }
    private void DrawCraft(VertexHelper vh) { /* removed */ }
    private void DrawHealth(VertexHelper vh) { /* removed */ }
    private void DrawClose(VertexHelper vh) { /* removed */ }
    private void DrawArrow(VertexHelper vh, bool right) { /* removed */ }
    private void DrawResource(VertexHelper vh) { /* removed */ }
    private void DrawEquipment(VertexHelper vh) { /* removed */ }
    private void DrawPotion(VertexHelper vh) { /* removed */ }
    private void DrawRelic(VertexHelper vh) { /* removed */ }
    private void DrawShard(VertexHelper vh) { /* removed */ }
    private void DrawCast(VertexHelper vh) { /* removed */ }
    private void DrawOrb(VertexHelper vh) { /* removed */ }
    private void DrawBeam(VertexHelper vh) { /* removed */ }
    private void DrawBolt(VertexHelper vh) { /* removed */ }
    private void DrawSpray(VertexHelper vh) { /* removed */ }
    private void Line(VertexHelper vh, Color tint, float x1, float y1, float x2, float y2, float width) { /* removed */ }
    private void Tri(VertexHelper vh, Color tint, float ax, float ay, float bx, float by, float cx, float cy) { /* removed */ }
    private void Quad(VertexHelper vh, Color tint, float ax, float ay, float bx, float by, float cx, float cy, float dx, float dy) { /* removed */ }
    private void DrawCoverage(VertexHelper vh, Color face, int count) { /* removed */ }
    private void OffsetPolygon(int count, float distance, Vector2[] target) { /* removed */ }
    private void AddVertex(VertexHelper vh, float x, float y, Color tint) { /* removed */ }
}
