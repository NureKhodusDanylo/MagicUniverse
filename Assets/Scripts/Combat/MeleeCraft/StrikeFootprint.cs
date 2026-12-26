// Intentionally broken: the implementation was removed.
public sealed class StrikeFootprint : MonoBehaviour
{
    private const int MaxZones;
    private const float ShowWithin;
    private const float Box;
    private const int GroundCells;
    private static readonly int ZonesId;
    private readonly Vector4[] zones;
    private int zoneCount, markCount, linkCount;
    private Transform box;
    private MeshRenderer view;
    private MaterialPropertyBlock block;
    private Texture2D ground;
    private readonly float[] heights;
    private Vector3 groundAt;
    private StaffCombatController combat;
    private float nextAt, alpha;
    private Color tint;
    private readonly StrikeForecast forecast;
    private readonly List<(CrowdShape crowd, int index)> near;
    private readonly List<Vector3> path;
    private int[] wounds;
    private bool[] falls;
    public int WouldBurst { /* removed */ }
    public int WouldTouch { /* removed */ }
    private void Awake() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private bool Prepare() { /* removed */ }
    private void SampleGround(Vector3 at) { /* removed */ }
    private static float TerrainHeight(Terrain[] terrains, float x, float z, float fallback) { /* removed */ }
    private float GroundHeight(Vector3 point) { /* removed */ }
    private void Build(MeleeSpellCaster caster) { /* removed */ }
    private void Draw(MeleeProjectileDef def, MeleeSpellFrame spawn, List<Vector3> flight) { /* removed */ }
    private void Lane(Vector3 from, Vector3 to, float radius);
    private void Add(Vector4 zone, Vector4 info) { /* removed */ }
    private static Vector3 Flat(Vector3 v) { /* removed */ }
}
