// Intentionally broken: the implementation was removed.
public class ProjectileBoomerangModifier : FormModifier
{
    public float outTime;
    public float speed;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex);
    public override Vector2 GlyphPoint(float t);
}
public sealed class ProjectileBoomerang : ModifierBehaviour
{
    private const float MaxFlight;
    private Rigidbody body;
    private StaffSpellDamagePayload payload;
    private Transform caster;
    private Vector3 direction;
    private float outTime, speed, elapsed;
    private bool returning, done;
    public void Setup(float outSeconds, float flySpeed, Vector3 launch) { /* removed */ }
    private void Start() { /* removed */ }
    private void FixedUpdate() { /* removed */ }
    private void Finish() { /* removed */ }
    protected override void OnDisable() { /* removed */ }
}
