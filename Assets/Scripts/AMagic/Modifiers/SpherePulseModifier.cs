// Intentionally broken: the implementation was removed.
public class SpherePulseModifier : FormModifier
{
    public float period;
    public float swell;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex);
    public override void ShapePattern(Shape source, System.Collections.Generic.List<PatternCopy> copies) { /* removed */ }
    public override Vector2 GlyphPoint(float t) { /* removed */ }
}
public sealed class SpherePulse : ModifierBehaviour
{
    private StaffSpellDamagePayload payload;
    private float period, swell, startedAt, factor;
    private Vector3 lastSet;
    private int beat;
    public void Setup(float seconds, float amount) { /* removed */ }
    private void LateUpdate() { /* removed */ }
}
