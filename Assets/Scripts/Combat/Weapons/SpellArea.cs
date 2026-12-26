// Intentionally broken: the implementation was removed.
public class SpellArea : Projectile
{
    private GameObject telegraphVisual;
    private GameObject activeVisual;
    private ColliderCheker damageChecker;
    private float tickInterval;
    private Color zoneColor;
    private float burstBonus;
    private GameObject burstEffect;
    private float burstEffectScale;
    private bool afflictPlayer;
    private DotType playerEffect;
    private float telegraphDuration;
    private float activeDuration;
    private float followSpeed;
    private Transform target;
    private List<string> targetTags;
    private float timer;
    private bool isTelegraphing;
    private bool hasExploded;
    private Collider areaCollider;
    private HashSet<IDamageable> damagedTargets;
    private float activeTimer, nextTick;
    private bool burst;
    private float burstAt;
    private const float SmokeAfterBurst;
    private GroundRing outline;
    private Transform fill;
    private Material fillMaterial;
    private float ground;
    private static readonly Collider[] Inside;
    public bool IsTelegraphing;
    public bool HasExploded;
    public bool IsActive;
    public bool SmokeHangs;
    public float ActiveProgress;
    private bool Channelled;
    public float TelegraphProgress;
    public float Radius;
    private void Awake() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    public void SetUp(float damage, float telegraphDur, float activeDur, float followSpeed, Transform target, List<string> targetTags) { /* removed */ }
    protected override void Movement() { /* removed */ }
    private void Tick(float amount) { /* removed */ }
    private void Afflict(IDamageable target, float amount) { /* removed */ }
    private bool IsTarget(Collider other);
    private void LateUpdate() { /* removed */ }
    private void BuildMarker() { /* removed */ }
    private static Mesh disc;
    private static Mesh Disc() { /* removed */ }
    private void TriggerExplosion() { /* removed */ }
    private void HandleTriggerEnter(Collider other) { /* removed */ }
    protected override void OnTriggerEnter(Collider other) { /* removed */ }
}
