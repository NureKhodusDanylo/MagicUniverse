// Intentionally broken: the implementation was removed.
public sealed class FormationEnemySpawner : MonoBehaviour
{
    public enum SpawnMode { /* removed */ }
    public SpawnMode mode;
    public LocationWaveSettings waves;
    public GameObject skeletonPrefab;
    public EnemyTacticsSettings tactics;
    private System.Random spawnRandom;
    private EnemyTacticsSettings runtimeTactics;
    private EnemyTacticsSettings Behavior;
    public EnemyFormationSettings[] formations;
    public BiomeFormationDatabase biomeFormations;
    public bool debugNameplates;
    public Transform playerTransform;
    public GenerateEnvironmental biomeSource;
    public EnemyFormationDemo formationDemo;
    public int seed;
    public float chunkSize;
    public float spawnRadius;
    public float safeRadius;
    public float minSpawnDistance;
    public float preferredSpawnDistance;
    public bool avoidCameraView;
    public int maxAliveEnemies;
    public float respawnInterval;
    public float updateInterval;
    public LayerMask groundLayer;
    public List<Transform> exclusionZones;
    public float exclusionRadius;
    public float baseHP;
    public float distancePerLevel;
    public Vector3 worldCenter;
    public EnemyProgressionSettings progression;
    public int maxSquads;
    public float squadSpacing;
    public float compositionChance;
    public float pressurePerCycle;
    public float maxPressure;
    public float PressureAt(Vector3 position);
    private float pressure;
    private int MaxAlive;
    private int MaxSquadsNow;
    private sealed class Squad
    {
        public GameObject root;
        public readonly List<Enemy> members;
        public Vector3 center;
        public float respawnAt;
        public float cleanupDelay;
    }
    private readonly Dictionary<Vector2Int, Squad> squads;
    private const int LaneKeyBase;
    private static readonly string[] CompassNames { /* removed */ }
    private int laneSerial, pendingPulses, lastPulseCount;
    private float nextPulseAt, lastPulseAt, nextAmbientAt, safeSince;
    private LocationWaveSettings.Pattern lastPattern;
    private WaveDirector.Wave wave;
    private int pulseIndex, ring;
    private readonly Dictionary<string, GameObject> prefabsByName;
    public int AliveCount { /* removed */ }
    public int SquadCount;
    public readonly int[] SpawnedByBiome;
    private Coroutine loop;
    public bool PreviewPaused { /* removed */ }
    private List<Enemy> waveBodies;
    private readonly HashSet<Enemy> waveKilled;
    private int waveOf;
    private Vector3 lastWaveKill;
    private float enteredAt;
    private const float QuietSeconds;
    private const float PressingInterval;
    private void OnEnable() { /* removed */ }
    private void OnEnemyDefeated(Enemy enemy) { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void Update() { /* removed */ }
    private IEnumerator Stream() { /* removed */ }
    public int BiomeAt(Vector3 point) { /* removed */ }
    private void TickSpawning() { /* removed */ }
    private void RefreshSquads() { /* removed */ }
    private void TickWaves() { /* removed */ }
    private void IndexPrefabs() { /* removed */ }
    public void LaunchTrial(WaveDirector.Wave trial, List<Enemy> collect, System.Action launched) { /* removed */ }
    private IEnumerator TrialPulses(WaveDirector.Wave trial, List<Enemy> collect, System.Action launched) { /* removed */ }
    private static int LivingIn(List<Enemy> enemies, int from) { /* removed */ }
    private LocationWaveSettings.Pattern FindPattern(string name) { /* removed */ }
    private List<(GameObject prefab, SquadBand band, string archetype)> PulseRoster(List<WaveDirector.Entry> pulse) { /* removed */ }
    private IEnumerator LaunchSignature(LocationWaveSettings.Pattern pattern, List<(GameObject prefab, SquadBand band, string archetype)> roster, int cap, string name, List<Enemy> collect { /* removed */ }
    private const float CrowdInterval;
    public bool LaunchCrowd(CrowdFigure figure, List<(GameObject prefab, SquadBand band, string archetype)> roster, string name, List<Enemy> collect, out int size) { /* removed */ }
    private void SetWavePursuit(float distance) { /* removed */ }
    private void RemoveUnseenSquads() { /* removed */ }
    private static bool Seen(Squad squad) { /* removed */ }
    private int patternsRunning;
    private IEnumerator LaunchPattern(LocationWaveSettings.Pattern pattern, float scale, int cap, List<Enemy> collect { /* removed */ }
    private IEnumerator LaunchPatternLanes(LocationWaveSettings.Pattern pattern, float scale, int cap, List<Enemy> collect { /* removed */ }
    public int WaveLocation;
    public int WaveLeft;
    public int WavePulses { /* removed */ }
    public int PulsesLeft;
    public int SpawnHunters(Vector3 side, int count, List<Enemy> collect) { /* removed */ }
    private int LivingWaveBodies() { /* removed */ }
    private void Crossed(int location) { /* removed */ }
    private void CheckPacified() { /* removed */ }
    private int FrontLane() { /* removed */ }
    private Vector3 LaneDirection(int lane) { /* removed */ }
    private string LaneName(int lane) { /* removed */ }
    private int SpawnLaneSquad(int lane, float distance, int count, string patternName, int squadSet { /* removed */ }
    private static string CapKey(GameObject prefab, string archetype) { /* removed */ }
    private int CapOf(string key) { /* removed */ }
    private static int AliveCapped(string key) { /* removed */ }
    private List<(GameObject prefab, SquadBand band, string archetype)> BuildRoster(int biome, Vector3 center, int count, out SquadComposition plan, bool composed { /* removed */ }
    private bool TryLaneColumn(Vector3 center, Vector3 direction, int count, float bodyScale, out List<Vector3> positions) { /* removed */ }
    private void Hurry(EnemyTacticsSettings tactics) { /* removed */ }
    private bool TrySpawnSquad(Vector2Int key, float size) { /* removed */ }
    private bool TrySpawnComposition(Vector2Int key, Vector3 center, int biome, SquadComposition plan) { /* removed */ }
    private Squad SpawnRoster(Vector2Int key, int biome, List<(GameObject prefab, SquadBand band, string archetype)> roster, List<Vector3> positions, SquadComposition plan, string squadName, bool march) { /* removed */ }
    public List<Enemy> SpawnArenaSquad(SquadComposition plan, int biome, IList<Vector3> positions, Transform parent, Transform target, int level, float hpMultiplier, float damageMultiplier, string id, int seed, int eliteIndex { /* removed */ }
    private EnemyFormationSettings OuterRing(SquadComposition plan, List<GameObject> shooters) { /* removed */ }
    private static float AttackReach(GameObject prefab) { /* removed */ }
    private EnemyTacticsSettings.MobRule MobFor(GameObject prefab) { /* removed */ }
    private EnemyFormationSettings MovementOf(GameObject prefab) { /* removed */ }
    private bool CrowdsAnotherSquad(Vector3 point) { /* removed */ }
    private float BodyScale(GameObject prefab, Vector3 point) { /* removed */ }
    private bool TryScatter(Vector3 center, int biome, int count, float bodyScale, out List<Vector3> positions) { /* removed */ }
    private int Sector(Vector3 point, int count) { /* removed */ }
    private EnemyTacticsSettings.MobRule PickMob(System.Random random, int biome, int level) { /* removed */ }
    private static bool ValidMob(EnemyTacticsSettings.MobRule mob, int biome, int level);
    public bool TryGround(Vector3 point, out Vector3 ground) { /* removed */ }
    private bool Excluded(Vector3 point) { /* removed */ }
    private static void PlaySpawnEffect(GameObject instance, int biome, int order) { /* removed */ }
    private static bool InCameraView(Vector3 point) { /* removed */ }
    private static float FlatDistance(Vector3 a, Vector3 b);
    private void RemoveSquad(Squad squad) { /* removed */ }
    public void ClearSquads() { /* removed */ }
}
