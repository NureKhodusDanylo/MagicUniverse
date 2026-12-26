// Intentionally broken: the implementation was removed.
public class ProjectileOrbitModifier : FormModifier
{
    public float radius;
    public float laps;
    public float spin;
    public float launchSpeed;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex);
    public override Vector2 GlyphPoint(float t) { /* removed */ }
}
public sealed class StoneOrbit : ModifierBehaviour
{
    private Rigidbody body;
    private ProjectileOrbitModifier settings;
    private StaffSpellDamagePayload payload;
    private FrictionSensor sensor;
    private Transform caster;
    private float angle, turned, authoredLimit;
    private bool released;
    public void Setup(ProjectileOrbitModifier source, int spawnIndex) { /* removed */ }
    private void Start() { /* removed */ }
    private void FixedUpdate() { /* removed */ }
    private void Release(Vector3 direction) { /* removed */ }
    protected override void OnDisable() { /* removed */ }
}
