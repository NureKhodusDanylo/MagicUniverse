// Intentionally broken: the implementation was removed.
public class SprayTridentModifier : FormModifier
{
    public float angle;
    public float damageShare;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex) { /* removed */ }
    public override void ShapePattern(Shape source, List<PatternCopy> copies) { /* removed */ }
    public override Vector2 GlyphPoint(float t);
}
public sealed class SprayTrident : ModifierBehaviour
{
    private readonly List<GameObject> jets;
    private SprayTridentModifier settings;
    private float endsAt;
    public void Setup(Shape owner, SprayTridentModifier source) { /* removed */ }
    private Quaternion Turned(int side);
    private void LateUpdate() { /* removed */ }
    private void Release() { /* removed */ }
    protected override void OnDisable() { /* removed */ }
}
