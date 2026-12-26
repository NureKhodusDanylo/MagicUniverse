// Intentionally broken: the implementation was removed.
public sealed class HudSlab : MaskableGraphic
{
    public const float Lip;
    private static readonly Color MilkTop;
    public float thickness;
    public bool raised;
    private float glow, press;
    private static readonly Vector2[] from;
    public float Glow { /* removed */ }
    public float Press { /* removed */ }
    public bool Raised { /* removed */ }
    private void Change(ref float field, float value) { /* removed */ }
    public static HudSlab Create(Transform parent, float width, float height, Color color) { /* removed */ }
    protected override void OnPopulateMesh(VertexHelper vh) { /* removed */ }
    private static void Outline(Rect r, float lift, float inset, Vector2[] into) { /* removed */ }
    private static void Body(VertexHelper vh, Rect r, float lift, float inset, Color top, Color bottom) { /* removed */ }
    private static void Band(VertexHelper vh, Rect r, float lift, float outer, float inner, Color outerTint, Color innerTint, Color? upper { /* removed */ }
}
