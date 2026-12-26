// Intentionally broken: the implementation was removed.
public class LaserPrismModifier : FormModifier
{
    public int beams;
    public float spread;
    public float lengthShare;
    public float damageShare;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex) { /* removed */ }
    public override void ShapePattern(Shape source, List<PatternCopy> copies) { /* removed */ }
    public override Vector2 GlyphPoint(float t);
}
public sealed class LaserPrism : ModifierBehaviour
{
    private readonly List<GameObject> shards;
    private LaserGrow grow;
    private LaserForm owner;
    private LaserPrismModifier modifier;
    private GameObject prefab;
    private float scale, endsAt, length;
    public void Setup(LaserForm laser, LaserPrismModifier source) { /* removed */ }
    private void Update() { /* removed */ }
    private Vector3 End;
    private Quaternion Rotation(int index) { /* removed */ }
    private void LateUpdate() { /* removed */ }
    protected override void OnDisable() { /* removed */ }
}
