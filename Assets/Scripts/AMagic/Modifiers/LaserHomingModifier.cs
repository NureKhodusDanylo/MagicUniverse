// Intentionally broken: the implementation was removed.
public class LaserHomingModifier : LaserBeamModifier
{
    public float degreesPerMeter;
    public float cone;
    public float range;
    protected override BeamModifier CreateFor(int spawnIndex);
    public override Vector2 GlyphPoint(float t) { /* removed */ }
}
