// Intentionally broken: the implementation was removed.
public sealed class StaffPreviewStudio : MonoBehaviour
{
    private const string Layer;
    private const float StageSpacing;
    private const float Lean;
    private static StaffPreviewStudio instance;
    private static int nextStage;
    private int layer;
    public sealed class Preview
    {
        public RenderTexture texture;
        public Transform stage, pivot;
        public Camera camera;
        public bool live;
        public float angle;
        public int renderedFrames;
    }
    private readonly List<Preview> previews;
    private static StaffPreviewStudio Instance { /* removed */ }
    public static Preview Create(StaffDefinition staff, int width, int height, bool live, float startAngle { /* removed */ }
    public static void Release(Preview preview) { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private static Bounds WorldBounds(GameObject model) { /* removed */ }
}
public sealed class StaffPreviewImage : MonoBehaviour
{
    private StaffDefinition staff;
    private bool live, portrait;
    private StaffPreviewStudio.Preview preview;
    private RawImage image;
    public StaffDefinition Staff;
    public void Show(StaffDefinition definition, bool turning, bool closeUp { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void Rebuild() { /* removed */ }
}
