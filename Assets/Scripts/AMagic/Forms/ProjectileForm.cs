// Intentionally broken: the implementation was removed.
public class ProjectileForm : Shape
{
    private ProjectileFormSettings settings;
    public ProjectileFormSettings Settings;
    public Vector3 CustomLaunchVelocity { /* removed */ }
    public event Action OnDestroy;
    public override float GetDefaultDuration();
    public override void BaseLogic() { /* removed */ }
    private void Burst(GameObject stone) { /* removed */ }
    public override void LaserModify(Shape shape) { /* removed */ }
    private Shape previousShape;
    public override void ProjectileModify(Shape shape) { /* removed */ }
    private void SpawnFortificationAfterProjectile(GameObject _object) { /* removed */ }
    public override void SphereModify(Shape shape) { /* removed */ }
    public override void SprayModify(Shape shape) { /* removed */ }
}
