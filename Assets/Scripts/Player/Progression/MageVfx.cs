// Intentionally broken: the implementation was removed.
public sealed class MageVfx : MonoBehaviour
{
    private Mesh mesh;
    private Material material;
    public static MageVfx Create(Transform parent, string label, Color color, bool ring) { /* removed */ }
    public static TrailRenderer CreateTrail(Transform parent, float width) { /* removed */ }
    public void Opacity(float alpha) { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
