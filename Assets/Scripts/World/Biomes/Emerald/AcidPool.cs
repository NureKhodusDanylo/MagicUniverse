// Intentionally broken: the implementation was removed.
public sealed class AcidPool : MonoBehaviour
{
    private const int Sectors;
    private const int WaterRings;
    private const int SkirtRing;
    private const int TotalRings;
    private const int ProfileSteps;
    private const int FoamSegments;
    private const int StreamStations;
    private const float CullDistance;
    private const float DetailUpdateDistance;
    private const float LampDistance;
    private const float MinVisibleFill;
    private const float MinHazardFill;
    private const float PlayerClearanceAboveWater;
    private static readonly float[] InitialGridFactors { /* removed */ }
    private static readonly float[] DescentStepSizes { /* removed */ }
    private static readonly float[] RimProbeDistances { /* removed */ }
    private static readonly float[] HexDirX { /* removed */ }
    private static readonly float[] HexDirZ { /* removed */ }
    private static readonly float[] RimCos12;
    private static readonly float[] RimSin12;
    private static readonly float[] OctRingCos8;
    private static readonly float[] OctRingSin8;
    private static readonly float[] rimPeakBuffer;
    private static readonly Color WaterBaseColor;
    private static readonly Color WaterEmissionColor;
    private static readonly Color CoreCenterColor;
    private static readonly Color CoreEdgeColor;
    private static readonly Color FoamColor;
    private static readonly Color CausticColor;
    private static readonly Color StreamColor;
    private static readonly Color StreamEmissionColor;
    private static readonly Color StreamBankColor;
    private static readonly Color CrystalColor;
    private static readonly Color RockColor;
    private static readonly Color ScumColor;
    private static readonly Color BubbleColor;
    private static readonly Color SplashColor;
    private static readonly Color MistColorA;
    private static readonly Color MistColorB;
    private static readonly Color LampColor;
    private static readonly int BaseColorId;
    private static readonly int LegacyColorId;
    private static readonly int EmissionColorId;
    private struct CachedTerrain
    {
        public Terrain terrain;
        public float minX, minZ, maxX, maxZ, originY;
    }
    private struct StreamStation
    {
        public Vector2 xz;
        public Vector2 norm;
        public float halfWidth;
        public float centerGroundLocalY;
        public float leftGroundLocalY;
        public float rightGroundLocalY;
        public float u;
    }
    private sealed class RunoffStream
    {
        public int sectorIndex;
        public StreamStation[] stations;
    }
    private sealed class FloatingPlate
    {
        public Transform transform;
        public MeshRenderer renderer;
        public float angle;
        public float normRadius;
        public Vector3 baseScale;
        public float yaw;
        public float spinSpeed;
        public float bobPhase;
        public float bobSpeed;
    }
    private static readonly List<CachedTerrain> terrainCache;
    private static int lastTerrainFrame;
    private static int lastTerrainIndex;
    private static Material sharedWaterMat;
    private static Material sharedCoreMat;
    private static Material sharedFoamMat;
    private static Material sharedCausticMat;
    private static Material sharedStreamMat;
    private static Material sharedStreamBankMat;
    private static Material sharedCrystalMat;
    private static Material sharedRockMat;
    private static Material sharedScumMat;
    private static Material sharedBubbleMat;
    private static Texture2D sharedCoreGradientTex;
    private static Mesh sharedSplashRingMesh;
    public Vector3 Centre { /* removed */ }
    public float BottomY { /* removed */ }
    public float MaxDepth { /* removed */ }
    public float MaxRadius { /* removed */ }
    public float FillLevel { /* removed */ }
    public float CurrentWaterY { /* removed */ }
    public float CurrentRadius { /* removed */ }
    private readonly List<Mesh> ownedMeshes;
    private readonly List<MeshRenderer> allRenderers;
    private readonly List<RunoffStream> streams;
    private readonly List<FloatingPlate> plates;
    private float[] sectorAngles;
    private float[] sectorCos;
    private float[] sectorSin;
    private float[] sectorRadii;
    private float[,] profileLocalY;
    private float profileMaxRadius;
    private float[] sectorCrestR;
    private float[] sectorCrestY;
    private float[] shoreR;
    private float[] shoreWaterY;
    private float[] rawShoreYScratch;
    private float avgContourRadius;
    private float maxContourRadius;
    private float safeCausticR;
    private Mesh coreMesh, waterMesh, foamMesh, causticMesh, streamMesh, streamBankMesh;
    private MeshRenderer coreRenderer, waterRenderer, foamRenderer, causticRenderer;
    private MeshRenderer streamRenderer, streamBankRenderer, crystalsRenderer, rocksRenderer;
    private Transform causticTransform;
    private MaterialPropertyBlock waterBlock, coreBlock, causticBlock;
    private Vector3[] waterNodes, coreNodes;
    private Vector3[] waterWorkingVerts, coreWorkingVerts;
    private int[] basinTriNodeMap;
    private float[] foamAngles, foamInnerOffsets, foamOuterOffsets;
    private Vector3[] foamNodes, foamWorkingVerts;
    private int[] foamTriNodeMap;
    private Vector3[] streamNodes, streamWorkingVerts;
    private int[] streamTriNodeMap;
    private ParticleSystem bubbleParticles, splashParticles, mistParticles;
    private Light lamp;
    private float targetFill;
    private float targetRain;
    private float rainLevel;
    private float phase;
    private float bubbleCarry;
    private float splashCarry;
    private float mistCarry;
    private float lastWaterMeshFill;
    private float lastStreamRain;
    private const float BankOpenSeconds;
    private float bankReveal, flowReveal, shoreReveal, shownBankReveal;
    private readonly List<Vector3> bankFullList;
    private readonly List<float> bankUList;
    private Vector3[] bankFull, bankCentre, bankWorking;
    private float[] bankU;
    private Vector3 crystalsHome, rocksHome;
    private static float Along(float reveal, float u);
    private float lastExternalCullAt;
    private float externalDistSq;
    private bool isFarCulled;
    private bool visualCulled;
    private bool cullInitialized;
    private static void ResetStatics() { /* removed */ }
    public static void RefreshTerrainCacheIfNeeded() { /* removed */ }
    public static float SampleGroundFast(float wx, float wz, float fallbackY) { /* removed */ }
    private static bool TrySampleGroundFast(float wx, float wz, out float y) { /* removed */ }
    public static bool TryFindHollow( Vector3 seedPos, float searchRadius, out Vector3 hollowBottom, out float rimHeight, out float maxDepth, out float estRadius) { /* removed */ }
    private static void FindLowestSeedPoint(Vector3 seedPos, float searchRadius, ref float bestX, ref float bestY, ref float bestZ) { /* removed */ }
    private static void DescendToHollowBottom(ref float bestX, ref float bestY, ref float bestZ) { /* removed */ }
    private static bool TryMeasureHollowRim(Vector3 bottom, out float rimHeight, out float lowerQuarterPeak, out float minSampleY) { /* removed */ }
    public static AcidPool Build( Vector3 bottomPos, float maxDepth, float estRadius, int seed, float initialFill { /* removed */ }
    public void SetTargets(float fillTarget, float rainTarget, bool snap { /* removed */ }
    public bool Covers(Vector3 point, float pad, out float submergeDepth) { /* removed */ }
    public void OnDistanceCull(float distSq) { /* removed */ }
    private void Compose(int seed, float initialFill, float initialRain) { /* removed */ }
    private void ComputeValleyContour() { /* removed */ }
    private float FindFirstShoreIntersection(int s, float targetY, float crestR) { /* removed */ }
    private List<int> SelectSteepestRunoffSectors(int maxCount) { /* removed */ }
    private void BuildRunoffStreams(System.Random rng) { /* removed */ }
    private void BuildWaterAndCoreMeshes(System.Random rng) { /* removed */ }
    private void BuildFoamMesh(System.Random rng) { /* removed */ }
    private void BuildCausticMesh(System.Random rng) { /* removed */ }
    private void BuildStreamMeshes() { /* removed */ }
    private void BuildSingleStreamBank(StreamStation[] st, List<Vector3> verts, List<Vector2> uvs) { /* removed */ }
    private void BuildShoreDecorations(System.Random rng) { /* removed */ }
    private void BuildFloatingPlates(System.Random rng) { /* removed */ }
    private void BuildEffects() { /* removed */ }
    private void Update() { /* removed */ }
    private void AdvanceReveal(float dt) { /* removed */ }
    private void ShowBanks() { /* removed */ }
    private float ComputeEffectiveDistSq() { /* removed */ }
    private void SyncFillDerivedMetrics() { /* removed */ }
    private void UpdateShoreContour(float localWaterY) { /* removed */ }
    private void ApplyCullingState(float distSq) { /* removed */ }
    private void UpdateWaterVisuals(float dt, bool animateSurface) { /* removed */ }
    private void UpdateStreamMesh(float t, float localWaterY) { /* removed */ }
    private void UpdateFloatingPlates(float dt, float t, float localWaterY) { /* removed */ }
    private void UpdateEffects(float dt, float distSq) { /* removed */ }
    private float SampleProfileLocalY(int s, float radius) { /* removed */ }
    private static void SectorFloatToLerp(float sectorFloat, out int s0, out int s1, out float t) { /* removed */ }
    private static float AngleToSectorFloat(float angle);
    private static float SampleSectorArray(float[] values, float angle) { /* removed */ }
    private float SampleProfileLocalYBySectorFloat(float sectorFloat, float radius) { /* removed */ }
    private float SampleProfileLocalYByAngle(float angle, float radius);
    private float SampleWaterYAtSectorRadius(int s, float radius, float localWaterY) { /* removed */ }
    private float SampleWaterYAtSectorFloat(float sectorFloat, float radius, float localWaterY) { /* removed */ }
    private float SampleWaterYAtAngleRadius(float angle, float radius, float localWaterY);
    private float SampleLiveShoreRadius(float angle);
    private float SampleContourRadius(float angle);
    private Vector3 SampleRandomPoolWorldPoint(float maxRadiusFactor) { /* removed */ }
    private static float ComputeStreamWidthScale(float rain);
    private Bounds ComputeBasinBounds() { /* removed */ }
    private Bounds ComputeFullStreamAndBasinBounds() { /* removed */ }
    private MeshRenderer CreateMeshChild(string childName, Mesh mesh, Material mat, Bounds localBounds, bool receiveShadows, bool castShadows { /* removed */ }
    private static void PauseParticleSystem(ParticleSystem ps) { /* removed */ }
    private static void ResumeParticleSystem(ParticleSystem ps) { /* removed */ }
    private static void EnsureSharedMaterials() { /* removed */ }
    private static void ConfigureUrpTransparent(Material mat, int renderQueue) { /* removed */ }
    private static Texture2D BuildSharedCoreGradientTexture() { /* removed */ }
    private static Mesh BuildSharedSplashRingMesh() { /* removed */ }
    private static float[] BuildCircleCos(int count) { /* removed */ }
    private static float[] BuildCircleSin(int count) { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
