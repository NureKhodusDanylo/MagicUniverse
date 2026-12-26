// Intentionally broken: the implementation was removed.
public sealed class EmeraldBiome : MonoBehaviour
{
    public const int Biome;
    public enum EmeraldPhase { /* removed */ }
    private const float DownpourSeconds;
    private const float ThunderstormSeconds;
    private const float FloodPeakSeconds;
    private const float DrainingSeconds;
    private const float HumidLullSeconds;
    private const float LightningMinInterval;
    private const float LightningMaxInterval;
    private const float DownpourStartFloodDefault;
    private const float DownpourForcedStartFlood;
    private const float ThunderstormEndDownpourFlood;
    private const float LullFloodDefault;
    private const float LullRainDefault;
    private const float PeakRainDefault;
    private const float DrainRainTarget;
    private const float CellSize;
    private const float BuildRadius;
    private const float DropRadius;
    private const int MaxActivePools;
    private const float MinPoolSpacing;
    private const float HollowSearchRadius;
    private const float ScanInterval;
    private const float EmptyRetryInterval;
    private const float PoolBuildInterval;
    private const float EnemyAcidInterval;
    private const int Seed;
    private static readonly Color AcidToastColor;
    private static readonly Color LightningToastColor;
    public static readonly List<AcidPool> Pools;
    public static bool Here { /* removed */ }
    public static EmeraldPhase CurrentPhase { /* removed */ }
    public static float CurrentFloodLevel { /* removed */ }
    public static float CurrentRainLevel { /* removed */ }
    public static EmeraldBiome Instance { /* removed */ }
    private static bool mageInAcidLastFrame;
    private static float lastMageHitAt;
    private static float nextMageAcidTickAt;
    private struct PendingPoolRequest
    {
        public Vector2Int cell;
        public Vector3 seedPos;
        public int seed;
        public float distSq;
    }
    private readonly Dictionary<Vector2Int, bool> scannedCells;
    private readonly Queue<PendingPoolRequest> pendingPools;
    private readonly List<PendingPoolRequest> candidateScratch;
    private readonly List<Vector2Int> farCellScratch;
    private readonly List<Enemy> acidHitEnemies;
    private EmeraldRain rain;
    private Transform mage;
    private float phaseTimer;
    private float downpourStartFlood;
    private float peakRainTarget;
    private float lullFloodTarget;
    private float lullRainTarget;
    private float nextScanAt;
    private float nextPoolBuildAt;
    private float nextEnemyAcidTickAt;
    private float nextLightningAt;
    private float awayTimer;
    private int poolSeedCounter;
    private static void ResetStatics() { /* removed */ }
    private static void RegisterSceneBinding() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Bootstrap() { /* removed */ }
    private void Awake() { /* removed */ }
    private void OnEnable();
    private void OnDisable() { /* removed */ }
    public static bool InEmerald(Vector3 point);
    public static bool IsPointInAcid(Vector3 point, float pad, out float submergeDepth) { /* removed */ }
    private void Update() { /* removed */ }
    private void HandleLeftEmerald() { /* removed */ }
    private void UpdateCycle() { /* removed */ }
    private void StartDownpourPhase(float startFlood) { /* removed */ }
    private void StartThunderstormPhase() { /* removed */ }
    private void StartFloodPeakPhase(float rainTarget) { /* removed */ }
    private void StartDrainingPhase() { /* removed */ }
    private void StartHumidLullPhase(float rainTarget, float floodTarget) { /* removed */ }
    public void ForceDownpourAndFlood() { /* removed */ }
    public void ForcePeakFlood() { /* removed */ }
    public void ForceThunderstormEvent() { /* removed */ }
    public void StrikeNearestEnemyWithLightning() { /* removed */ }
    public void StrikeLightningAhead() { /* removed */ }
    public void ForceDrainCalm() { /* removed */ }
    public void SpawnPoolAhead() { /* removed */ }
    private bool EnsureMageAndRain() { /* removed */ }
    private void ScanForHollows(bool forceNow) { /* removed */ }
    private void ProcessPendingPools(bool buildOneImmediately) { /* removed */ }
    private bool TryMakeRoomForPool(float candidateDist, bool forceReplaceFar) { /* removed */ }
    private void RemoveFarthestPool() { /* removed */ }
    private int FindFarthestPoolIndex(out float farthestDist) { /* removed */ }
    private void PruneFarScannedCells() { /* removed */ }
    private void PrunePools(bool dropFar) { /* removed */ }
    private void PushTargetsToPools(bool snap) { /* removed */ }
    private void CheckAcidHazards() { /* removed */ }
    private void SpawnSplash(Vector3 worldPos, float scale) { /* removed */ }
    private void ScheduleStormBolt() { /* removed */ }
    private Enemy FindStormTargetEnemy(float maxRadius, bool preferUncharged) { /* removed */ }
    private static Vector2Int Cell(Vector3 point);
    private static Vector3 CellSeedSpot(Vector2Int cell);
    private static float FlatSq(Vector3 offset);
    private static bool HasNearbyPool(Vector3 spot, float minSpacing) { /* removed */ }
    public static bool Crowded(Vector3 spot, float radius) { /* removed */ }
}
