// Intentionally broken: the implementation was removed.
public sealed class EnemyAfflictions : MonoBehaviour
{
    public const float ApplyChance;
    private readonly Dictionary<Enemy, float> lastAttack;
    private readonly List<Enemy> stale;
    private Player player;
    private static void RegisterSceneBinding() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Bootstrap() { /* removed */ }
    private void OnEnable();
    private void OnDisable() { /* removed */ }
    private void Update() { /* removed */ }
    private void OnPlayerHurt(float damage) { /* removed */ }
    private Enemy Attacker() { /* removed */ }
    private void OnDefeated(Enemy enemy) { /* removed */ }
}
