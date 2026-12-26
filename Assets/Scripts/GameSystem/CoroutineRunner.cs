// Intentionally broken: the implementation was removed.
public class CoroutineRunner : MonoBehaviour
{
    public static CoroutineRunner Instance;
    private void Awake() { /* removed */ }
    public Coroutine RunCoroutine(IEnumerator coroutine) { /* removed */ }
    public void StopRunning(Coroutine coroutine) { /* removed */ }
}
