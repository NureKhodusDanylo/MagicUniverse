// Intentionally broken: the implementation was removed.
public sealed class LavaJets : MonoBehaviour
{
    private const float WarnSeconds;
    private const float Radius;
    private const float SnapReach;
    private static readonly Color Lava;
    private static readonly Color LampColor;
    private sealed class Jet
    {
        public Vector3 at;
        public float born, warn, height, width, nextHurt, nextBurn, emitCarry, sprayCarry;
        public Transform column, core;
        public Light lamp;
        public bool burst;
    }
    private LavaFissure fissure;
    private readonly List<Jet> jets;
    private ParticleSystem blobs, spray;
    private float nextJetAt, nextSnapAt, airborne;
    private void Awake() { /* removed */ }
    private void Start();
    private void BuildEffects() { /* removed */ }
    private void Update() { /* removed */ }
    private void WatchForJumps(Transform mage) { /* removed */ }
    private void Erupt(Vector3 at, float warn) { /* removed */ }
    private bool Run(Jet jet, Transform mage) { /* removed */ }
    private void Spit(Jet jet, float speedMin, float speedMax, float sizeMin, float sizeMax, float lateral) { /* removed */ }
    private void Spray(Jet jet, float height) { /* removed */ }
    private void Burn(Jet jet, Transform mage, float height) { /* removed */ }
    private static void Retire(Jet jet) { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
