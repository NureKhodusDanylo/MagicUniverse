// Intentionally broken: the implementation was removed.
public class GolemCrumble : MonoBehaviour
{
    public float slowMotion;
    public string deathState;
    public float breakFrom;
    public float impact;
    public float chunkSize;
    public float burst;
    public float impactBurst;
    public float blastBurst;
    public float settle;
    public float sink;
    public GameObject dust;
    public float dustScale;
    private const int GroundAndProps;
    private readonly List<Mesh> meshes;
    private readonly List<Material> materials;
    private readonly List<Piece> pieces;
    private class Piece
    {
        public Transform transform;
        public Vector3 velocity, spin;
        public Bounds bounds;
        public bool resting;
    }
    private struct Tri
    {
        public int sub, a, b, c;
    }
    private class Body
    {
        public SkinnedMeshRenderer skin;
        public Mesh shown;
        public int subMeshes;
        public List<Tri> triangles;
        public List<List<int>> parts;
        public Transform[] bones;
        public Vector3[] lastPosition;
        public Quaternion[] lastRotation;
        public float[] tearAt;
        public bool[] torn;
        public Material[] faces;
    }
    public IEnumerator Crumble(Animator animator, bool blast { /* removed */ }
    private float DeathTime(Animator animator, float started) { /* removed */ }
    private void Simulate(float ground) { /* removed */ }
    private static void Track(Body body) { /* removed */ }
    private Body Prepare(SkinnedMeshRenderer skin) { /* removed */ }
    private void Tear(Body body, int part, Vector3 center, float outward, float up, float maxSpin, bool measured) { /* removed */ }
    private List<List<int>> Chunks(List<int> part, List<Tri> triangles, Vector3[] vertices) { /* removed */ }
    private Piece Build(List<int> chunk, Body body, Vector3[] vertices, Vector3[] normals, Vector2[] uvs) { /* removed */ }
    private static float Lowest(Transform piece, Bounds bounds) { /* removed */ }
    private static List<List<int>> Parts(Vector3[] vertices, List<Tri> triangles) { /* removed */ }
}
