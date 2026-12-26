// Intentionally broken: the implementation was removed.
public class SphereForm : Shape
{
    private SphereFormSettings settings;
    private Shape previousShape;
    public override float GetDefaultDuration();
    private bool disableGrow;
    public override void BaseLogic() { /* removed */ }
    private IEnumerator ReturnStaticSphereDirectly(GameObject sphere, float delay) { /* removed */ }
    public override void LaserModify(Shape shape) { /* removed */ }
    private IEnumerator FlyAndSpawnSpheres(GameObject flyingSphere, Vector3 direction, float speed, float duration, float spawnInterval, List<Vector3> path { /* removed */ }
    private void TriggerSpawnOrPropagate(Vector3 pos, Quaternion rot, float currentScale) { /* removed */ }
    public override void ProjectileModify(Shape shape) { /* removed */ }
    public void ActivationNextAfterProjectile(GameObject _object) { /* removed */ }
    public override void SphereModify(Shape shape) { /* removed */ }
    private IEnumerator RotateOrbit(GameObject parent, float speed, float duration) { /* removed */ }
    private IEnumerator ReturnAnchorChildrenToPool(GameObject anchor, float delay) { /* removed */ }
    public override void SprayModify(Shape shape) { /* removed */ }
    public override void Deactivate(GameObject obj) { /* removed */ }
    private IEnumerator StayThenDeactivate(GameObject obj) { /* removed */ }
}
