// Intentionally broken: the implementation was removed.
public class Weapon : MonoBehaviour, IDisposable, IInitializable
{
    public float Damage;
    public float Cooldown;
    public float Delay;
    public float Duration;
    protected float projectileSpeed;
    protected float projectileScale;
    public Weapon() { /* removed */ }
    public Weapon(float damage) { /* removed */ }
    public virtual void Attack() { /* removed */ }
    public virtual void Attack(IDamageable damageable) { /* removed */ }
    public virtual void Attack(Transform target) { /* removed */ }
    public virtual void Dispose() { /* removed */ }
    public virtual void Init() { /* removed */ }
    public virtual void EndAttack() { /* removed */ }
}
