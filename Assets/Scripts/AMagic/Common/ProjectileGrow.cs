// Intentionally broken: the implementation was removed.
public class ProjectileGrow : MonoBehaviour, IGrow, IDestroyable
{
    private ParticleSystem impactEffectPrefab;
    private Vector3 originalScale;
    private bool hasOriginalScale;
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
    public void Deactivate(GameObject obj) { /* removed */ }
    private void SpawnImpactEffect() { /* removed */ }
    private IEnumerator WaitForParticlesAndReturn(GameObject obj, ParticleSystem[] particleSystems) { /* removed */ }
}
