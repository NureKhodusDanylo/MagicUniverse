// Intentionally broken: the implementation was removed.
public class ProjectileSplitModifier : FormModifier
{
    public int shards;
    public float sizeShare;
    public float damageShare;
    public float speed;
    public float lifetime;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex) { /* removed */ }
    public void Split(GameObject stone, GameObject prefab) { /* removed */ }
    public override Vector2 GlyphPoint(float t);
}
public sealed class StoneSplitter : ModifierBehaviour
{
    private ProjectileSplitModifier modifier;
    private GameObject prefab;
    public void Setup(ProjectileSplitModifier source, GameObject stonePrefab) { /* removed */ }
    private void Start() { /* removed */ }
}
public sealed class ShardLife : ModifierBehaviour
{
    private float until;
    public void Setup(float lifetime);
    private void Update() { /* removed */ }
}
