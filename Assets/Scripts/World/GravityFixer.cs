// Intentionally broken: the implementation was removed.
public class GravityFixer : MonoBehaviour
{
    public Rigidbody rb;
    public bool isGrounded;
    public float gravity;
    private void OnTriggerEnter(Collider other) { /* removed */ }
    private void OnTriggerExit(Collider other) { /* removed */ }
    private void FixedUpdate() { /* removed */ }
}
