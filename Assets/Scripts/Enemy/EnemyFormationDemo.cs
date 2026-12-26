// Intentionally broken: the implementation was removed.
public sealed class EnemyFormationDemo : MonoBehaviour
{
    public enum DemoMode { /* removed */ }
    public sealed class FormationExample
    {
        public string name;
        public EnemyFormationSettings settings;
        public int enemyCount;
    }
    public GameObject meleePrefab;
    public GameObject rangedPrefab;
    public EnemyFormationSettings soloSettings;
    public EnemyFormationSettings ringSettings;
    public EnemyFormationSettings groupSettings;
    public EnemyFormationSettings combatSettings;
    public FormationExample[] extraFormations;
    public int CurrentExampleIndex { /* removed */ }
    public string CurrentFormationName;
    public DemoMode initialMode;
    public bool startEncounterOnPlay;
    public bool protectPlayer;
    public bool enableHotkeys;
    public GameObject[] sceneTestHazards;
    public DemoMode CurrentMode { /* removed */ }
    public IReadOnlyList<Enemy> Enemies;
    public Player Player;
    public int AttackCount { /* removed */ }
    private readonly List<Enemy> enemies;
    private Player player;
    private bool ready;
    private bool previousBackgroundMode;
    private readonly List<GameObject> suspendedHazards;
    private void OnEnable() { /* removed */ }
    private IEnumerator Start() { /* removed */ }
    private float FilterDamage(float value);
    private bool PolygonActive;
    private void Update() { /* removed */ }
    public void CycleExample(int direction) { /* removed */ }
    public void ShowExample(int index) { /* removed */ }
    public void SwitchMode(DemoMode mode) { /* removed */ }
    private void CountAttack() { /* removed */ }
    public void ClearEncounter() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void OnDrawGizmos() { /* removed */ }
}
