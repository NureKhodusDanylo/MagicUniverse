// Intentionally broken: the implementation was removed.
public class ProjectileBounceModifier : FormModifier
{
    public int bounces;
    public float seekRange;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex);
    public override Vector2 GlyphPoint(float t);
}
public sealed class ProjectileBounce : ModifierBehaviour
{
    private Rigidbody body;
    private int left;
    private float seekRange, nextBounce;
    public void Setup(int bounces, float range) { /* removed */ }
    private void Start() { /* removed */ }
    private void OnCollisionEnter(Collision collision) { /* removed */ }
}
