// Intentionally broken: the implementation was removed.
public sealed class ItemPreviewStudio : MonoBehaviour
{
    private const string Layer;
    private const int RenderEvery;
    private sealed class Booth
    {
        public Camera camera;
        public Transform pivot;
        public RenderTexture texture;
        public float lastUsed;
        public float spin;
        public int index;
        public bool still;
        public int stillFrames;
    }
    private static ItemPreviewStudio instance;
    private readonly Dictionary<string, Booth> booths;
    private int layer;
    private static void ResetStatics();
    public static RenderTexture Get(string key, Func<Transform, GameObject> build, int size { /* removed */ }
    public static RenderTexture GetStill(string key, Func<Transform, GameObject> build, int size;
    private static ItemPreviewStudio Instance { /* removed */ }
    private RenderTexture Touch(string key, Func<Transform, GameObject> build, int size, float spin, bool still, float yaw, Color? back { /* removed */ }
    private Booth Create(string key, Func<Transform, GameObject> build, int size, float spin, Color? back) { /* removed */ }
    private static void Tame(MeshRenderer renderer) { /* removed */ }
    private static void Fit(Transform model, Vector3 center, float size) { /* removed */ }
    private void Update() { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
public sealed class PreviewFocus : MonoBehaviour
{
    public Bounds bounds;
    public Bounds WorldBounds() { /* removed */ }
}
