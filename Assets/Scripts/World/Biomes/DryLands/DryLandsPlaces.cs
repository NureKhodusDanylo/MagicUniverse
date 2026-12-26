// Intentionally broken: the implementation was removed.
public sealed class DryLandsPlaces : MonoBehaviour
{
    private const float BuildWithin;
    private static readonly Color Dunes;
    private static readonly Color Sun;
    private struct NightLight
    {
        public Light lamp;
        public float intensity, always;
    }
    private sealed class Site
    {
        public DryLands.Place place;
        public Transform root;
        public System.Random rng;
        public readonly List<NightLight> lights;
        public Material water;
    }
    private static readonly int LevelId;
    private readonly Dictionary<Vector2Int, Site> sites;
    private readonly List<Vector2Int> far;
    private DryLandsModels models;
    private bool building;
    private float nextCheck;
    private static void RegisterSceneBinding() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Bootstrap() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private void Update() { /* removed */ }
    private ParticleSystem breeze;
    private void Breeze(Transform mage) { /* removed */ }
    private static float Away(DryLands.Place place, Vector3 from);
    private GameObject current;
    private IEnumerator Build(DryLands.Place place) { /* removed */ }
    private IEnumerable<GameObject> Compose(Site site) { /* removed */ }
    private static Vector3 Spot(Site site, float x, float z) { /* removed */ }
    private static GameObject Put(Site site, GameObject model, float x, float z, float yaw, float scale, float lift { /* removed */ }
    private static GameObject Any(Site site, List<GameObject> models);
    private static float Roll(Site site, float from, float to);
    private static void Lamp(Site site, float x, float height, float z, Color color, float range, float intensity, float always { /* removed */ }
    private static void Motes(Site site, float x, float height, float z, Color color, float rate, float radius, Vector2 size, float rise, bool flat;
    private IEnumerable<GameObject> Pyramid(Site site) { /* removed */ }
    private IEnumerable<GameObject> Oasis(Site site) { /* removed */ }
    private IEnumerable<GameObject> Worm(Site site) { /* removed */ }
    private IEnumerable<GameObject> GreatTree(Site site) { /* removed */ }
    private static Mesh leafMesh;
    private static Material leafMaterial;
    private static ParticleSystem Leaves(Transform parent, Vector3 at, float rate, float radius) { /* removed */ }
    private static Mesh pondMesh;
    private static void Pond(Site site, Color shallow, Color middle, Color deep, Color foam, Color glow, float swell) { /* removed */ }
    private static Mesh PondMesh { /* removed */ }
}
