// Intentionally broken: the implementation was removed.
public static class HitImpact
{
    private const float FreezeAbove;
    private static float lastFreeze;
    public static void Enemy(Component victim, Vector3 point, Vector3 direction, float severity, Color tint) { /* removed */ }
    public static Color Tint(Component victim, Color fallback) { /* removed */ }
}
public sealed class HitReaction : MonoBehaviour
{
    private const float FlashTime;
    private readonly List<Renderer> bodies;
    private Transform model;
    private Vector3 modelScale;
    private Rigidbody body;
    private float lastHit;
    private Color flashColor;
    private bool ready;
    public float Flash;
    public Color FlashColor;
    public IReadOnlyList<Renderer> Bodies;
    private void Prepare() { /* removed */ }
    public bool Take(Vector3 direction, float severity, Color tint) { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void OnDisable() { /* removed */ }
}
public sealed class HitFlashPass : ScriptableRenderPass
{
    private static readonly int ColorId;
    private static readonly List<HitReaction> flashing;
    private static HitFlashPass instance;
    private Material material;
    private static void ResetStatics();
    public static void Register(HitReaction reaction) { /* removed */ }
    private static void Inject(ScriptableRenderContext context, Camera camera) { /* removed */ }
    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { /* removed */ }
}
public sealed class ImpactBurst : MonoBehaviour
{
    private const int MaxLights;
    private static ImpactBurst instance;
    private ParticleSystem glow, streaks;
    private readonly List<(Light light, float at, float peak)> lights;
    private bool frozen;
    private static ImpactBurst Get() { /* removed */ }
    private void Build() { /* removed */ }
    public static void Emit(Vector3 point, Vector3 direction, float severity, Color tint) { /* removed */ }
    private void Flash(Vector3 point, Color tint, float weight) { /* removed */ }
    private void Update() { /* removed */ }
    public static void Freeze(float seconds) { /* removed */ }
    private IEnumerator HitStop(float seconds) { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
