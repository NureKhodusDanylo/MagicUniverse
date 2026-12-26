// Intentionally broken: the implementation was removed.
public class SphereEmbersModifier : FormModifier
{
    public int embers;
    public float orbit;
    public float spin;
    public float damageShare;
    public float loneRadius;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex);
    public override void OnPattern(Shape source);
    public override Vector2 GlyphPoint(float t) { /* removed */ }
}
public sealed class SphereEmbers : DomeEffect
{
    private const float Tick;
    private readonly List<Transform> motes;
    private SphereEmbersModifier settings;
    private float angle, nextTick;
    public SphereEmbers Configure(SphereEmbersModifier source) { /* removed */ }
    protected override void Begin() { /* removed */ }
    protected override void Update() { /* removed */ }
    protected override void OnDisable() { /* removed */ }
}
