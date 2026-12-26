// Intentionally broken: the implementation was removed.
public sealed class MeleeProjectilePickup : MonoBehaviour
{
    private const float MagnetRadius;
    private const float DisplayRadius;
    private MeleeProjectileItem item;
    private MeleeProjectileDef def;
    private MeleeSpellVisual visual;
    private TextMeshPro label;
    private Transform player;
    private Vector3 velocity, home;
    private float spawnedAt, speed;
    private bool landed, flying;
    public static MeleeProjectilePickup Drop(MeleeProjectileItem item, Vector3 position) { /* removed */ }
    private void Begin(MeleeProjectileItem variant) { /* removed */ }
    private void Update() { /* removed */ }
    private void Collect() { /* removed */ }
    private static bool LandingBelow(Vector3 from, float depth, out Vector3 ground) { /* removed */ }
}
