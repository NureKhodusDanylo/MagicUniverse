// Intentionally broken: the implementation was removed.
public sealed class WorldMapService : MonoBehaviour
{
    public static WorldMapService Instance { /* removed */ }
    public Transform playerTransform;
    public MapPointType castleType;
    public MapPointType portalType;
    public MapPointType shrineType;
    public MapPointType resourceType;
    public MapPointType questType;
    public MapPointType dungeonType;
    public MapPointType landmarkType;
    public MapPointType anvilType;
    public MapPointType millType;
    public MapPointType markerType;
    public int maxPlayerMarkers;
    public float locationUpdateInterval;
    public int TopologyRevision { /* removed */ }
    public int PointsRevision { /* removed */ }
    public event Action Changed;
    public IReadOnlyList<MapPointRecord> Points;
    public MapLayer CurrentLayer { /* removed */ }
    public WorldMapSample CurrentSample { /* removed */ }
    public int KnownTileCount;
    private const int TileResolution;
    private readonly Dictionary<Vector2Int, TerrainTile> surfaceTiles;
    private readonly Dictionary<Vector2Int, TerrainTile> dungeonTiles;
    private readonly List<MapPointRecord> points;
    private readonly Dictionary<string, MapPointRecord> pointLookup;
    private readonly List<string> removals;
    private readonly List<MapPointType> runtimeTypes;
    private Vector2 surfaceOrigin;
    private Vector2 surfaceSize;
    private float surfaceScale;
    private float surfaceHeightMultiplier;
    private float surfaceBaseY;
    private TerrainNoise surfaceNoiseSource;
    private Vector2 dungeonOrigin, dungeonSize;
    private Rect surfaceBounds;
    private Rect dungeonBounds;
    private GenerateEnvironmental environment;
    private float biomeTime, biomeSpeed;
    private float nextLocationUpdate;
    private bool hasSeed;
    private Vector2 seed;
    private int markerCounter;
    private static readonly string[] RegionNames { /* removed */ }
    private static readonly Color[] RegionColors { /* removed */ }
    private sealed class TerrainTile
    {
        public Rect Bounds;
        public float BaseY;
        public float HeightRange;
        public float[] Heights;
        public int Resolution;
    }
    private static void ResetStatics();
    private void Awake() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void Start();
    private void OnDisable() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    public void RefreshSources() { /* removed */ }
    private void Update() { /* removed */ }
    private void SyncBiomeSettings() { /* removed */ }
    private void UpdateLocation() { /* removed */ }
    public static MapLayer ResolveLayer(Vector3 position);
    public Rect GetBounds(MapLayer layer) { /* removed */ }
    public float SampleProceduralHeight(Vector2 worldXZ) { /* removed */ }
    public WorldMapSample GetSample(Vector2 worldXZ, MapLayer layer) { /* removed */ }
    private static Color SurfaceColor(Vector2 worldXZ, int region) { /* removed */ }
    private static WorldMapSample UnknownSample(MapLayer layer) { /* removed */ }
    private int RegionAt(Vector2 worldXZ) { /* removed */ }
    public static void NotifyTerrainGenerated(Terrain terrain) { /* removed */ }
    public static void NotifyCastlesGenerated(ProceduralWorldGen generator) { /* removed */ }
    private void CaptureTerrain(Terrain terrain) { /* removed */ }
    private static Rect Union(Rect a, Rect b) { /* removed */ }
    private void MarkTopologyChanged() { /* removed */ }
    public void ResetCartography() { /* removed */ }
    private void ResetSurfaceCartography() { /* removed */ }
    public MapPointRecord RegisterPoint(string id, string title, Vector3 position, MapPointType type, MapLayer layer, string description { /* removed */ }
    public bool RemovePoint(string id) { /* removed */ }
    public void RemoveOwnedPoints(UnityEngine.Object owner) { /* removed */ }
    public void DiscoverPoint(string id) { /* removed */ }
    public static void RegisterSite(MapPointIcon icon, string title, Vector3 position) { /* removed */ }
    public MapPointRecord AddPlayerMarker(Vector2 worldXZ, MapLayer layer, Color tint) { /* removed */ }
    public void SetPointTint(string id, Color tint) { /* removed */ }
    private void SyncCastles(ProceduralWorldGen generator) { /* removed */ }
    private MapPointType CreateRuntimeType(string id, string label, MapPointIcon icon, Color color) { /* removed */ }
    private static string CastleName(string zone) { /* removed */ }
}
