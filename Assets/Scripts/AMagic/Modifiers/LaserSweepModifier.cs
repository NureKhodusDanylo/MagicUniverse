// Intentionally broken: the implementation was removed.
public class LaserSweepModifier : LaserPathModifier
{
    public float arc;
    public float speed;
    protected override BeamModifier Create(float roll);
    public override void ShapePattern(Shape source, System.Collections.Generic.List<PatternCopy> copies) { /* removed */ }
    public override Vector2 GlyphPoint(float t) { /* removed */ }
}
