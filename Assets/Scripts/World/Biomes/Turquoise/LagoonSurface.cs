// Intentionally broken: the implementation was removed.
public sealed class LagoonSurface : MonoBehaviour
{
    private const float Cell;
    private const int MaxPosts;
    private static readonly int PostsId;
    private readonly Vector4[] posts;
    private int postCount, nextRing;
    private Material material;
    private Mesh mesh;
    private ParticleSystem drops;
    private Vector3 lastStep;
    private float lastRing;
    public static LagoonSurface Build(Transform parent) { /* removed */ }
    private void Make(Shader shader) { /* removed */ }
    public void AddPost(float x, float z, float radius) { /* removed */ }
    public void Ring(Vector3 at, float strength) { /* removed */ }
    public static float Wave(float x, float z) { /* removed */ }
    private void Update() { /* removed */ }
    private void MakeDrops() { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
