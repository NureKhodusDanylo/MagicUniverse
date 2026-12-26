// Intentionally broken: the implementation was removed.
public class SprayForm : Shape
{
    private SprayFormSettings settings;
    private System.Collections.Generic.List<GameObject> createdAnchors;
    private System.Collections.Generic.List<GameObject> clonedChains;
    public override float GetDefaultDuration();
    public override void BaseLogic() { /* removed */ }
    public override void LaserModify(Shape shape) { /* removed */ }
    public override void ProjectileModify(Shape shape) { /* removed */ }
    public override void SphereModify(Shape shape) { /* removed */ }
    public override void SprayModify(Shape shape) { /* removed */ }
    private IEnumerator FlyOutAnchor(GameObject anchor, Transform parentTransform, Vector3 startPos, Vector3 direction, float distance, float duration) { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
