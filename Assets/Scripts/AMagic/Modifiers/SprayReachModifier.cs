// Intentionally broken: the implementation was removed.
public class SprayReachModifier : FormModifier
{
    public float reach;
    public float narrow;
    public float patternPush;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex) { /* removed */ }
    public override void ShapePattern(Shape source, System.Collections.Generic.List<PatternCopy> copies) { /* removed */ }
    public override Vector2 GlyphPoint(float t);
}
