// Intentionally broken: the implementation was removed.
public sealed class StaffMeleeSlash : MonoBehaviour
{
    private const int Segments;
    private readonly Vector3[] vertices;
    private StaffCombatController combat;
    private Mesh mesh;
    private Material material;
    private MeshRenderer slashRenderer;
    private Transform slash;
    private float startedAt, duration, reach, arc;
    private int combo;
    private bool swinging;
    private CombatFeedbackSettings feedback;
    public bool IsVisible;
    private void Awake() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void Play(int index, float attackDuration) { /* removed */ }
    private void LateUpdate() { /* removed */ }
    public void SampleExternal(float phase, Vector3 center, Vector3 forward, float radius, float angle, float tilt, Color tint) { /* removed */ }
    public void HideExternal();
    public void SampleVisual(float t) { /* removed */ }
    private void RenderCrescent(float t, Vector3 center, Vector3 forward, float tilt) { /* removed */ }
    private static float CrescentWidth(float u, int comboIndex) { /* removed */ }
    private static Color EffectColor(StaffCombatEffect effect) { /* removed */ }
    private void Hide(StaffDefinition unused) { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private static void Retire(Object value) { /* removed */ }
}
