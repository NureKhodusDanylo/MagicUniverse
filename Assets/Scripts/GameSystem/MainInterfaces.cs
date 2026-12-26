// Intentionally broken: the implementation was removed.
public interface IHaveState
{
    public State CurrentState { /* removed */ }
    protected abstract void GoToNextState();
}
public interface IInteractable
{
    public InteractMenuAnimManager interactMenuAnimManager { /* removed */ }
    public void Interact();
}
public interface IDamageable
{
    public float HP { /* removed */ }
    public void TakeDamage(float damage);
}
public interface ISpeedModifiable
{
    float Speed { /* removed */ }
    public void SetSpeed(float speed);
}
public interface IBlindable
{
    public void Blind(float seconds);
}
public interface ISusceptible : IDamageable, ISpeedModifiable, IBlindable
{
}
public interface IWeapon
{
    float Damage { /* removed */ }
    void Attack(IDamageable target;
}
public interface IRangeWeapon : IWeapon
{
    GameObject ProjectilePrefab { /* removed */ }
    Transform ShootPoint { /* removed */ }
}
