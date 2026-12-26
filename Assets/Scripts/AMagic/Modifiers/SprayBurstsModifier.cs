// Intentionally broken: the implementation was removed.
public class SprayBurstsModifier : FormModifier
{
    public float period;
    public float surge;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex);
    public override void ShapePattern(Shape source, System.Collections.Generic.List<PatternCopy> copies) { /* removed */ }
    public override Vector2 GlyphPoint(float t) { /* removed */ }
}
public sealed class SprayBursts : ModifierBehaviour
{
    private ParticleSystem spray;
    private StaffSpellDamagePayload payload;
    private float period, surge, original, startedAt;
    private int burst;
    public void Setup(float seconds, float factor) { /* removed */ }
    private void Update() { /* removed */ }
}
