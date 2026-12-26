// Intentionally broken: the implementation was removed.
public class ProjectileHomingModifier : FormModifier
{
    public float turnSpeed;
    public float range;
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex);
    public override Vector2 GlyphPoint(float t) { /* removed */ }
}
public sealed class StoneHoming : ModifierBehaviour
{
    private Rigidbody body;
    private Enemy target;
    private float turnSpeed, range, nextSearch;
    public void Setup(float degreesPerSecond, float searchRange) { /* removed */ }
    private void FixedUpdate() { /* removed */ }
}
