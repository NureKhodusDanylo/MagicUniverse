// Intentionally broken: the implementation was removed.
public sealed class MeleeSpellVisual : MonoBehaviour
{
    private sealed class Part
    {
        public Transform transform;
        public Renderer renderer;
        public bool secondary;
        public float opacity;
    }
    private static readonly int TintId;
    private static readonly int OpacityId;
    private static readonly int BrightnessId;
    private static Material ribbonMaterial, solidMaterial, sparkMaterial;
    private static readonly Dictionary<string, Mesh> Meshes;
    private MeleeProjectileDef def;
    private bool display;
    private Transform body, spinner;
    private readonly List<Part> parts;
    private readonly List<Transform> satellites;
    private Transform jawTop, jawBottom;
    private Mesh dynamicMesh;
    private Ribbon dynamicRibbon;
    private float nextJitter, brightness;
    private TrailRenderer trail;
    private ParticleSystem sparks;
    private MaterialPropertyBlock block;
    private float lastProgress, lastAge, lastRadius;
    private Vector3 lastForward;
    private float dyingSince;
    private bool SpinsAroundForward;
    private bool Upright;
    public static MeleeSpellVisual Create(Transform parent, MeleeProjectileDef def, bool display) { /* removed */ }
    private void Build(MeleeProjectileDef definition, bool showcase) { /* removed */ }
    private void BuildShape() { /* removed */ }
    private Part AddPart(string name, Transform parent, Mesh mesh, Material material, bool secondary, float scale { /* removed */ }
    private void BuildTrail() { /* removed */ }
    private void BuildSparks() { /* removed */ }
    public void Sample(float progress, float age, float radius, Vector3 forward, float roll, float opacity) { /* removed */ }
    private float Fade(float t) { /* removed */ }
    private void AnimateShape(float t, float age) { /* removed */ }
    private void AnimateSatellites(float age) { /* removed */ }
    private void CrescentStrip(float sweep, float widthFactor, float pull) { /* removed */ }
    private void LightningStrip() { /* removed */ }
    private void WaveStrip(float age) { /* removed */ }
    private static Vector3[] Fill(int count, Vector3 value) { /* removed */ }
    public void Dissolve(float duration { /* removed */ }
    private void Update() { /* removed */ }
    private void Burst() { /* removed */ }
    public void Release() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    public static Material RibbonMaterial { /* removed */ }
    private static void EnsureMaterials() { /* removed */ }
    private static Mesh Cached(string key, Func<Mesh> make) { /* removed */ }
    private static Mesh Sphere() { /* removed */ }
    private static Mesh RingMesh(float radius, float width);
    private static Mesh ArcMesh(float radius, float width, float arc, float height { /* removed */ }
    private static Mesh BandMesh(float radius, float height) { /* removed */ }
    private static float[] Fill(int count, float value) { /* removed */ }
    private static Mesh SpearMesh(float from, float to, float width, bool tailFade { /* removed */ }
    private static Mesh FlatLine(Vector3 from, Vector3 to, float width) { /* removed */ }
    private static Mesh PolyMesh(Vector3[] corners, float width) { /* removed */ }
    private static Mesh StarMesh(int pointsCount, float outer, float inner, float width) { /* removed */ }
    private static Mesh HelixMesh(float phase) { /* removed */ }
    private static Mesh VortexMesh(int arms) { /* removed */ }
    private static Mesh PillarMesh() { /* removed */ }
    private static Mesh WallMesh(float arc) { /* removed */ }
    private static Mesh BladesMesh(int count, float inner, float outer) { /* removed */ }
    private static Mesh PetalsMesh(int count, float offsetDegrees) { /* removed */ }
    private static Mesh ShardMesh() { /* removed */ }
    private sealed class Ribbon
    {
        private const float VolumeShare;
        private readonly List<Vector3> vertices;
        private readonly List<Vector2> uvs;
        private readonly List<int> triangles;
        public void Clear() { /* removed */ }
        public void Strip(IList<Vector3> points, IList<Vector3> sides, IList<float> widths, bool closed, bool volume { /* removed */ }
        private void Emit(IList<Vector3> points, IList<Vector3> sides, IList<float> widths, bool closed, float scale) { /* removed */ }
        public void Apply(Mesh mesh) { /* removed */ }
        public Mesh ToMesh(string name) { /* removed */ }
    }
}
