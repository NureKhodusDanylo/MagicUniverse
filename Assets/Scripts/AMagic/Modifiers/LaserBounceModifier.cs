// Intentionally broken: the implementation was removed.
public class LaserBounceModifier : LaserBeamModifier
{
    public int bounces;
    protected override BeamModifier CreateFor(int spawnIndex);
    public override Vector2 GlyphPoint(float t);
}
