// Intentionally broken: the implementation was removed.
public class SprayWidenModifier : FormModifier
{
    public float widen;
    public float maxHalfAngle;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex);
    public override void ShapePattern(Shape source, System.Collections.Generic.List<PatternCopy> copies) { /* removed */ }
    public override Vector2 GlyphPoint(float t);
}
public sealed class SprayWiden : ModifierBehaviour
{
    private ParticleSystem spray;
    private float original, target, duration, startedAt;
    public void Setup(float factor, float maxHalfAngle, float seconds) { /* removed */ }
    private void Update() { /* removed */ }
}
