// Intentionally broken: the implementation was removed.
public sealed class FormCastFx : MonoBehaviour
{
    private const int MaxLights;
    private const int MaxDressed;
    private static int activeLights, dressed;
    private bool countsDressed;
    private ShardType type;
    private Color color;
    private bool built, ownsLight, replayed;
    private float armedAt;
    private Transform fx;
    private Light glow;
    private readonly List<(ParticleSystem system, float rate)> emitters;
    private readonly List<(Transform ring, Vector3 axis, float speed)> rings;
    private Transform beam, muzzle, tip;
    private LineRenderer helixA, helixB, core, sheath;
    private ParticleSystem stream;
    private LaserGrow grow;
    private float nextBurn;
    private SprayHitCone cone;
    private ParticleSystem wind;
    private ParticleSystem pulses;
    private Transform ground;
    private float localRadius;
    public static void Attach(GameObject target, ShardType form) { /* removed */ }
    private void Arm(ShardType form) { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void AcquireLight() { /* removed */ }
    private void Build() { /* removed */ }
    private Transform RingPart(string name, Transform parent, bool dashed, float radius, Vector3 tilt, Vector3 axis, float speed, float brightness) { /* removed */ }
    private ParticleSystem Emitter(string name, Transform parent, int max, float rate, Material material { /* removed */ }
    private ParticleSystem RingEmitter(string name, Transform parent, float rate, float brightness) { /* removed */ }
    private void BuildFire() { /* removed */ }
    private void BuildWater() { /* removed */ }
    private LineRenderer Band(string name, Color tint, float alpha) { /* removed */ }
    private LineRenderer Helix(string name) { /* removed */ }
    private void BuildAir() { /* removed */ }
    private void BuildEarth() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void SetRates(float factor) { /* removed */ }
    private void Shine(float range, float intensity) { /* removed */ }
    private void UpdateLaser(float pulse) { /* removed */ }
    private static Vector3 Direction(Vector3 v, Vector3 fallback);
    private static void SetLine(LineRenderer line, IReadOnlyList<Vector3> path, Vector3 start, Vector3 end) { /* removed */ }
    private static void DrawHelix(LineRenderer line, IReadOnlyList<Vector3> path, float radius, float twist, float width) { /* removed */ }
    private static void DrawHelix(LineRenderer line, Vector3 start, Vector3 axis, float length, float radius, float twist, float width) { /* removed */ }
    private void UpdateSpray(float pulse) { /* removed */ }
    private static void SetWorldScale(Transform target, float size) { /* removed */ }
    public static void CastFlash(Vector3 position, Quaternion rotation, IReadOnlyList<Shape> chain) { /* removed */ }
    private static IEnumerator Burst(Vector3 position, Quaternion rotation, Color color, float delay, float size) { /* removed */ }
}
