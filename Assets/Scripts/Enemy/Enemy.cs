// Intentionally broken: the implementation was removed.
public class Enemy : MonoBehaviour, IInitializable, IDamageable
{
    public static readonly HashSet<Enemy> ActiveEnemies;
    public static event Action<Enemy> EnemyDefeated;
    private List<MonoBehaviour> _components;
    private EnemyStateManager enemyStateManager;
    private float maxHP;
    private float currentHp;
    private DamageHullBack damageFeedback;
    private bool isDead;
    private float shield, shieldUntil;
    public float HP { /* removed */ }
    public float Shield;
    public float ShieldFraction;
    public bool IsDead;
    public float MaximumHP;
    public bool SelfDestructed { /* removed */ }
    public bool GrantsRewards { /* removed */ }
    public bool Invulnerable { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    public void Init() { /* removed */ }
    public void TakeDamage(float damage) { /* removed */ }
    public void RefreshStatsFromLevelData(bool healAddedHp { /* removed */ }
    public void Heal(float amount) { /* removed */ }
    public void AddShield(float amount, float duration) { /* removed */ }
    public void Kill(bool selfDestruct { /* removed */ }
    private void Die() { /* removed */ }
}
