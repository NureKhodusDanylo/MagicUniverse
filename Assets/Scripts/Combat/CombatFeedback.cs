// Intentionally broken: the implementation was removed.
public sealed class CombatFeedback : MonoBehaviour
{
    private static CombatFeedback instance;
    private ParticleSystem particles;
    private Material material;
    private CombatFeedbackSettings settings;
    private static void ResetStatics();
    public static void Report(Component victim, IDamageable target, float damage, float health, float maximum, bool player) { /* removed */ }
    public void Initialize() { /* removed */ }
    public void Emit(Vector3 point, Vector3 direction, bool player, float severity) { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
