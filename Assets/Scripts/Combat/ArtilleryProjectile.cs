// Intentionally broken: the implementation was removed.
public class ArtilleryProjectile : Projectile
{
    public Vector3 TargetPosition;
    public float ArcHeight;
    public float explosionRadius;
    public float edgeDamageFraction;
    public LayerMask targetLayers;
    public LayerMask obstacleLayers;
    public GameObject explosionEffect;
    public float effectScale;
    public float effectLifetime;
    public float minimumFlightTime;
    public Color ringColor;
    public GameObject lingeringZone;
    public float lingerDuration;
    public float lingerShare;
    private Vector3 startPosition;
    private float elapsedTime;
    private float totalTime;
    private float peakHeight;
    private GroundRing ring;
    private bool landed;
    public override void SetUp(float speed, float damage, float scaleFactor { /* removed */ }
    protected override void Movement() { /* removed */ }
    protected virtual void Explode() { /* removed */ }
    private void Linger() { /* removed */ }
    protected override void OnTriggerEnter(Collider other) { /* removed */ }
    protected override void OnDisable() { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
