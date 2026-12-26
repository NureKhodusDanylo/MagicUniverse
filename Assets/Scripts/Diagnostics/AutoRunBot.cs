// Intentionally broken: the implementation was removed.
public static class AutoPilot
{
    public static bool Active;
    public static Vector3 Move;
    public static Vector3? AimPoint;
    public const string PendingKey;
    public static string Argument(string flag) { /* removed */ }
    public static void Release() { /* removed */ }
}
public enum AutoTactic { /* removed */ }
public sealed class AutoRunBot : MonoBehaviour
{
    public int runs;
    public AutoTactic tactic;
    public float timeScale;
    public float minutesPerRun;
    public const float MaxTimeScale;
    private const float SightRadius;
    private int runIndex;
    private float runStartedAt, nextThink, lastProgressAt, detourUntil, nextDash, windowSince;
    private Vector3 lastProgressPoint, detour;
    private Player player;
    private PlayerController controller;
    private StaffCombatController combat;
    private MagicWeapon weapon;
    private MagicFormSelector selector;
    private MeleeSpellCaster caster;
    private AutoRunBotUpkeep upkeep;
    private int formsPrepared;
    private Enemy target;
    private readonly List<Enemy> near;
    private string goal;
    private LegendaryAltar trialAltar;
    private const float TrialLeash;
    private int deepest;
    private float holdUntil, nextLootScan, nextStaffCheck;
    private Vector3 holdPoint;
    private readonly List<Transform> loot;
    private readonly List<MeleeLootChest> chests;
    private readonly List<HerbPlant> herbs;
    private const float HerbRadius;
    public static AutoRunBot Instance { /* removed */ }
    private static void Boot() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) { /* removed */ }
    private void BeginRun() { /* removed */ }
    private void Finish() { /* removed */ }
    private void Update() { /* removed */ }
    private bool Bind() { /* removed */ }
    private void Think() { /* removed */ }
    private float Reach() { /* removed */ }
    private void Scan(Vector3 me) { /* removed */ }
    private static float Priority(Enemy enemy) { /* removed */ }
    private Vector3 Destination(Vector3 me, out bool interacting) { /* removed */ }
    private static Vector3 Outward(Vector3 me) { /* removed */ }
    private MeleeLootChest NearestChest(Vector3 me) { /* removed */ }
    private HerbPlant NearestHerb(Vector3 me) { /* removed */ }
    private static AnvilGlade NearestGlade(Vector3 me) { /* removed */ }
    private Vector3? NearestLoot(Vector3 me) { /* removed */ }
    private void Forms(float distance) { /* removed */ }
    private IEnumerable<ShardType> Wanted() { /* removed */ }
    private bool HeavyNear() { /* removed */ }
    private Vector3 Unstick(Vector3 me, Vector3 move, bool walking) { /* removed */ }
    private static string Name(Enemy enemy) { /* removed */ }
    private static string Archetype(Enemy enemy) { /* removed */ }
    private static Vector3 Flat(Vector3 v);
    private GUIStyle style;
    private void OnGUI() { /* removed */ }
}
