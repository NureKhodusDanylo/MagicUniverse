// Intentionally broken: the implementation was removed.
public sealed class EmeraldRain : MonoBehaviour
{
    private const float RainRadius;
    private const float SplashRadius;
    private const float MistRadius;
    private const float GroundCoverInterval;
    private const float StormCloudCoverageThreshold;
    private static readonly Vector2 EmeraldHueBand;
    private static readonly Color GroundCoverColor;
    private static readonly Color RainDeep;
    private static readonly Color RainBright;
    private static readonly Color SplashDropDeep;
    private static readonly Color SplashDropBright;
    private static readonly Color SplashRingMint;
    private static readonly Color SplashRingBright;
    private static readonly Color MistDeep;
    private static readonly Color MistBright;
    private static readonly Color StormFogColor;
    private static readonly Color StormAmbientSky;
    private static readonly Color StormAmbientEquator;
    private static readonly Color StormAmbientGround;
    private static readonly Color StormSkyTop;
    private static readonly Color StormSkyHorizon;
    private static readonly Color StormSkyGround;
    private static readonly Color StormCloudLit;
    private static readonly Color StormCloudShadow;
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
    private static float staticRainIntensity;
    private static float staticFloodIntensity;
    public static EmeraldRain Instance { /* removed */ }
    public float RainIntensity { /* removed */ }
    public float FloodIntensity { /* removed */ }
    private ParticleSystem rainStreaks;
    private ParticleSystem splashDrops;
    private ParticleSystem splashRings;
    private ParticleSystem acidMist;
    private Mesh rainMesh;
    private Material rainMaterial;
    private Material dropMaterial;
    private Material ringMaterial;
    private float targetRain;
    private float targetFlood;
    private float rainDebt;
    private float splashDebt;
    private float mistDebt;
    private float nextGroundCoverAt;
    private float lightningFlash;
    private bool groundCoverActive;
    private Material starMaterial;
    private float starBaseline;
    private bool starDirty;
    private static void ResetStatics() { /* removed */ }
    private void Awake() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void Start() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    public void SetTargets(float rainTarget, float floodTarget) { /* removed */ }
    public void TriggerLightningFlash(float intensity { /* removed */ }
    public void Snap(float rain, float flood) { /* removed */ }
    public void SpawnAcidSplash(Vector3 worldPos, float scale { /* removed */ }
    private void Update() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void EnsureSystems() { /* removed */ }
    private void EmitRain(Vector3 center, Vector3 wind, float dt) { /* removed */ }
    private void EmitGroundSplashes(Vector3 center, float dt) { /* removed */ }
    private void EmitMist(Vector3 center, Vector3 wind, float mistStrength, float dt) { /* removed */ }
    private void UpdateGroundCover(bool surface) { /* removed */ }
    private void ReleaseGroundCover() { /* removed */ }
    private void RestoreStarIntensity() { /* removed */ }
    private static Material CreateParticleMeshMaterial(string matName, Color baseColor, bool additive) { /* removed */ }
    private static Mesh BuildRainShardMesh() { /* removed */ }
    private static void LerpColor(Material mat, int id, Color target, float t) { /* removed */ }
    private static void LerpFloat(Material mat, int id, float target, float t) { /* removed */ }
    private static Vector3 Around(Vector3 center, float radius) { /* removed */ }
}
