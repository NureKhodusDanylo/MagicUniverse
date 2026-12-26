// Intentionally broken: the implementation was removed.
public struct PatternCopy
{
    public float delay, yaw, forward, scale;
    public Vector3? at;
    public static PatternCopy Identity { /* removed */ }
    public bool IsIdentity;
    public static void Expand(List<PatternCopy> copies, float[] yaws, float[] delays, float scale) { /* removed */ }
}
public static class ModifierHits
{
    private static readonly Collider[] overlaps;
    private static readonly HashSet<IDamageable> struck;
    public static int Strike(Vector3 center, float radius, float damage, Transform caster, string channel) { /* removed */ }
    public static void Push(Vector3 center, float radius, System.Func<Enemy, Vector3> velocity) { /* removed */ }
}
public abstract class DomeEffect : ModifierBehaviour
{
    private SphereCollider ball;
    private float fixedRadius;
    private bool ownsHost;
    protected float endsAt, damage;
    protected Transform caster;
    protected Color Fire;
    protected float Radius { /* removed */ }
    public DomeEffect OnDome(float duration) { /* removed */ }
    public static T Alone<T>(Shape source, float radius) where T : DomeEffect { /* removed */ }
    protected virtual void Begin() { /* removed */ }
    protected virtual float Linger;
    protected virtual void Update() { /* removed */ }
}
