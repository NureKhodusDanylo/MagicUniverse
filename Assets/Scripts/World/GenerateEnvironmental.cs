// Intentionally broken: the implementation was removed.
public class GenerateEnvironmental : MonoBehaviour, IInitializable
{
    public enum Biome { /* removed */ }
    public class EnvironmentTier
    {
        public string name;
        public List<GameObject> prefabs;
        public float density;
        public Vector2Int groupSize;
        public float groupRadius;
        public float spacing;
        public Vector2 scaleRange;
        public float alignToGround;
        public float sink;
        public float minGroundUp;
        public float meadowAffinity;
        public bool farVisible;
        public int anchorTier;
        public Vector2 anchorDistance;
        public float sizeCorrelation;
        public Color tint;
        public float tintHueJitter;
    }
    public class BiomeSettings
    {
        public string name;
        public List<EnvironmentTier> tiers;
        public SO_GrassSettings grassStyle;
        public float grassDensity;
        public float grassHeight;
        public float grassWidth;
        public float grassCover;
        public float magicGrassChance;
        public float grassHueShift;
        public Vector2 grassSaturation;
        public Vector2 grassValue;
        public float flowerDensity;
        public float flowerHue;
        public float flowerSaturation;
    }
    public List<GameObject> EnvironmentalObjects;
    public List<GameObject> EnvironmentalObjectsRed;
    public List<GameObject> EnvironmentalObjectsOrange;
    public List<GameObject> EnvironmentalObjectsYellow;
    public List<GameObject> EnvironmentalObjectsGreen;
    public List<GameObject> EnvironmentalObjectsLightBlue;
    public List<GameObject> EnvironmentalObjectsBlue;
    public List<GameObject> EnvironmentalObjectsPurple;
    public float generationRadius;
    public float detailRadius;
    public LayerMask groundLayer;
    public float density;
    public float chunkSize;
    public int objectsPerFrame;
    public float updateInterval;
    public float generationBudgetMs;
    public bool useRandomScale;
    public float minScale;
    public float maxScale;
    public bool useRandomRotation;
    public bool avoidOverlapping;
    public float minDistanceBetweenObjects;
    public Transform playerTransform;
    public List<Transform> exclusionZones;
    public float exclusionRadius;
    public bool generateGrass;
    public float grassDensity;
    public GrassComputeScript grassAddon;
    public SO_GrassSettings grassSettings;
    public float time;
    public float speed;
    public float ringDensity;
    public bool useGrassNoise;
    public float grassNoiseScale;
    public float grassNoiseCutoff;
    public float grassNoiseThreshold;
    public float grassMinScale;
    public float grassMaxScale;
    public float grassClumping;
    public Vector2 grassHeightRange;
    public Vector2 grassWidthRange;
    public float grassHueJitter;
    public float magicBladeChance;
    public float grassMinUp;
    public float flowerDensity;
    public Vector2 flowerHeightRange;
    public bool spawnMagicSites;
    public float magicSiteChance;
    public float tierDensityMultiplier;
    public BiomeSettings redBiome { /* removed */ }
    public BiomeSettings orangeBiome { /* removed */ }
    public BiomeSettings yellowBiome { /* removed */ }
    public BiomeSettings greenBiome { /* removed */ }
    public BiomeSettings lightBlueBiome { /* removed */ }
    public BiomeSettings blueBiome { /* removed */ }
    public BiomeSettings purpleBiome { /* removed */ }
    private Dictionary<Vector2Int, ChunkData> chunks;
    private Transform parentObject;
    private Vector3 lastPlayerPosition;
    private bool isGenerating;
    private Queue<Vector2Int> generationQueue;
    public bool IsBusy;
    private Vector2 noiseOffset;
    private bool grassNeedsUpdate;
    private bool animateSpawns;
    private Vector3 lastGrassUpdatePosition;
    private float lastGrassUpdateTime;
    private readonly Dictionary<SO_GrassSettings, GrassComputeScript> grassRenderers;
    private class ChunkData
    {
        public List<GameObject> objects;
        public List<Vector3> positions;
        public Dictionary<SO_GrassSettings, List<GrassData>> grassByStyle;
        public bool isGenerated;
        public List<GameObject> grassObjects;
        public bool hasDetail;
        public List<GameObject> detailObjects;
        public Dictionary<Biome, List<List<Vector3>>> tierAnchors;
        public List<Vector4> occupied;
        public List<Biome> tieredBiomes;
    }
    private int totalGeneratedObjects;
    private readonly Dictionary<(Material, int), Material> tintedMaterials;
    private const int TintVariants;
    void Awake();
    void UseWorldLayout() { /* removed */ }
    public void Init() { /* removed */ }
    IEnumerator StartWhenGroundIsReady() { /* removed */ }
    void GenerateInitialArea() { /* removed */ }
    IEnumerator ContinuousGeneration() { /* removed */ }
    void GenerateNewChunks() { /* removed */ }
    float ChunkDistance(Vector2Int coord) { /* removed */ }
    IEnumerator ProcessGenerationQueue() { /* removed */ }
    void GenerateChunk(Vector2Int chunkCoord) { /* removed */ }
    void GenerateDetail(Vector2Int chunkCoord, ChunkData chunkData) { /* removed */ }
    void StripDetail(ChunkData chunkData) { /* removed */ }
    void SpawnLegacyObjects(ChunkData chunkData, float chunkStartX, float chunkStartZ, float chunkEndX, float chunkEndZ) { /* removed */ }
    void SpawnEnvironmentTiers(ChunkData chunkData, Biome biome, float startX, float startZ, float endX, float endZ, Vector2Int chunkCoord, bool farPass) { /* removed */ }
    void ApplyTint(GameObject obj, EnvironmentTier tier, int variant) { /* removed */ }
    float SizeField(float x, float z) { /* removed */ }
    internal static void AddDistanceCulling(GameObject obj, float cullScreenHeight) { /* removed */ }
    internal const float BareSize;
    static bool IsOccupied(List<Vector4> occupied, Vector3 pos, float spacing) { /* removed */ }
    public Biome BiomeAt(float x, float z) { /* removed */ }
    static Biome BiomeFromHue(float h) { /* removed */ }
    public BiomeSettings SettingsFor(Biome biome) { /* removed */ }
    bool HasTiers(Biome biome) { /* removed */ }
    bool TryGetGroundPositionAndNormal(float x, float z, out Vector3 position, out Vector3 normal) { /* removed */ }
    GameObject CreateObject(GameObject prefab, Vector3 position) { /* removed */ }
    private void SetLayerRecursive(GameObject obj, int newLayer) { /* removed */ }
    GameObject SelectRandomPrefab(Vector3 position) { /* removed */ }
    List<GameObject> GetColorList(float h) { /* removed */ }
    void CleanupDistantChunks() { /* removed */ }
    Vector2Int WorldToChunk(Vector3 worldPosition) { /* removed */ }
    public void ClearGeneratedObjects() { /* removed */ }
    void GenerateGrassForChunk(ChunkData chunkData, float startX, float startZ, float endX, float endZ, Vector2Int chunkCoord) { /* removed */ }
    float GrassMeadowField(float x, float z) { /* removed */ }
    void TryAddGrassTuft(ChunkData chunkData, System.Random prng, float x, float z, float meadow, float heightScale, bool flower) { /* removed */ }
    private static readonly List<Vector3> clearings;
    private static void ResetClearings() { /* removed */ }
    public static void AddClearing(Vector3 center, float radius) { /* removed */ }
    public static void AddSiteClearing(Vector3 center, float radius) { /* removed */ }
    private static readonly List<Vector3> propClearings;
    public static void AddPropClearing(Vector3 center, float radius) { /* removed */ }
    public static void RemovePropClearing(Vector3 center) { /* removed */ }
    private static bool InPropClearing(float x, float z) { /* removed */ }
    private static void RemovePropsIn(List<GameObject> props, float x, float z, float radius) { /* removed */ }
    public static void RemoveClearing(Vector3 center) { /* removed */ }
    void RemoveGrassIn(float x, float z, float radius) { /* removed */ }
    public void BurnGrass(List<Vector4> circles) { /* removed */ }
    public const float GrassRegrowAfter;
    private const float GrassRegrowTime;
    private const int GrassRegrowSteps;
    private sealed class GrassScar
    {
        public Vector2Int chunk;
        public ChunkData data;
        public SO_GrassSettings style;
        public GrassData original;
        public float regrowAt;
        public int step;
    }
    private readonly Dictionary<Vector3, GrassScar> grassScars;
    private float nextRegrowth;
    void Scar(Vector2Int chunk, ChunkData data, SO_GrassSettings style, GrassData blade) { /* removed */ }
    void Update() { /* removed */ }
    bool InExclusionZone(float x, float z) { /* removed */ }
    int ChunkSeed(Vector2Int chunkCoord) { /* removed */ }
    void UpdateGrassAddon() { /* removed */ }
    GrassComputeScript GrassRendererFor(SO_GrassSettings style) { /* removed */ }
    void OnDrawGizmosSelected() { /* removed */ }
}
