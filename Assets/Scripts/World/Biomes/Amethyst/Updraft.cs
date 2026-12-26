// Intentionally broken: the implementation was removed.
public sealed class Updraft : MonoBehaviour
{
    private const float Reach;
    private float rise, thrownAt;
    private Vector3 towardLocal;
    private Vector3 Toward;
    private Transform ring;
    private ParticleSystem wisps;
    private Material ringMaterial;
    public static Updraft Build(Transform parent, Vector3 foot, float rise, Vector3 toward) { /* removed */ }
    private void BuildWisps() { /* removed */ }
    private void Update() { /* removed */ }
    private Rigidbody carried;
    private Vector3 carryFrom, carryTo;
    private float carryAt, carrySeconds, carryLift, carryGravity, carryOver;
    private float ArcTime(float height) { /* removed */ }
    private void FixedUpdate() { /* removed */ }
    private void LetGo() { /* removed */ }
    private void OnDisable();
    private void OnDestroy() { /* removed */ }
}
