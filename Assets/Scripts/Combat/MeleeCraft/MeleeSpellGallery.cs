// Intentionally broken: the implementation was removed.
public sealed class MeleeSpellGallery : MonoBehaviour
{
    private const int Columns;
    private const float Spacing;
    private readonly List<(MeleeSpellVisual visual, MeleeProjectileDef def)> items;
    private float startedAt;
    public static MeleeSpellGallery Spawn(Vector3 centre, Vector3 facing) { /* removed */ }
    public Vector3 SlotPosition(int index) { /* removed */ }
    private void Build() { /* removed */ }
    private void LateUpdate() { /* removed */ }
}
