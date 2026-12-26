// Intentionally broken: the implementation was removed.
public class LaserWeapon : Weapon
{
    private GameObject laserBeamPrefab;
    private Transform shootPoint;
    private GameObject hitEffectPrefab;
    private LayerMask obstacleMask;
    private float telegraphDuration;
    private float lockDuration;
    private float trackingSpeed;
    public float aimSpeed;
    private bool useTickDamage;
    private LaserBeam activeBeam;
    public float TelegraphDuration;
    public LaserBeam ActiveBeam;
    public Transform Muzzle;
    public event System.Action Discharged;
    public override void Attack(Transform target) { /* removed */ }
    public void AimAt(Vector3 targetPos) { /* removed */ }
    public override void EndAttack() { /* removed */ }
}
