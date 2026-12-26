// Intentionally broken: the implementation was removed.
public sealed class CastlePortalNetwork : MonoBehaviour
{
    public static CastlePortalNetwork Instance { /* removed */ }
    ProceduralWorldGen world;
    readonly Dictionary<string,CastleRuinPortal> portals;
    CastleRuinPortal greatPortal;
    MapPointType portalType, targetType;
    static Material stoneMaterial;
    static void ResetStatics() { /* removed */ }
    void Awake() { /* removed */ }
    void OnEnable();
    void OnDisable();
    void OnDestroy() { /* removed */ }
    public static string IdFor(ProceduralWorldGen.ZoneSettings zone);
    public int BiomeOf(ProceduralWorldGen.ZoneSettings zone);
    ProceduralWorldGen.ZoneSettings Zone(string id);
    public GameObject SpawnRuins(ProceduralWorldGen.ZoneSettings zone,bool opening) { /* removed */ }
    public void OnWorldGenerated() { /* removed */ }
    void HandleDefeated(string castleId,int biome) { /* removed */ }
    string ChooseTarget(ProceduralWorldGen.ZoneSettings from) { /* removed */ }
    IEnumerator CollapseCastle(ProceduralWorldGen.ZoneSettings zone) { /* removed */ }
    void OpenGreatPortal() { /* removed */ }
    public void Use(CastleRuinPortal portal) { /* removed */ }
    void Travel(Vector3 position) { /* removed */ }
    Vector3 EntranceOf(ProceduralWorldGen.ZoneSettings zone) { /* removed */ }
    void RefreshPortalTargets() { /* removed */ }
    void RegisterMap(string id,Vector3 position,string title,string description,MapPointType type) { /* removed */ }
    MapPointType Portal() { /* removed */ }
    MapPointType Target();
    static MapPointType MakeType(string id,string label,MapPointIcon icon,Color color) { /* removed */ }
    public static Material Stone() { /* removed */ }
    static readonly Dictionary<Color,Material> glows;
    public static Material Glow(Color color) { /* removed */ }
}
public sealed class CastleRisingMote : MonoBehaviour
{
    float life;
    void Update() { /* removed */ }
}
public sealed class CastleRuinPortal : MonoBehaviour
{
    public string CastleId { /* removed */ }
    public Vector3 ReturnPoint;
    Transform disc;
    Renderer discRenderer;
    Renderer[] silhouette;
    float open;
    bool opening;
    float lastTargetCheck;
    public static CastleRuinPortal Build(Transform parent,Vector3 position,Color color,string id,bool animateOpening) { /* removed */ }
    static GameObject Part(Transform parent,PrimitiveType type,string name,Vector3 position,Vector3 scale,Quaternion rotation,Material material,bool collider) { /* removed */ }
    void Update() { /* removed */ }
    Color targetColor;
    void TintToTarget() { /* removed */ }
}
