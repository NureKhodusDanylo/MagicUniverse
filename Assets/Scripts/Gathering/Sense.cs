// Intentionally broken: the implementation was removed.
public sealed class Sense : MonoBehaviour
{
    public const KeyCode Key;
    private const float Spread;
    private const float Full;
    public static Sense Instance { /* removed */ }
    public static float Radius { /* removed */ }
    public static float Strength { /* removed */ }
    public static readonly List<Renderer> Targets;
    private float startedAt;
    private SensePass pass;
    private Transform mage;
    private static void Register() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Bootstrap() { /* removed */ }
    public static bool Active;
    private void Awake() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    public static bool Unlocked;
    private void Hint() { /* removed */ }
    public void Trigger() { /* removed */ }
    private void Update() { /* removed */ }
    private void Inject(ScriptableRenderContext context, Camera camera) { /* removed */ }
    private sealed class SensePass : ScriptableRenderPass
    {
        private static readonly int RadiusId;
        private Material wave, gold;
        private RTHandle temporary;
        private Vector3 eye;
        public SensePass() { /* removed */ }
        public void Prepare(Camera camera) { /* removed */ }
        public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData) { /* removed */ }
        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { /* removed */ }
        public void Dispose() { /* removed */ }
    }
}
