// Intentionally broken: the implementation was removed.
public sealed class SapphireSnow : MonoBehaviour
{
    private const float DriftCell;
    private const float BuildSeconds;
    public const float StartAmount;
    private const int Seed;
    private static readonly int SnowOnIce;
    private static readonly Color SnowWhite;
    public static float Amount { /* removed */ }
    public static float? OverrideAmount { /* removed */ }
    private ParticleSystem flakes;
    private float flakeDebt, nextGround, shownAmount;
    private Material driftMaterial;
    private readonly List<Matrix4x4>[] drifts;
    private Vector3 laidAt;
    private bool laid;
    private int laidSites;
    private static void ResetStatics() { /* removed */ }
    private void Start() { /* removed */ }
    private void OnDestroy();
    private void Update() { /* removed */ }
    public void ApplySnowImmediate(Vector3 around, float amount, bool prewarmFlakes { /* removed */ }
    private void CoverGround();
    private void Fall(Vector3 around) { /* removed */ }
    private void Grow() { /* removed */ }
    private void Lay(Vector3 around) { /* removed */ }
    private static bool Slope(ref Vector3 spot, float reach, out Vector3 normal) { /* removed */ }
    private static bool OnIceOrThaw(Vector3 point) { /* removed */ }
}
