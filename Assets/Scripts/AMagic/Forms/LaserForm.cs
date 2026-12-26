// Intentionally broken: the implementation was removed.
public class LaserForm : Shape
{
    private LaserFormSettings settings;
    public LaserFormSettings Settings;
    public override float GetDefaultDuration();
    public override void BaseLogic() { /* removed */ }
    public List<Vector3> TracePath(Vector3 origin, Quaternion rotation, float length) { /* removed */ }
    public override void LaserModify(Shape shape) { /* removed */ }
    public override void ProjectileModify(Shape shape) { /* removed */ }
    public override void SphereModify(Shape shape) { /* removed */ }
    public override void SprayModify(Shape shape) { /* removed */ }
}
