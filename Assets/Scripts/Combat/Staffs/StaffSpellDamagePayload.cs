// Intentionally broken: the implementation was removed.
public sealed class StaffSpellDamagePayload : MonoBehaviour
{
    private float scanInterval;
    private float minimumExtent;
    private LayerMask targetMask;
    private readonly HashSet<IDamageable> damaged;
    private readonly Dictionary<IDamageable, float> nextHit;
    private SpellDamage.Profile profile;
    private readonly HashSet<ICastleSpellReceiver> touchedDoors;
    private readonly Collider[] overlaps;
    private Transform ownerRoot;
    private float damage;
    private float nextScan;
    private float expiresAt;
    private ShardType formType;
    private bool configured;
    private IHitVolume volume;
    private bool volumeResolved;
    private Renderer[] bodyRenderers;
    private Collider[] bodyColliders;
    private struct Target
    {
        public ICastleSpellReceiver door;
        public IDamageable damageable;
    }
    private static readonly Dictionary<int, Target> targets;
    private static float targetsClearedAt;
    private static Target Resolve(Collider collider) { /* removed */ }
    public float Damage;
    public ShardType FormType;
    public Transform Owner;
    public void ForgetHits();
    public void ScaleDamage(float factor) { /* removed */ }
    public int DamagedTargetCount;
    public void Configure(Transform owner, float finalDamage, ShardType type, float activeDuration) { /* removed */ }
    public float HitDamage;
    private float tickScale;
    private void OnDisable() { /* removed */ }
    private void FixedUpdate() { /* removed */ }
    public int EvaluateHits() { /* removed */ }
    private static readonly Dictionary<IDamageable, float> lineDistance;
    private void MeasureLine(int count, Vector3 source) { /* removed */ }
    private static int RankOnLine(IDamageable target) { /* removed */ }
    private bool Touches(Collider gate) { /* removed */ }
    private bool ReportDoor(Collider other) { /* removed */ }
    private void OnCollisionEnter(Collision collision);
    private void OnTriggerEnter(Collider other);
    private Bounds CalculateBounds() { /* removed */ }
}
