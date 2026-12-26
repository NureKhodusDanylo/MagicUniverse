// Intentionally broken: the implementation was removed.
public class ColliderCheker : MonoBehaviour
{
    private List<string> filterTags;
    public event Action<Collider> TriggerEnter;
    public event Action<Collider> TriggerExit;
    public void SetUp(List<string> _targetTags) { /* removed */ }
    private void OnTriggerEnter(Collider other) { /* removed */ }
    private void OnTriggerExit(Collider other) { /* removed */ }
    private bool Matches(Collider other) { /* removed */ }
}
