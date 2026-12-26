// Intentionally broken: the implementation was removed.
public sealed class MeleeSpellCaster : MonoBehaviour
{
    private const string PrefsPrefix;
    public static void ResetRun() { /* removed */ }
    private StaffCombatController combat;
    private int nextCastId;
    private string loadedFor;
    private MeleeSpellTree ownTree;
    public static MeleeSpellCaster Active { /* removed */ }
    public MeleeSpellTree Tree { /* removed */ }
    public StaffDefinition Staff;
    public int Capacity;
    public float BaseCooldown;
    public float Cooldown;
    public event Action TreeChanged;
    private void Awake() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void LoadForStaff(StaffDefinition staff) { /* removed */ }
    private static MeleeSpellTree StartingTree() { /* removed */ }
    public MeleeSpellTree Peek(StaffDefinition staff) { /* removed */ }
    public void NotifyEdited();
    public void UseTemporary(MeleeSpellTree tree) { /* removed */ }
    public void RestoreOwn() { /* removed */ }
    public void Save() { /* removed */ }
    public int Cast(Vector3 origin, Vector3 forward);
    public int Cast(MeleeSpellTree tree, Vector3 origin, Vector3 forward) { /* removed */ }
    internal void SpawnChildren(MeleeSpellTree tree, int parent, int castId, MeleeSpellFrame frame, MeleeSpellActivation activation) { /* removed */ }
    private IEnumerator SpawnLater(MeleeSpellTree tree, int index, int castId, MeleeSpellFrame frame, float delay) { /* removed */ }
    private void Spawn(MeleeSpellTree tree, int index, int castId, MeleeSpellFrame frame) { /* removed */ }
    private float BaseDamage() { /* removed */ }
    internal void ReportHit(IDamageable target, GameObject root, float damage, Vector3 point, Vector3 direction, int castId, int node, MeleeProjectileItem item) { /* removed */ }
    private int dryCrowds;
    private void OnCrowdBroken(CrowdShape.Result result) { /* removed */ }
    private void OnEnemyDefeated(Enemy enemy) { /* removed */ }
}
