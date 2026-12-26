// Intentionally broken: the implementation was removed.
public class RangeWeapon : Weapon
{
    public GameObject Projectile;
    protected Transform ShootPoint;
    public float leadFactor;
    public float spreadAngle;
    public float projectileLifetime;
    public GameObject muzzleEffect;
    public Transform muzzlePoint;
    public float muzzleEffectLifetime;
    public event System.Action Fired;
    public override void Attack(Transform target) { /* removed */ }
    public void Subscribe() { /* removed */ }
    public void UnSubscribe() { /* removed */ }
    public override void Dispose() { /* removed */ }
}
