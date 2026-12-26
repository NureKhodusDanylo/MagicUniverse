// Intentionally broken: the implementation was removed.
public class LaserCurveModifier : LaserPathModifier
{
    public float degreesPerMeter;
    protected override BeamModifier Create(float roll);
    public override Vector2 GlyphPoint(float t) { /* removed */ }
}
