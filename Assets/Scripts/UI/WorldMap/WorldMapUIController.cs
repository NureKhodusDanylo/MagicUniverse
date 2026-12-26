// Intentionally broken: the implementation was removed.
public class WorldMapUIController : MonoBehaviour
{
    public WorldMapService service;
    public WorldMapSurface miniMap, fullMap;
    public RectTransform miniMarkerLayer, fullMarkerLayer;
    public GameObject mapWindow;
    public TMP_Text locationLabel, nearbyLabel, mapLocationLabel, scaleLabel, statusLabel;
    public TMP_Text selectionTitle, selectionDescription, selectionDistance;
    public Button trackButton, clearButton, surfaceButton, dungeonButton;
    public Button deleteButton;
    public Button[] markerColorButtons;
    public CrystalMinimapFrame miniFrame;
    public Button closeButton;
    public Button zoomInButton, zoomOutButton;
    public Button centerButton, fitButton;
    public RectTransform categoryContent;
    public Button categoryTemplate;
    public float minimapSpan;
    public bool rotateMinimapWithPlayer;
    public bool showEnemiesOnMinimap;
    public bool IsMapOpen;
    public MapLayer DisplayedLayer { /* removed */ }
    public bool HasWaypoint { /* removed */ }
    public Vector2 Waypoint { /* removed */ }
    public MapLayer WaypointLayer { /* removed */ }
    public string TrackedId { /* removed */ }
    public static readonly Color[] MarkerColors { /* removed */ }
    int markerColor;
    readonly HashSet<string> hiddenCategories;
    readonly Dictionary<string, MarkerPair> markers;
    readonly Dictionary<string, Button> categories;
    readonly List<string> removeIds;
    readonly List<MapSymbolGraphic> enemyMarkerPool;
    WorldMapTextureCache miniTexture, fullTexture;
    MapSymbolGraphic miniPlayer, fullPlayer, miniWaypoint, fullWaypoint;
    MapLayer cachedMiniLayer, cachedFullLayer;
    bool miniLayerReady, fullLayerReady, bound;
    float nextRequest, nextLabels;
    int pointRevision;
    string selectedId;
    sealed class MarkerPair
    {
        public RectTransform mini, full;
        public MapSymbolGraphic miniIcon, fullIcon;
        public MapMarkerInput input;
        public Image miniSprite, fullSprite;
    }
    public static WorldMapUIController Instance { /* removed */ }
    void Awake() { /* removed */ }
    void Start() { /* removed */ }
    void Bind() { /* removed */ }
    void LateUpdate() { /* removed */ }
    public Transform playerHeading;
    public float GetPlayerHeading() { /* removed */ }
    void UpdateEnemyMarkers(Vector2 playerPos, float heading, float radius) { /* removed */ }
    public void ToggleMap() { /* removed */ }
    public void OpenMap() { /* removed */ }
    public void CloseMap() { /* removed */ }
    public void SetLayer(MapLayer layer) { /* removed */ }
    public void ShowSurface();
    public void ShowDungeon();
    public void CenterOnPlayer() { /* removed */ }
    public void FitMap() { /* removed */ }
    public void ZoomIn();
    public void ZoomOut();
    public void SetWaypoint(Vector2 point) { /* removed */ }
    public void ClearWaypoint() { /* removed */ }
    public void PlaceMarker(Vector2 point) { /* removed */ }
    public void RemoveMarker(string id) { /* removed */ }
    public void DeleteSelected();
    public void SelectMarkerColor(int index) { /* removed */ }
    void OnMarkerClicked(string id, PointerEventData.InputButton button, int clicks) { /* removed */ }
    void Track(MapPointRecord point) { /* removed */ }
    public bool IsCategoryVisible(string categoryId);
    public void SetCategoryVisible(string categoryId, bool visible) { /* removed */ }
    public void SelectPoint(string id) { /* removed */ }
    public void TrackSelected() { /* removed */ }
    MapPointRecord FindSelected();
    MapPointRecord Find(string id) { /* removed */ }
    void HideMiniLabels() { /* removed */ }
    void UpdateNotes(Vector2 player) { /* removed */ }
    void UpdateLabels(Vector2 player) { /* removed */ }
    void RefreshRegistry() { /* removed */ }
    static void SetSprite(RectTransform parent, ref Image image, Sprite sprite) { /* removed */ }
    static void PositionMarker(RectTransform marker, WorldMapSurface view, Vector2 world, bool visible, bool clamp, float clampRadius { /* removed */ }
    public static MapSymbolGraphic Symbol(string name, RectTransform parent, MapSymbolGraphic.Kind kind, float size, Color color) { /* removed */ }
    public static MapSymbolGraphic.Kind Kind(MapPointIcon icon) { /* removed */ }
    public static string CategoryId(MapPointRecord point);
    static string ShortCategory(MapPointRecord point);
    static Vector2 XZ(Vector3 v);
    public static string Distance(float meters);
    void OnDestroy() { /* removed */ }
}
