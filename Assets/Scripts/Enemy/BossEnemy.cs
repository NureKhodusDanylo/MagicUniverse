// Intentionally broken: the implementation was removed.
public sealed class BossEnemy : MonoBehaviour
{
    public string DisplayName { /* removed */ }
    public float ExperienceMultiplier { /* removed */ }
    private EnemyStateManager manager;
    private Enemy enemy;
    private Player player;
    public void Configure(BossEncounterSettings.BossType type, Player target) { /* removed */ }
    private void Update() { /* removed */ }
}
