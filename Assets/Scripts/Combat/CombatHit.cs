// Intentionally broken: the implementation was removed.
public enum CombatAttackKind { /* removed */ }
public static class CombatHit
{
    public static IDamageable Target { /* removed */ }
    public static Vector3 Point { /* removed */ }
    public static Vector3 Direction { /* removed */ }
    public static CombatAttackKind Kind { /* removed */ }
    public struct HitReport
    {
        public Enemy target;
        public EnemyDefense defense;
        public HitTraits traits;
        public float raw, ramp, percent, beforeDefense, dealt;
        public bool blocked, executed, fromEffect;
    }
    public static event System.Action<HitReport> Resolved;
    private static HitTraits pending;
    public static TraitScope With(HitTraits traits) { /* removed */ }
    public readonly struct TraitScope : System.IDisposable
    {
        private readonly HitTraits previous;
        public TraitScope(HitTraits previous) { /* removed */ }
        public void Dispose();
    }
    public static void Apply(IDamageable target, float damage, Vector3 point, Vector3 direction);
    public static void Apply(IDamageable target, float damage, Vector3 point, Vector3 direction, HitTraits traits) { /* removed */ }
    public static void Apply(IDamageable target, float damage, Vector3 point, Vector3 direction, Component attacker, CombatAttackKind kind) { /* removed */ }
}
