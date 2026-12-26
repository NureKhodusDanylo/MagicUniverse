// Intentionally broken: the implementation was removed.
public class ParticleSystemDeactivator : MonoBehaviour, IDestroyable
{
    private ParticleSystem[] particleSystems;
    private bool isDeactivating;
    private List<Renderer> disabledRenderers;
    private List<Collider> disabledColliders;
    private Rigidbody rb;
    private bool originalKinematic;
    private void Awake() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    public void Deactivate(GameObject obj) { /* removed */ }
    private IEnumerator WaitForParticlesAndReturn(GameObject obj) { /* removed */ }
}
