// Intentionally broken: the implementation was removed.
public class ShardPreviewSystem : MonoBehaviour
{
    public static ShardPreviewSystem Instance { /* removed */ }
    private int textureSize;
    private float rotationSpeed;
    private float previewScale;
    private const string PREVIEW_LAYER;
    private int _layer;
    private readonly Dictionary<ShardType, RenderTexture> _textures;
    private readonly Dictionary<ShardType, Transform> _pivots;
    private readonly Dictionary<ShardType, Camera> _cameras;
    public RenderTexture GetTexture(ShardType type) { /* removed */ }
    private void Awake() { /* removed */ }
    private void SpawnPreviews() { /* removed */ }
    private void Update() { /* removed */ }
    private static Mesh GetMesh(ShardType t) { /* removed */ }
    private static Color GetColor(ShardType t) { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
