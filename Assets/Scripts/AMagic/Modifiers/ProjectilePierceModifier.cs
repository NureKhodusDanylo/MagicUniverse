// Intentionally broken: the implementation was removed.
public class ProjectilePierceModifier : FormModifier
{
    public int pierces;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex);
    public override Vector2 GlyphPoint(float t) { /* removed */ }
}
public sealed class StonePierce : ModifierBehaviour
{
    private readonly List<(Collider own, Collider other)> ignored;
    private Rigidbody body;
    private Collider[] own;
    private Vector3 lastVelocity;
    private int left;
    public void Setup(int pierces) { /* removed */ }
    private void Start() { /* removed */ }
    private void FixedUpdate() { /* removed */ }
    private void OnCollisionEnter(Collision collision) { /* removed */ }
    protected override void OnDisable() { /* removed */ }
}
