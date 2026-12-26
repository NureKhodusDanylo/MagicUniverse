// Intentionally broken: the implementation was removed.
public sealed class Sandstorm : MonoBehaviour
{
    private const float FirstStorm;
    private const float StreakRadius;
    private static readonly Color SandDay;
    private static readonly Color Grain;
    private static readonly int SkyTopId;
    private static readonly int SkyHorizonId;
    private static readonly int FogColorId;
    private static readonly int GroundColorId;
    private static readonly int CloudLitColorId;
    private static readonly int CloudShadowColorId;
    private static readonly int CloudCoverageId;
    private static readonly int AuroraId;
    private static readonly int NebulaId;
    private static readonly int ManaStreamsId;
    private static readonly int PlanetId;
    private static readonly int StarIntensityId;
    public static float Amount { /* removed */ }
    public static bool Raging;
    public static Vector3 Wind { /* removed */ }
    private ParticleSystem streaks, haze, drift, bits;
    private float nextStorm;
    private Material starMaterial;
    private float starBaseline;
    private bool starDirty;
    private static void ResetStatics() { /* removed */ }
    private void Start() { /* removed */ }
    public void Raise(float rage { /* removed */ }
    public void Calm() { /* removed */ }
    private void Update() { /* removed */ }
    private void FixedUpdate() { /* removed */ }
    private void Emit(Vector3 centre, float gust, float dt) { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void RestoreStars() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private static void LerpColor(Material mat, int id, Color target, float t) { /* removed */ }
    private static void LerpFloat(Material mat, int id, float target, float t) { /* removed */ }
    private static Vector3 Around(Vector3 centre, float radius) { /* removed */ }
}
