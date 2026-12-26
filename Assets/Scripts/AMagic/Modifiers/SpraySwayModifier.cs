// Intentionally broken: the implementation was removed.
public class SpraySwayModifier : FormModifier
{
    public float amplitude;
    public float frequency;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex);
    public override void ShapePattern(Shape source, System.Collections.Generic.List<PatternCopy> copies) { /* removed */ }
    public override Vector2 GlyphPoint(float t) { /* removed */ }
}
public sealed class SpraySway : ModifierBehaviour
{
    private float amplitude, frequency, applied, startedAt;
    private bool mirrored;
    public void Setup(float degrees, float sweepsPerSecond, bool mirror) { /* removed */ }
    private void Update() { /* removed */ }
}
