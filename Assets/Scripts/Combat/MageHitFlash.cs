// Intentionally broken: the implementation was removed.
public sealed class MageHitFlash : MonoBehaviour
{
    private readonly List<Renderer> renderers;
    private MaterialPropertyBlock block;
    private CombatFeedbackSettings settings;
    private float elapsed;
    private bool pulsing;
    public bool IsPulsing;
    public void Hit(CombatFeedbackSettings config) { /* removed */ }
    private void LateUpdate() { /* removed */ }
    public void Advance(float deltaTime) { /* removed */ }
    private void Apply(float t) { /* removed */ }
    private void OnDisable() { /* removed */ }
}
