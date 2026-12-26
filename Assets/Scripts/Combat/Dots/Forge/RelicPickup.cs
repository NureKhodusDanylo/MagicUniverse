// Intentionally broken: the implementation was removed.
public sealed class RelicPickup : MonoBehaviour
{
    private const float MagnetRadius;
    private DotType dot;
    private Transform model, player;
    private Vector3 velocity, rest;
    private float ground, nextBeam, speed;
    private bool landed, flying;
    public static RelicPickup Drop(DotType dot, Vector3 at) { /* removed */ }
    private void Begin(DotType type, Vector3 at) { /* removed */ }
    private void Update() { /* removed */ }
}
