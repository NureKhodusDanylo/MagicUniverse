// Intentionally broken: the implementation was removed.
public sealed class MeleeSpellBench : MonoBehaviour
{
    public const string AutoRunKey;
    public const float Window;
    private const float Speed;
    private const float SoloDistance;
    private const float HealthBoost;
    private static readonly EnemyArchetypes.Archetype Solo { /* removed */ }
    private static readonly EnemyArchetypes.Archetype Crowd { /* removed */ }
    public struct Row
    {
        public string id, name, tier, boon;
        public float cooldown, damage, soloDps, crowdDps, crowdTargets, soloHits, crowdHits;
        public int casts;
    }
    private BalanceArena arena;
    private MeleeSpellCaster caster;
    private StaffCombatController combat;
    private bool autoRun;
    private readonly HashSet<Enemy> counted;
    private readonly HashSet<Enemy> struck;
    private float landed;
    private int hits;
    private string status;
    public bool Running { /* removed */ }
    public List<Row> Rows { /* removed */ }
    private void Awake() { /* removed */ }
    private void OnEnable();
    private void OnDisable();
    private void Update() { /* removed */ }
    public void Begin() { /* removed */ }
    private IEnumerator Run() { /* removed */ }
    private delegate void Done(float dealt, int count, int targets, int casts);
    private IEnumerator Measure(EnemyArchetypes.Archetype type, float distance, Done done) { /* removed */ }
    private void OnHit(CombatHit.HitReport report) { /* removed */ }
    private static void Teleport(Player player, Vector3 position) { /* removed */ }
    private string Write(float baseHit) { /* removed */ }
    private static string F(float value);
    private void OnGUI() { /* removed */ }
}
