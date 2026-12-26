// Intentionally broken: the implementation was removed.
public sealed class LavaFissure : MonoBehaviour
{
    private const float GrowDuration;
    private const float SubsideDuration;
    private const float FrontWidth;
    private const float TailWidth;
    private const float DamageInterval;
    private const float BankOuterMargin;
    private static readonly Color ScorchColor;
    private static readonly Color CrustColor;
    private static readonly Color LavaBaseColor;
    private static readonly Color CoreBaseColor;
    private static readonly Color CooledLavaColor;
    private static readonly Color CooledCoreColor;
    private static readonly Color ParticleColor;
    private static readonly Color SparkColor;
    private static readonly Color LampColor;
    private static readonly int BaseColorId;
    private static readonly int LegacyColorId;
    private static readonly int EmissionColorId;
    public Vector3 Centre { /* removed */ }
    public float Reach { /* removed */ }
    public bool Boiling { /* removed */ }
    public bool Closing { /* removed */ }
    public bool IsClosed { /* removed */ }
    private struct SpineStation
    {
        public Vector2 xz;
        public Vector2 dir;
        public Vector2 norm;
        public float halfWidth;
        public float groundY;
        public float ceilingY;
        public float pathT;
    }
    private sealed class Spine
    {
        public SpineStation[] stations;
        public int rootMainIndex;
        public int side;
    }
    private struct Segment
    {
        public Vector2 a;
        public Vector2 b;
        public float widthA;
        public float widthB;
        public float groundYA;
        public float groundYB;
        public float ceilingYA;
        public float ceilingYB;
        public float pathTA;
        public float pathTB;
        public float weight;
    }
    private sealed class AnimatedMesh
    {
        public Mesh mesh;
        public MeshRenderer renderer;
        public Vector3[] closedVerts;
        public Vector3[] fullVerts;
        public Vector3[] nowVerts;
        public float[] vertPathT;
        public bool settledOpen;
    }
    private sealed class CrustSlab
    {
        public Transform transform;
        public Vector3 closedPos;
        public Vector3 openPos;
        public Vector3 baseScale;
        public float baseYaw;
        public float bobPhase;
        public float bobSpeed;
        public float pathT;
    }
    private struct BankCrestPoint
    {
        public Vector2 xz;
        public Vector2 outward;
        public float crestHeight;
        public float groundY;
        public float pathT;
    }
    private struct CachedTerrain
    {
        public Terrain terrain;
        public float minX;
        public float minZ;
        public float maxX;
        public float maxZ;
        public float originY;
    }
    private static readonly List<CachedTerrain> terrainCache;
    private static int lastTerrainFrame;
    private static float nextMageBurnAt;
    private static float lastMageHitAt;
    private static Material sharedObsidianMat;
    private static Material sharedLavaMat;
    private static Material sharedCoreMat;
    private readonly List<Spine> spines;
    private readonly List<Mesh> ownedMeshes;
    private readonly List<CrustSlab> slabs;
    private readonly List<Enemy> burnCandidates;
    private readonly HashSet<Enemy> hitThisTick;
    private Segment[] segments;
    private float totalSegmentWeight;
    private AnimatedMesh scorchMesh, lavaMesh, coreMesh, bankMesh, shardsMesh;
    private MaterialPropertyBlock lavaBlock, coreBlock;
    private ParticleSystem lavaParticles, smokeParticles;
    private Light lamp;
    private int lastTerrainIndex;
    private float phase;
    private float growDelay;
    private float growElapsed;
    private float growProgress;
    private float closeProgress;
    private float closeElapsed;
    private float damageTimer;
    private float lavaParticleCarry;
    private float tipParticleCarry;
    private float smokeParticleCarry;
    private bool initialPopDone;
    private bool mageInsideLastFrame;
    private static void ResetStatics() { /* removed */ }
    public static LavaFissure Build(Transform parent, Vector3 centre, int seed, bool startOpen { /* removed */ }
    public bool Nearest(Vector3 point, out Vector3 onCrack, out float gap) { /* removed */ }
    public bool SampleOpen(out Vector3 at);
    public void PulseSurge(int burstParticles { /* removed */ }
    public void Subside() { /* removed */ }
    public bool Covers(Vector3 point, float margin { /* removed */ }
    private static void EnsureSharedMaterials() { /* removed */ }
    private void Compose(int seed) { /* removed */ }
    private void GenerateSpines(System.Random rng) { /* removed */ }
    private void ComputeSpineCeilingHeights(SpineStation[] st, float? anchorStartCeilingY { /* removed */ }
    private static void ComputeTangents(SpineStation[] st) { /* removed */ }
    private enum RibbonKind { /* removed */ }
    private void BuildRibbons(System.Random rng) { /* removed */ }
    private AnimatedMesh CreateRibbon(string name, Material material, RibbonKind kind, float widthScale, float extraWidth, float closedLift, float sideOpenLift, float centerOpenLift, float branchOffset, bool capEnds, bool coreMeander, float corePhase) { /* removed */ }
    private List<BankCrestPoint> BuildObsidianBank(System.Random rng) { /* removed */ }
    private List<Vector2> BuildEulerPerimeter() { /* removed */ }
    private List<Vector2> ResampleAndSmoothPerimeter(List<Vector2> rawLoop, float targetSpacing) { /* removed */ }
    private void BuildObsidianShards(System.Random rng, List<BankCrestPoint> crestPoints) { /* removed */ }
    private void BuildCrustSlabs(System.Random rng) { /* removed */ }
    private void BuildEffects() { /* removed */ }
    private void Update() { /* removed */ }
    private float EvaluateStemOpen(float pathT) { /* removed */ }
    private void ApplyVisualState(bool forceMeshes) { /* removed */ }
    private void EmitTipParticles(int count) { /* removed */ }
    private void EmitLavaParticles(int count) { /* removed */ }
    private void EmitSmokePuffs(int count) { /* removed */ }
    private bool TrySampleActivePointOnSpines(float widthSpread, float heightOffset, out Vector3 worldPos) { /* removed */ }
    private void CheckMageStepBurn() { /* removed */ }
    private void BurnEnemies() { /* removed */ }
    private AnimatedMesh CreateAnimatedMesh(string name, Material material, Vector3[] closedVerts, Vector3[] fullVerts, Vector2[] uvs, float[] vertPathT, bool castShadows, bool upNormals) { /* removed */ }
    private void UpdateStemMesh(AnimatedMesh anim, float widthMultiplier, bool recalculateNormals, bool force) { /* removed */ }
    private float DistToSpineChannel(Spine spine, Vector2 p, float minTipRadius { /* removed */ }
    private float SmoothFieldDist(Vector2 p) { /* removed */ }
    private Vector2 SmoothFieldGrad(Vector2 p) { /* removed */ }
    private float SampleChannelCeilingNear(Vector2 p, out float pathT) { /* removed */ }
    private static void RefreshTerrainCacheIfNeeded() { /* removed */ }
    private float LocalGround(float localX, float localZ) { /* removed */ }
    private static Vector2 Rotate2D(Vector2 v, float rad) { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
