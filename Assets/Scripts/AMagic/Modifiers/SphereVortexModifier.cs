// Intentionally broken: the implementation was removed.
public class SphereVortexModifier : FormModifier
{
    public float reach;
    public float pull;
    public override ShardType Form;
    public float loneRadius;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex);
    public override void OnPattern(Shape source);
    public override Vector2 GlyphPoint(float t) { /* removed */ }
}
public sealed class SphereVortex : DomeEffect
{
    private const float Interval;
    private float reach, pull, nextTug;
    public SphereVortex Setup(float reachInRadii, float strength) { /* removed */ }
    protected override void Update() { /* removed */ }
}
