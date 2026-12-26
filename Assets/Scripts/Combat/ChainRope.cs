// Intentionally broken: the implementation was removed.
public sealed class ChainRope : MonoBehaviour
{
    public enum Phase { /* removed */ }
    public Phase State { /* removed */ }
    public Vector3 TipPosition;
    public int Count;
    public Vector3 Joint(int index);
    public float linkLength;
    public int maxLinks;
    public float linkRadius;
    public bool sparks;
    public bool dangerStrip;
    public Material linkMaterialA, linkMaterialB;
    public Color glowColor;
    public GameObject tipPrefab;
    public float tipSink;
    public Material hazardMaterial, trailMaterial;
    public float hazardWidth;
    public LayerMask groundLayers;
    public Vector3 gravity;
    public float damping;
    public float groundFriction;
    private Transform anchor;
    private Vector3[] positions, previous;
    private float[] groundHeight;
    private int count;
    private Vector3 flightFrom, landing, flightDirection;
    private float flightTime, flightClock, arc, crumbleClock, twangClock;
    private Vector3[] linkVelocity, linkSpin;
    private Vector3 tipVelocity, tipSpin;
    private const float CrumbleTime;
    private Transform tip;
    private TrailRenderer tipTrail;
    private Light tipLight;
    private LineRenderer hazardLine;
    private ParticleSystem sparkSystem;
    private readonly List<Transform> links;
    private readonly List<Renderer> linkRenderers;
    private MaterialPropertyBlock block;
    private static Mesh linkMesh;
    private static readonly int EmissionId;
    private static readonly int IntensityId;
    private static readonly int LengthId;
    public event System.Action<Vector3> Embedded;
    public static ChainRope Create(string name) { /* removed */ }
    public void Build() { /* removed */ }
    public void Throw(Transform hand, Vector3 target, float time, float arcHeight) { /* removed */ }
    public void Crumble() { /* removed */ }
    public void Hide() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private Vector3 TipAttach();
    private void MoveTip(float dt) { /* removed */ }
    private void Constrain(bool pinTip) { /* removed */ }
    private void SampleGround() { /* removed */ }
    private void Collide() { /* removed */ }
    private void UpdateVisuals(float dt) { /* removed */ }
    private void UpdateCrumble(float dt) { /* removed */ }
    private void Burst(Vector3 at, int amount, float speed { /* removed */ }
    private ParticleSystem BuildSparks() { /* removed */ }
    private void SetVisible(bool visible) { /* removed */ }
    private static Mesh BuildLinkMesh() { /* removed */ }
    private static Vector3 Horizontal(Vector3 v) { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
