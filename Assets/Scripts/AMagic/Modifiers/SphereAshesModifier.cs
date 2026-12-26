// Intentionally broken: the implementation was removed.
public class SphereAshesModifier : FormModifier
{
    public float burnTime;
    public float damageShare;
    public float loneRadius;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex) { /* removed */ }
    public override void OnPattern(Shape source);
    private System.Collections.IEnumerator AshesAfter(Transform dome, float delay, float radius, float damage, Transform caster) { /* removed */ }
    private static float SphereRadius(GameObject dome) { /* removed */ }
    public override Vector2 GlyphPoint(float t) { /* removed */ }
}
public sealed class SphereAshes : DomeEffect
{
    private const float Tick;
    private SphereAshesModifier settings;
    private float nextTick;
    public SphereAshes Configure(SphereAshesModifier source, float seconds) { /* removed */ }
    public void Lone(float radius, float spellDamage, Transform spellCaster, float seconds) { /* removed */ }
    private float loneRadius;
    private bool lone;
    protected override void Update() { /* removed */ }
}
