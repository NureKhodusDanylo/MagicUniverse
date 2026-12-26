// Intentionally broken: the implementation was removed.
public sealed class RubyAsh : MonoBehaviour
{
    private const float FlakeRadius;
    private const float EmberRadius;
    private const float HazeRadius;
    private static readonly Color AshFlakeBase;
    private static readonly Color AshFlakeDark;
    private static readonly Color AshFlakeLight;
    private static readonly Color EmberHot;
    private static readonly Color EmberDeep;
    private static readonly Color HazeDark;
    private static readonly Color HazeWarm;
    private static readonly Color AshFogColor;
    private static readonly Color AshAmbientSky;
    private static readonly Color AshAmbientEquator;
    private static readonly Color AshAmbientGround;
    private static readonly Color AshSkyTop;
    private static readonly Color AshSkyHorizon;
    private static readonly Color AshSkyGround;
    private static readonly Color AshCloudLit;
    private static readonly Color AshCloudShadow;
    private const float AshCloudCoverageThreshold;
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
    private static readonly int DayGlintsId;
    private static readonly int PlanetId;
    private static readonly int StarIntensityId;
    private static readonly int ExposureId;
    public static float AshAmount { /* removed */ }
    public static float SkyBlanket { /* removed */ }
    private ParticleSystem ashFlakes;
    private ParticleSystem embers;
    private ParticleSystem ashMist;
    private float targetAsh;
    private float targetSky;
    private float flakeDebt;
    private float emberDebt;
    private float mistDebt;
    private Material starMaterial;
    private float starBaseline;
    private bool starDirty;
    private static void ResetStatics() { /* removed */ }
    public void SetTargets(float ashTarget, float skyTarget) { /* removed */ }
    private void Start() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void OnDestroy();
    private void Update() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void EmitFlakes(Vector3 center, Vector3 wind, float dt) { /* removed */ }
    private void EmitEmbers(Vector3 center, Vector3 wind, float dt) { /* removed */ }
    private void EmitMist(Vector3 center, Vector3 wind, float dt) { /* removed */ }
    private void RestoreStarIntensity() { /* removed */ }
    private static void LerpColor(Material mat, int id, Color target, float t) { /* removed */ }
    private static void LerpFloat(Material mat, int id, float target, float t) { /* removed */ }
    private static Vector3 Around(Vector3 center, float radius) { /* removed */ }
}
