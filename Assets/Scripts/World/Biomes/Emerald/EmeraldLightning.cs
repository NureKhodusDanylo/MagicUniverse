// Intentionally broken: the implementation was removed.
public static class EmeraldLightning
{
    internal static readonly Color CoreWhite;
    internal static readonly Color ElectricCyan;
    internal static readonly Color ElectricBright;
    internal static readonly Color ElectricTurquoise;
    internal static readonly Color HyperEmerald;
    internal static readonly Color ChartreuseSpark;
    internal static readonly Color StormViolet;
    internal static readonly Color DeepAzure;
    private static readonly int BaseColorId;
    private static readonly int LegacyColorId;
    private static Material boltCoreMaterial;
    private static Material boltAuraMaterial;
    private static Material boltCoronaMaterial;
    private static Mesh energyRingMesh;
    private static readonly List<Enemy> enemyHitScratch;
    private static readonly HashSet<Enemy> enemySeenScratch;
    private static void ResetStatics() { /* removed */ }
    internal static Material BoltCoreMaterial { /* removed */ }
    internal static Material BoltAuraMaterial { /* removed */ }
    internal static Material BoltCoronaMaterial { /* removed */ }
    internal static Mesh EnergyRingMesh() { /* removed */ }
    public static void ScheduleStrike(Vector3 targetPos, Enemy targetEnemy { /* removed */ }
    public static void StrikeImmediate(Vector3 targetPos, Enemy targetEnemy { /* removed */ }
    internal static Vector3 SnapToSurfaceOrWater(Vector3 pos, out bool waterHit) { /* removed */ }
    internal static LineRenderer CreateBeamLine(Transform parent, string lineName, int pointCount, float width, Color startColor, Color endColor) { /* removed */ }
    internal static void WriteJaggedArc(LineRenderer line, Vector3 from, Vector3 to, int segments, float jagScale, Color startColor, Color endColor) { /* removed */ }
    private static Material CreateUnlitBoltMaterial(string matName, Color tint, bool additive, int queueOffset) { /* removed */ }
    private static void CollectHitEnemies(Vector3 pos, Enemy targetEnemy, List<Enemy> results) { /* removed */ }
    private static void AddOutwardTriangle(List<Vector3> verts, Vector3 a, Vector3 b, Vector3 c, Vector3 interiorRef) { /* removed */ }
    private sealed class LightningStrikeSequence : MonoBehaviour
    {
        private const int TelegraphSpikeCount;
        private const int FulguriteCount;
        private const int TrunkPoints;
        private const int GroundArcCount;
        private const float BoltHeight;
        private const float SkyPortalHeight;
        private const float BoltFlickerSeconds;
        private const float FulguriteHoldSeconds;
        private const float FulguriteSinkSeconds;
        private struct FulguriteShard
        {
            public Transform transform;
            public Vector3 targetScale;
            public Vector3 groundedPos;
        }
        private Vector3 impactPos;
        private Enemy targetEnemy;
        private float warningDuration;
        private float elapsed;
        private float impactAge;
        private float nextSparkAt;
        private float nextTelegraphArcAt;
        private float nextLeaderArcAt;
        private float nextFulguriteArcAt;
        private float nextGroundArcAt;
        private float reticleAngle;
        private bool waterHit;
        private bool locked;
        private bool detonated;
        private Transform telegraphRoot;
        private LineRenderer reticleLine;
        private LineRenderer innerReticleLine;
        private LineRenderer telegraphArcLine;
        private LineRenderer leaderBeamLine;
        private Transform skyPortalRing;
        private MeshRenderer skyPortalRenderer;
        private MaterialPropertyBlock skyPortalBlock;
        private readonly Transform[] telegraphSpikes;
        private Light telegraphLamp;
        private Transform boltRoot;
        private Transform boltMeshesRoot;
        private MeshRenderer coreBoltRenderer;
        private MeshRenderer outerBoltRenderer;
        private MeshRenderer coronaBoltRenderer;
        private Mesh coreBoltMesh;
        private Mesh outerBoltMesh;
        private Mesh coronaBoltMesh;
        private MaterialPropertyBlock coreBoltBlock;
        private MaterialPropertyBlock outerBoltBlock;
        private MaterialPropertyBlock coronaBoltBlock;
        private LineRenderer spiralRibbonLine;
        private Transform impactDome;
        private MeshRenderer impactDomeRenderer;
        private MaterialPropertyBlock impactDomeBlock;
        private Transform shockRingA;
        private MeshRenderer shockRingARenderer;
        private MaterialPropertyBlock shockRingABlock;
        private Transform shockRingB;
        private MeshRenderer shockRingBRenderer;
        private MaterialPropertyBlock shockRingBBlock;
        private readonly LineRenderer[] groundArcs;
        private Transform fulguriteRoot;
        private readonly FulguriteShard[] fulgurites;
        private Light fulguriteLamp;
        private LineRenderer fulguriteArcLine;
        public void Initialize(Vector3 snappedPos, Enemy target, float warnDuration, bool startsInWater) { /* removed */ }
        private void Update() { /* removed */ }
        private void OnDestroy() { /* removed */ }
        private void ReleaseBoltMeshes() { /* removed */ }
        private void BuildTelegraphVisuals() { /* removed */ }
        private void UpdateTelegraph(float dt) { /* removed */ }
        private void UpdateTelegraphVisuals(float progress, float dt) { /* removed */ }
        private void Detonate() { /* removed */ }
        private void SpawnImpactEffects() { /* removed */ }
        private void ApplyImpactGameplay() { /* removed */ }
        private void BuildBoltLayers() { /* removed */ }
        private void WriteGroundSpiderArc(LineRenderer arc, int index, Color endColor) { /* removed */ }
        private static Vector3[] BuildJaggedPolyline(Vector3 from, Vector3 to, int pointCount, float minJag, float maxJag) { /* removed */ }
        private static Vector3 SamplePolyline(Vector3[] pts, float t) { /* removed */ }
        private MeshRenderer CreateBoltLayer(string layerName, Mesh mesh, Material material) { /* removed */ }
        private void UpdateBoltFlicker(float dt) { /* removed */ }
        private static void UpdateShockRing( Transform ring, MeshRenderer renderer, MaterialPropertyBlock block, float t, float spinDelta, Color cStart, Color cEnd) { /* removed */ }
        private void SpawnFulgurites() { /* removed */ }
        private void UpdateFulgurites(float dt) { /* removed */ }
        private float SampleStrikeSurfaceY(float wx, float wz) { /* removed */ }
        private static Mesh BuildBoltMesh( string meshName, Vector3[] trunk, List<Vector3[]> primaryBranches, List<Vector3[]> extraBranches, float trunkStartRadius, float trunkEndRadius, float primaryStartRadius, float primaryEndRadius, float extraStartRadius, float extraEndRadius) { /* removed */ }
        private static void AppendPrismChain(List<Vector3> verts, Vector3[] pts, float startRadius, float endRadius) { /* removed */ }
    }
}
public sealed class EnemyStormCharge : MonoBehaviour
{
    public const int MaxStacks;
    public const int LevelsPerStack;
    public const float ChargeDuration;
    private const float ArcInterval;
    private const float PunchDuration;
    private const float DeathFadeSeconds;
    public int ChargeStacks { /* removed */ }
    public int TotalBonusLevels { /* removed */ }
    private Enemy owner;
    private EnemyLevelData levelData;
    private EnemyStateManager mover;
    private bool hasBaseline;
    private int baseLevel;
    private float baseHP;
    private float baseDamage;
    private float baseSize;
    private float baseSpeed;
    private float expiresAt;
    private float punchTimer;
    private float nextArcAt;
    private float orbitPhase;
    private bool deathHandled;
    private float deathTimer;
    private Transform visualRoot;
    private TextMeshPro badge;
    private readonly Transform[] crystals;
    private LineRenderer hexRing;
    private LineRenderer outerStarRing;
    private LineRenderer primaryArc;
    private LineRenderer bridgeArc;
    private ParticleSystem sparks;
    private Light chargeLight;
    private readonly Vector3[] crystalWorldPositions;
    public static void ApplyCharge(Enemy enemy, int bonusLevels { /* removed */ }
    private void Awake() { /* removed */ }
    private void ApplyInternal(Enemy targetEnemy, int bonusLevels) { /* removed */ }
    private void Update() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void UpdateVisualLayout() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private void EnsureVisuals() { /* removed */ }
    private void RefreshVisualState() { /* removed */ }
    private void UpdateOrbitingCrystals(Vector3 center, float bodyRadius) { /* removed */ }
    private void UpdateGroundRings(float bottomY, float bodyRadius) { /* removed */ }
    private void UpdateSparksAndLight(Vector3 center) { /* removed */ }
    private void UpdateCracklingArcs(Vector3 center) { /* removed */ }
    private void UpdateOverheadBadge(Vector3 center, float topY) { /* removed */ }
    private void ComputeEnemyMetrics(out Vector3 center, out float topY, out float bottomY, out float radius) { /* removed */ }
    private bool IsOwnedVisualTransform(Transform candidate) { /* removed */ }
    private float ReadMaxWeaponDamage() { /* removed */ }
    private void HandleDeath(float dt) { /* removed */ }
    private void HandleExpired() { /* removed */ }
    private void CleanupVisualObjects() { /* removed */ }
}
