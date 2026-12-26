// Intentionally broken: the implementation was removed.
public class SphereDetonationModifier : FormModifier
{
    public float reach;
    public float damageShare;
    public float knock;
    public float loneRadius;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex);
    public override void OnPattern(Shape source);
    public override Vector2 GlyphPoint(float t) { /* removed */ }
}
public sealed class SphereDetonation : DomeEffect
{
    private SphereDetonationModifier settings;
    private bool blown;
    public SphereDetonation Configure(SphereDetonationModifier source) { /* removed */ }
    protected override float Linger;
    protected override void Update() { /* removed */ }
}
