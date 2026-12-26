// Intentionally broken: the implementation was removed.
public class SphereDriftModifier : FormModifier
{
    public float speed;
    public float range;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex);
    public override void ShapePattern(Shape source, System.Collections.Generic.List<PatternCopy> copies) { /* removed */ }
    public override Vector2 GlyphPoint(float t);
}
public sealed class SphereDrift : ModifierBehaviour
{
    private Enemy target;
    private float speed, range, nextSearch;
    public void Setup(float metresPerSecond, float searchRange) { /* removed */ }
    private void Update() { /* removed */ }
}
