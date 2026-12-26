// Intentionally broken: the implementation was removed.
public class SprayGustModifier : FormModifier
{
    public float push;
    public float blast;
    public float blastRange;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex);
    public override void OnPattern(Shape source) { /* removed */ }
    public override Vector2 GlyphPoint(float t) { /* removed */ }
}
public sealed class SprayGust : ModifierBehaviour
{
    private const float Tick;
    private SprayHitCone cone;
    private float push, nextTick;
    public void Setup(float strength) { /* removed */ }
    private void Update() { /* removed */ }
}
