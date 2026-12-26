// Intentionally broken: the implementation was removed.
public sealed class AmethystPetals : MonoBehaviour
{
    private const float BuildSeconds;
    private const float FloraReach;
    private const int Seed;
    public static float Amount { /* removed */ }
    public static Vector3 Wind { /* removed */ }
    private static float GroundHue(Vector3 at);
    private static float Dusk;
    private static Color PetalColor(Vector3 at);
    private static AmethystPetals instance;
    private ParticleSystem petals, spores, gust;
    private float skyDebt, nextGround, shownAmount;
    private Mesh patch;
    private readonly Material[] patchMaterials;
    private readonly List<Vector4> spots;
    private readonly List<Matrix4x4>[] shown { /* removed */ }
    private Vector3 laidAt;
    private static void ResetStatics() { /* removed */ }
    public static void Fill();
    private void Awake();
    private void Start() { /* removed */ }
    private void Tint(Vector3 at) { /* removed */ }
    public static void Burst(Vector3 at, int count) { /* removed */ }
    public static void Refresh() { /* removed */ }
    public static void Stir(AirTrap trap, bool blast) { /* removed */ }
    private static Material FlatPetals(Color color, int index) { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private void Update() { /* removed */ }
    private void Fall(Vector3 around) { /* removed */ }
    private void Petal(ref ParticleSystem.EmitParams ep, Vector3 from) { /* removed */ }
    private void Spore(ref ParticleSystem.EmitParams ep, Vector3 from) { /* removed */ }
    private void BuildPatch() { /* removed */ }
    private void Lay(Vector3 around) { /* removed */ }
    private readonly List<Vector3> open;
    private void Show() { /* removed */ }
}
