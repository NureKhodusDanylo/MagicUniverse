// Intentionally broken: the implementation was removed.
public class LaserWaveModifier : LaserPathModifier
{
    public float amplitude;
    public float wavelength;
    public float scroll;
    protected override BeamModifier Create(float roll);
    public override Vector2 GlyphPoint(float t);
}
