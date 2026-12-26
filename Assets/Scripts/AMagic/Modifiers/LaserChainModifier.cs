// Intentionally broken: the implementation was removed.
public class LaserChainModifier : LaserBeamModifier
{
    public int jumps;
    public float jumpRange;
    protected override BeamModifier CreateFor(int spawnIndex);
    public override Vector2 GlyphPoint(float t);
}
