// Intentionally broken: the implementation was removed.
public class SprayGrow : MonoBehaviour, IGrow, IDestroyable
{
    private ParticleSystem ps;
    private float originalSizeMultiplier, originalSpeedMultiplier, originalRadius;
    private float originalAngle, originalLifetime, originalRate;
    private bool hasOriginalSize;
    private SprayHitCone hitCone;
    private Coroutine activeCoroutine;
    private bool isDeactivating;
    private List<Renderer> disabledRenderers;
    private List<Collider> disabledColliders;
    private Rigidbody rb;
    private bool originalKinematic;
    private void Awake() { /* removed */ }
    private void OnDisable() { /* removed */ }
    public void StartGrow(Vector3 targetScale, float duration) { /* removed */ }
    private IEnumerator GrowRoutine(Vector3 targetScale, float duration) { /* removed */ }
    private void ApplyScale(ParticleSystem.MainModule main, ParticleSystem.ShapeModule shape, float factor) { /* removed */ }
    public void Deactivate(GameObject obj) { /* removed */ }
    private IEnumerator WaitForParticlesAndReturn(GameObject obj, ParticleSystem[] particleSystems) { /* removed */ }
}
