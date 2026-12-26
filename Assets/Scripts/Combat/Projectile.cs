// Intentionally broken: the implementation was removed.
public class Projectile : MonoBehaviour
{
    protected float speed;
    private float hitRadius;
    private LayerMask hitMask;
    private GameObject impactEffect;
    private float impactLifetime;
    protected float damage;
    public GameObject Owner { /* removed */ }
    private float lifeTimer;
    private bool isCountingDown;
    private float scale;
    private bool ownerIsEnemy;
    private static readonly RaycastHit[] Hits;
    public virtual void SetUp(float speed, float damage, float scaleFactor { /* removed */ }
    protected virtual void OnDisable() { /* removed */ }
    protected virtual void FixedUpdate() { /* removed */ }
    protected virtual void Movement() { /* removed */ }
    protected bool IsIgnored(Collider other) { /* removed */ }
    protected void Impact(Collider other, Vector3 point) { /* removed */ }
    protected virtual void OnTriggerEnter(Collider other) { /* removed */ }
    public void ReturnToPool() { /* removed */ }
}
