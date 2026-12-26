// Intentionally broken: the implementation was removed.
public sealed class GameSfxHooks : MonoBehaviour
{
    private Player player;
    private PlayerController controller;
    private Rigidbody body;
    private MageProgression progression;
    private StaffCombatController staff;
    private BossEncounterDirector bosses;
    private CraftingService crafting;
    private ShardInventory shards;
    private readonly HashSet<EnemyStateManager> wired;
    private readonly Dictionary<ShardType, int> shardCounts;
    private readonly List<RaycastResult> hits;
    private PointerEventData pointer;
    private EventSystem pointerOwner;
    private Selectable hovered;
    private Enemy announcedBoss;
    private bool grounded;
    private float airborneSince, nextSearch, stepMoved;
    private Vector3 lastStepPos;
    private static void Bootstrap() { /* removed */ }
    private static float lastEnemyHitSfxTime;
    private static float lastDotSfxTime;
    public static void Damage(Component victim, Vector3 point, float fraction, bool onPlayer) { /* removed */ }
    private static bool IsBony(Component c);
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void Update() { /* removed */ }
    private void Bind(Player value) { /* removed */ }
    private void OnDied();
    private void OnJump();
    private void OnDash();
    private void OnLevel(int before, int after);
    private void OnMeleeStarted(int combo, float cooldown) { /* removed */ }
    private void OnMeleeHit(int count) { /* removed */ }
    private void WatchLanding() { /* removed */ }
    private void WatchFootsteps() { /* removed */ }
    private void BindSystems(CraftingService craft, ShardInventory inventory) { /* removed */ }
    private void OnCrafted(CraftBookEntry entry, CraftingResult result);
    private void OnCraftFailed(CraftBookEntry entry, CraftingResult result);
    private void OnShardsChanged(ShardType type, int count) { /* removed */ }
    private void WireEnemies() { /* removed */ }
    private static string AttackSound(EnemyStateManager manager) { /* removed */ }
    private void OnEnemyDefeated(Enemy enemy) { /* removed */ }
    private void WatchBoss() { /* removed */ }
    private IEnumerator Roar(Enemy boss, float delay) { /* removed */ }
    private void OnDotTicked(DotHost host, DotType type, float damage, bool flag) { /* removed */ }
    private void OnDotReacted(DotHost host, DotReaction reaction) { /* removed */ }
    private void WatchWindows() { /* removed */ }
    private void WatchPointer() { /* removed */ }
}
