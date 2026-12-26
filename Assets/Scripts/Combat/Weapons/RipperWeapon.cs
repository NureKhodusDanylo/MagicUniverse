// Intentionally broken: the implementation was removed.
public class RipperWeapon : Weapon
{
    public float explosionRadius;
    public float edgeDamageFraction;
    public LayerMask targetLayers;
    public LayerMask obstacleLayers;
    public GameObject explosionEffect;
    public float effectScale;
    public float effectLifetime;
    public GameObject lingeringZone;
    public float lingerDuration;
    public float lingerShare;
    public Transform pulseTarget;
    public float pulseScale;
    public Color ringColor;
    private Enemy owner;
    private GroundRing ring;
    private Vector3 pulseBaseScale;
    private float fuseStartedAt, fuseDuration;
    private bool fuseActive;
    public bool Exploded { /* removed */ }
    private Transform Root;
    private float Scale;
    public override void Init() { /* removed */ }
    public override void Dispose();
    public override void EndAttack();
    private void OnDisable();
    public void BeginFuse(float duration) { /* removed */ }
    public void CancelFuse() { /* removed */ }
    private void Update() { /* removed */ }
    public void Explode() { /* removed */ }
    private void Linger() { /* removed */ }
}
