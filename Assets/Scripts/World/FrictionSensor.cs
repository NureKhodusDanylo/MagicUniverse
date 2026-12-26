// Intentionally broken: the implementation was removed.
public class FrictionSensor : MonoBehaviour
{
    public float damagePerHit;
    public float maxDamage;
    public float minVelocity;
    public float frictionThreshold;
    public float maxAngularVelocity;
    private float accumulatedDamage;
    private Rigidbody rb;
    Collider Collider;
    public event Action<GameObject> OnDestroy;
    private bool active;
    private float authoredMaxDamage;
    void Start() { /* removed */ }
    private void OnEnable() { /* removed */ }
    public void EnableFriction() { /* removed */ }
    void OnCollisionEnter(Collision collision) { /* removed */ }
    public void Destroy() { /* removed */ }
}
