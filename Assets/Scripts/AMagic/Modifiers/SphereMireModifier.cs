// Intentionally broken: the implementation was removed.
public class SphereMireModifier : FormModifier
{
    public float slow;
    public float reach;
    public float loneRadius;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex);
    public override void OnPattern(Shape source);
    public override Vector2 GlyphPoint(float t) { /* removed */ }
}
public sealed class SphereMire : DomeEffect
{
    private const float Tick;
    private SphereMireModifier settings;
    private float nextTick;
    public SphereMire Configure(SphereMireModifier source) { /* removed */ }
    protected override void Update() { /* removed */ }
}
