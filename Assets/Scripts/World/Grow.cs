// Intentionally broken: the implementation was removed.
public class Grow : MonoBehaviour, IGrow
{
    private Vector3 originalScale;
    private bool hasOriginalScale;
    private Coroutine activeCoroutine;
    private void Awake() { /* removed */ }
    private void OnDisable() { /* removed */ }
    public void StartGrow(Vector3 targetScale, float duration) { /* removed */ }
    private IEnumerator GrowRoutine(Vector3 targetScale, float duration) { /* removed */ }
}
