// Intentionally broken: the implementation was removed.
public sealed class RubyVolcano : MonoBehaviour
{
    private const float ConeRadius;
    private const float ConeHeight;
    private const float ConeTopRatio;
    private const float ConeSink;
    private const float ClearingRadius;
    private static readonly Color BasaltColor;
    private static readonly Color BasaltDarkColor;
    private static readonly Color BasaltMidColor;
    private static readonly Color ObsidianColor;
    private static readonly Color LavaColor;
    private static readonly Color LavaStreamColor;
    private static readonly Color CoreColor;
    private static readonly Color SmokeColor;
    private static readonly int EmissionColorId;
    public Vector3 Centre { /* removed */ }
    public Vector3 CraterPosition { /* removed */ }
    public float FootprintRadius;
    private readonly List<Material> ownedMaterials;
    private Material magmaPoolMat, magmaCoreMat, lavaFlowMat, obsidianMat;
    private Transform magmaPool, magmaCore;
    private Light craterLight, basalLight;
    private ParticleSystem smokePlume, emberPlume, magmaRockPlume, ashFlakePlume;
    private bool clearingAdded;
    private bool isBoiling, isErupting;
    private float activityStrength;
    private float eruptingBoostUntil;
    private float nextBoilingWaveAt;
    public static RubyVolcano Build(Vector3 at, int seed, Transform parent { /* removed */ }
    public static LavaBoulder LaunchSkyBoulder(Vector3 target, Vector3? sourceOrigin { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private void Compose(int seed) { /* removed */ }
    private void BuildHillsideApron(Material basaltDarkMat) { /* removed */ }
    private static float ConeRadiusAtY(float localY) { /* removed */ }
    private void BuildLavaStream(int index, float yaw, float rimY, System.Random rng) { /* removed */ }
    private ParticleSystem CreateCraterMeshPlume(string name, Vector3 localPos, Mesh mesh, Material mat, float radius, float rate, float life, Vector2 sizeRange, Vector2 speedRange, float gravity) { /* removed */ }
    public void SetActivity(bool boiling, bool erupting, float pulseStrength) { /* removed */ }
    public void TriggerEruptionBlast() { /* removed */ }
    private void SpawnEruptionMagmaBurst() { /* removed */ }
    private void Update() { /* removed */ }
    private void ApplyActivityState() { /* removed */ }
    private void EmitBaseBoilingShockwave() { /* removed */ }
    public void SpawnBoulderNear(Vector3 center, bool closeBias { /* removed */ }
    public void DropBoulderAt(Vector3 target) { /* removed */ }
    private bool IsBlockedTarget(Vector3 target) { /* removed */ }
    private Material Track(Material mat) { /* removed */ }
    private float GroundDelta(Vector3 worldXZ) { /* removed */ }
    private static void DisableShadows(Transform part) { /* removed */ }
    private static void SetRate(ParticleSystem ps, float rate) { /* removed */ }
    private sealed class CraterTracer : MonoBehaviour
    {
        private Vector3 start, end;
        private float startedAt, duration;
        private ParticleSystem trail;
        public static void Spawn(Vector3 crater, Vector3 impactTarget) { /* removed */ }
        private void Update() { /* removed */ }
    }
}
public sealed class LavaBoulder : MonoBehaviour
{
    public const float BlastRadius;
    private static readonly Color BasaltColor;
    private static readonly Color LavaColor;
    private static readonly Color HotColor;
    private static readonly Color TelegraphColor;
    private static readonly Color CoolingChunkColor;
    private static Mesh energyRingMesh;
    private static void ResetStatics() { /* removed */ }
    private Vector3 startPos, targetPos, spinAxis;
    private float startedAt, fallDuration, blastRadius;
    private Transform visualRoot, ringA, ringB;
    private ParticleSystem rockTrail, flakeTrail, smokeTrail;
    private bool detonated;
    public static LavaBoulder Create(Vector3 startPos, Vector3 target, float fallDuration, float blastRadius { /* removed */ }
    private void BuildVisuals() { /* removed */ }
    private ParticleSystem CreateTrailMeshSystem(string name, Mesh mesh, Material mat, float rate, Vector2 lifeRange, Vector2 sizeRange, float gravity) { /* removed */ }
    private void Update() { /* removed */ }
    private void Detonate() { /* removed */ }
    private void SpawnCoolingDebris() { /* removed */ }
    private static void StopTrail(ParticleSystem ps) { /* removed */ }
    private static void DisableShadows(Transform part) { /* removed */ }
    private static Mesh EnergyRingMesh() { /* removed */ }
    private sealed class CoolingDebris : MonoBehaviour
    {
        private float spawnedAt, startY;
        private const float StaySeconds;
        public void Init(float y) { /* removed */ }
        private void Update() { /* removed */ }
    }
}
