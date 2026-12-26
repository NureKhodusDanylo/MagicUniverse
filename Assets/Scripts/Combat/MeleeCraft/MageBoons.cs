// Intentionally broken: the implementation was removed.
public enum MeleeBoon { /* removed */ }
public sealed class MageBoons : MonoBehaviour
{
    private struct Effect
    {
        public float until, power, duration;
    }
    public static readonly string[] Names { /* removed */ }
    public static readonly Color[] Colors { /* removed */ }
    private static readonly Dictionary<MeleeBoon, Effect> active;
    private static MageBoons instance;
    private Player player;
    private PlayerController mover;
    private static void ResetStatics() { /* removed */ }
    public static string Rule(MeleeBoon boon, float power, float duration) { /* removed */ }
    public static void Grant(MeleeBoon boon, float power, float duration, Transform mage) { /* removed */ }
    public static float Power(MeleeBoon boon);
    public static float Remaining(MeleeBoon boon);
    public static bool Has(MeleeBoon boon);
    public static float DamageMultiplier;
    public static float CastSpeedMultiplier;
    public static bool Catalyzes(Transform source);
    public static float Incoming(float damage, CombatAttackKind kind) { /* removed */ }
    public static float Fraction(MeleeBoon boon);
    private static void Ensure(Transform mage) { /* removed */ }
    private void OnGranted(MeleeBoon boon, float duration) { /* removed */ }
    private void Update() { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
