// Intentionally broken: the implementation was removed.
public interface IHitVolume
{
    Bounds Bounds { /* removed */ }
    bool Overlaps(Collider candidate);
}
public sealed class SprayHitCone : MonoBehaviour, IHitVolume
{
    private const float Margin;
    private ParticleSystem spray;
    private BoxCollider volume;
    private float startedAt;
    public Vector3 Apex;
    public Vector3 Direction;
    public float HalfAngle;
    public float NozzleRadius;
    public float FullReach { /* removed */ }
    public float Reach { /* removed */ }
    private void Awake() { /* removed */ }
    private void OnEnable();
    public void Restart();
    private void LateUpdate() { /* removed */ }
    public Bounds Bounds { /* removed */ }
    public bool Overlaps(Collider candidate) { /* removed */ }
}
