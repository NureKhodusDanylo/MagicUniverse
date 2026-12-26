// Intentionally broken: the implementation was removed.
public class SpraySpinModifier : FormModifier
{
    public float speed;
    public bool alternate;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex);
    public override void ShapePattern(Shape source, System.Collections.Generic.List<PatternCopy> copies) { /* removed */ }
    public override Vector2 GlyphPoint(float t) { /* removed */ }
}
public sealed class SpraySpin : ModifierBehaviour
{
    private float speed;
    public void Setup(float degreesPerSecond);
    private void Update();
}
