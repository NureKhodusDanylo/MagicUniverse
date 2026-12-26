// Intentionally broken: the implementation was removed.
public sealed class TurquoiseBiome : MonoBehaviour
{
    private const float ShowWithin;
    private static Vector2 Wake;
    private static Vector2 Axis;
    private static Vector2 Tower;
    private static readonly Color Meadow;
    private static readonly Color Warm;
    private struct NightLight
    {
        public Light lamp;
        public float intensity;
    }
    private TurquoiseModels models;
    private Transform world;
    private LagoonSurface water;
    private readonly List<GameObject> planted;
    private readonly List<Vector3> taken;
    private readonly List<NightLight> lights;
    private readonly List<Transform> boats;
    private readonly List<Vector3> moorings;
    private readonly List<float> headings;
    private Transform beam;
    private Material beamMaterial;
    private bool built, shown;
    private float nextCheck;
    private static void RegisterSceneBinding() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Bootstrap() { /* removed */ }
    private static Vector2 OnAxis(float along, float aside;
    public static void ReserveGround() { /* removed */ }
    private void Update() { /* removed */ }
    private void Show(bool show) { /* removed */ }
    private void Live() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private void Build() { /* removed */ }
    private static void HideLeftovers() { /* removed */ }
    private static void Bury(Transform pattern) { /* removed */ }
    private void OpenViews() { /* removed */ }
    private GameObject Put(GameObject model, Vector2 at, float yaw, float scale, float lift { /* removed */ }
    private void Foam(Vector2 at, float radius) { /* removed */ }
    private void NightLamp(Transform parent, Vector3 at, Color color, float range, float intensity) { /* removed */ }
    private static float Roll(System.Random rng, float range);
    private void Temple() { /* removed */ }
    private void Village() { /* removed */ }
    private static void Gangway(Transform pier) { /* removed */ }
    private void Boat(Vector2 at, float yaw) { /* removed */ }
    private void Cape() { /* removed */ }
    private void Meadows() { /* removed */ }
    private void Plant() { /* removed */ }
    private static List<GameObject> One(GameObject model) { /* removed */ }
    private void Scatter(System.Random rng, Transform parent, List<GameObject> kinds, int groups, int few, int many, float spread, float from, float to, float room, float least, float most, float lift, float follow, bool afloat { /* removed */ }
    private static void Lighten(GameObject go, float Largest) { /* removed */ }
    private bool Crowded(Vector2 at, float room) { /* removed */ }
    private static Vector3 Slope(Vector3 at) { /* removed */ }
    private static Mesh rayMesh;
    private static Mesh Ray { /* removed */ }
}
