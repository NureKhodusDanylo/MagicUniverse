// Intentionally broken: the implementation was removed.
public sealed class PlaytestLog : MonoBehaviour
{
    public const KeyCode OverlayKey;
    private const float WindowSeconds;
    public static PlaytestLog Instance { /* removed */ }
    public static string CurrentFile;
    private sealed class Sum
    {
        public int hits, blocked, kills;
        public float raw, dealt, armorLoss, shieldEaten, percent;
    }
    private sealed class Tracked
    {
        public string type, archetype;
        public int level, location;
        public float maxHp, armor, shield, spawnedAt;
        public readonly Dictionary<string, float> damageBy;
        public int hits;
        public string lastSource;
        public bool done;
    }
    private StreamWriter writer;
    private string path;
    private float sessionStart, nextFlush, nextScan, windowStart;
    private readonly Dictionary<string, Sum> window;
    private readonly Dictionary<string, Sum> total;
    private readonly Dictionary<Enemy, Tracked> enemies;
    private readonly HashSet<Enemy> corpses;
    private readonly HashSet<string> knownItems;
    private readonly Dictionary<ShardType, int> shardCounts;
    private readonly Queue<(float time, string type, float ttk)> recentKills;
    private readonly Queue<(float time, string source, float dealt)> recentHits;
    private Player player;
    private StaffCombatController staff;
    private MeleeSpellCaster caster;
    private AmuletLoadout amulets;
    private MageProgression mage;
    private readonly List<MagicWeapon> weapons;
    private float lastHp;
    private string lastMap;
    private int kills, deaths;
    private float damageTaken;
    private bool showOverlay;
    private GUIStyle style;
    private static void Boot() { /* removed */ }
    private void Awake() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void OnApplicationQuit();
    private void OnDestroy();
    private void Close() { /* removed */ }
    private void OnScene(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode) { /* removed */ }
    private void Hook() { /* removed */ }
    private void Unhook() { /* removed */ }
    private void Update() { /* removed */ }
    private void ScanEnemies() { /* removed */ }
    private static Tracked Describe(Enemy enemy, float spawnedAt) { /* removed */ }
    private static string SourceOf(CombatHit.HitReport report) { /* removed */ }
    private void OnHit(CombatHit.HitReport report) { /* removed */ }
    private static void Add(Dictionary<string, Sum> sums, string source, CombatHit.HitReport report) { /* removed */ }
    private void OnDefeated(Enemy enemy) { /* removed */ }
    private void LogKill(Enemy enemy, Tracked tracked, string killer) { /* removed */ }
    private void FlushWindow() { /* removed */ }
    private string Attacker() { /* removed */ }
    private void OnPlayerDamage(float amount) { /* removed */ }
    private void OnPlayerHealth(float hp, float max) { /* removed */ }
    private void OnPlayerDied() { /* removed */ }
    private void OnLocation(int location, int biome, bool firstVisit);
    private void OnWave(int wave, int location);
    private void OnLevel(int from, int to);
    private void OnStaff(StaffDefinition definition) { /* removed */ }
    private void OnMeleeSwing(int combo, float cooldown);
    private void OnFormCast(IReadOnlyList<Shape> shapes) { /* removed */ }
    private void OnMap() { /* removed */ }
    private void OnAmulets() { /* removed */ }
    private void OnDots() { /* removed */ }
    private void OnInventory() { /* removed */ }
    private void OnShards(ShardType type, int count) { /* removed */ }
    private void OnGUI() { /* removed */ }
    public static void Note(string ev, string key, string value, string numberKey { /* removed */ }
    public static void Note(string ev, string key, string value, params (string key, float value)[] numbers) { /* removed */ }
    private void Write(string ev, params string[] fields) { /* removed */ }
    private static string F(float value);
    private static string Q(string value) { /* removed */ }
    private static string J(string key, string value);
    private static string N(string key, float value);
    private static string I(string key, int value);
    private static string B(string key, bool value);
    private static string R(string key, string raw);
}
