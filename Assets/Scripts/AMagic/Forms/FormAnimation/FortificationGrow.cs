// Intentionally broken: the implementation was removed.
public class FortificationGrow : MonoBehaviour, IGrow
{
    private Vector3 originalScale;
    private bool hasOriginalScale;
    private Coroutine activeCoroutine;
    private Vector3 startPos;
    private Vector3 endPos;
    private bool positionsSet;
    private void Awake() { /* removed */ }
    private void OnDisable() { /* removed */ }
    public void SetPositions(Vector3 start, Vector3 end) { /* removed */ }
    public void StartGrow(Vector3 targetScale, float duration) { /* removed */ }
    private IEnumerator GrowAndSlideRoutine(Vector3 targetScale, float duration) { /* removed */ }
}
