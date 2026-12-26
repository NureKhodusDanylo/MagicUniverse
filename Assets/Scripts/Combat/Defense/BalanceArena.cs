// Intentionally broken: the implementation was removed.
public sealed class BalanceArena : MonoBehaviour
{
    public KeyCode toggleKey;
    public KeyCode panelKey;
    public float heightAboveWorld;
    private const float PenSpacing;
    public const string AutoEnterKey;
    private sealed class Pen
    {
        public EnemyArchetypes.Archetype type;
        public Vector3 center;
        public readonly List<Enemy> bodies;
        public TextMesh stats;
        public float atDefense, dealt, armorLoss, shieldEaten, percent, rampSum, firstHit;
        public int hits, rampHits, blocked, executes, clears;
        public readonly Queue<KeyValuePair<float, float>> recent;
        public void ResetStats() { /* removed */ }
    }
    private struct Tool
    {
        public string name, group;
        public float perHit, tick, period;
        public int hits, targets;
        public HitTraits traits;
        public float first, rest, decay;
        public float Share(int struck);
    }
    public bool Active { /* removed */ }
    private readonly List<Pen> pens;
    private readonly Dictionary<Enemy, Pen> penOf;
    private Player player;
    private Rigidbody playerBody;
    private Vector3 returnPosition, origin;
    private GameObject platform;
    private FormationEnemySpawner worldSpawner;
    private bool previousWorldPause, previousPolygonGodMode;
    private BiomeFormationsTestPolygon polygon;
    private EnemyTestArena enemyArena;
    private Font font;
    private bool autoEnter;
    private bool showPanel;
    private int level;
    private Vector2 matrixScroll;
    private List<Tool> tools;
    private float[,] ttk;
    private string matrixFor;
    private CursorLockMode previousLock;
    private bool previousCursorVisible, cursorReleased;
    private GUIStyle header, label, cell, small;
    private static void Boot() { /* removed */ }
    private void Start() { /* removed */ }
    private void OnEnable();
    private void OnDisable() { /* removed */ }
    private void Update() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    public void Enter() { /* removed */ }
    public void Exit() { /* removed */ }
    private float FilterDamage(float value) { /* removed */ }
    public float DamageTaken { /* removed */ }
    public bool TrialRunning { /* removed */ }
    public Vector3 Origin;
    public Player ArenaPlayer;
    public bool GodMode { /* removed */ }
    private void Teleport(Vector3 position) { /* removed */ }
    private void BuildPlatform() { /* removed */ }
    private GameObject Block(string name, Vector3 local, Vector3 scale, Material material) { /* removed */ }
    private TextMesh Sign(Vector3 position, string text, int size, Color color) { /* removed */ }
    private GameObject Prefab(string name) { /* removed */ }
    private float BaseHp(GameObject prefab) { /* removed */ }
    private float BaseDamage(GameObject prefab) { /* removed */ }
    private void SpawnPen(Pen pen) { /* removed */ }
    public List<Enemy> SpawnGroup(EnemyArchetypes.Archetype type, Vector3 center, Quaternion facing, bool act) { /* removed */ }
    public void SetPensActive(bool on) { /* removed */ }
    private static void Freeze(GameObject enemy) { /* removed */ }
    public void Despawn(Enemy enemy) { /* removed */ }
    private void ClearAll() { /* removed */ }
    private void Respawn(bool resetStats) { /* removed */ }
    private void OnHit(CombatHit.HitReport report) { /* removed */ }
    private float Dps(Pen pen) { /* removed */ }
    private string Share(float part, float whole);
    private string StatsText(Pen pen) { /* removed */ }
    private void UpdateSigns() { /* removed */ }
    private void BuildMatrix() { /* removed */ }
    private static string FormName(ShardType form);
    private float Simulate(Tool tool, EnemyArchetypes.Archetype type, float maxHp) { /* removed */ }
    private void OnGUI() { /* removed */ }
    private void DrawControls(Rect area) { /* removed */ }
    private void DrawMatrix(Rect area) { /* removed */ }
    private Color Heat(float value, int archetype) { /* removed */ }
}
