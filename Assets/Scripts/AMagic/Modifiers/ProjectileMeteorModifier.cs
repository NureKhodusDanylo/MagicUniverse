// Intentionally broken: the implementation was removed.
public class ProjectileMeteorModifier : FormModifier
{
    public float height;
    public float range;
    public float fallSpeed;
    public float blastRadius;
    public float blastShare;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex);
    public override Vector2 GlyphPoint(float t);
}
public sealed class StoneMeteor : ModifierBehaviour
{
    private Rigidbody body;
    private ProjectileMeteorModifier settings;
    private Vector3 target, launch;
    private float scale, startedAt;
    private bool falling, done;
    public void Setup(ProjectileMeteorModifier source, Vector3 direction, float stoneScale) { /* removed */ }
    private void Start() { /* removed */ }
    private void FixedUpdate() { /* removed */ }
    private void OnCollisionEnter(Collision collision) { /* removed */ }
    private void Land() { /* removed */ }
    protected override void OnDisable() { /* removed */ }
}
