// Intentionally broken: the implementation was removed.
public static class LaserScorch
{
    public const float Interval;
    private const float BeamReach;
    private const int OpsPerSecond;
    public static Color FireColor;
    public const float HealAfter;
    public static int Steps, Marks, GrassCircles;
    public static string Last;
    private static float windowStart;
    private static int opsInWindow;
    private static Transform world;
    private static float nextWorldLookup;
    public static void Scorch(Vector3 start, Vector3 end, bool hit, RaycastHit info, float strength, float radius { /* removed */ }
    public static void Burst(Vector3 center, float radius, FirePalette fire, bool force { /* removed */ }
    private static void GroundAlong(Vector3 start, Vector3 end, float radius, FirePalette fire) { /* removed */ }
    private static bool Ground(Vector3 point, out float height, out Terrain found) { /* removed */ }
    private static bool Spend() { /* removed */ }
    public static Transform World { /* removed */ }
    private static Transform WorldProp(Transform part) { /* removed */ }
    private static void BurnAround(Vector3 point, float radius, FirePalette fire) { /* removed */ }
    private static void BurnAlong(Vector3 start, Vector3 end, float radius, FirePalette fire) { /* removed */ }
    private static class Trail
    {
        private const int MaxMarks;
        private static readonly Dictionary<Vector2Int, ScorchMark> marks;
        private static readonly Queue<Vector2Int> order;
        private const float Cell;
        public static void Mark(Terrain terrain, Vector3 point, float width, Vector3 heading, FirePalette fire) { /* removed */ }
    }
    private static readonly List<(GameObject prop, float at)> regrowing;
    public static void RegrowLater(GameObject prop) { /* removed */ }
    private sealed class Aftermath : MonoBehaviour
    {
        private static Aftermath instance;
        public static void Ensure() { /* removed */ }
        private void OnDestroy() { /* removed */ }
        private void Update() { /* removed */ }
    }
    private sealed class GrassFire : MonoBehaviour
    {
        private const float BurnDelay;
        private const int MaxBlazes;
        private static GrassFire instance;
        private readonly List<(Vector4 circle, float at)> pending;
        private readonly List<Vector4> due;
        private float nextPass;
        private int blazes;
        public static void Burn(Vector3 point, float radius, FirePalette fire) { /* removed */ }
        private void Update() { /* removed */ }
        private void Blaze(Vector3 point, float radius, FirePalette palette) { /* removed */ }
        private System.Collections.IEnumerator Expire(GameObject blaze, float after) { /* removed */ }
    }
}
public sealed class FirePalette
{
    public Color edge;
    public Color flameHot, flameCool, flameMid, flameEnd, emberBright, emberDim, ashGlow, light;
    public static readonly FirePalette Blue { /* removed */ }
    public static readonly FirePalette Red { /* removed */ }
}
public sealed class ScorchMark : MonoBehaviour
{
    private const int Across;
    private const float Stretch;
    private const int MaxSmoking;
    private static Material shared;
    private static int smoking, lights;
    private static readonly int HeatId;
    private Terrain terrain;
    private Mesh mesh;
    private float width, heat, lastHeat, expireAt;
    private MeshRenderer meshRenderer;
    private MaterialPropertyBlock block;
    private Light glow;
    private ParticleSystem embers, smoke;
    private bool ownsFx, ownsLight;
    public static ScorchMark Create(Terrain terrain, Vector3 center, float width, Vector3 heading, FirePalette fire) { /* removed */ }
    public void Heat(float newWidth, FirePalette newFire) { /* removed */ }
    private FirePalette fire;
    private static readonly int EdgeId;
    private void Recolor() { /* removed */ }
    public void Expire() { /* removed */ }
    private void Drape() { /* removed */ }
    private void BuildFx() { /* removed */ }
    private void Update() { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
public sealed class PropBurn : MonoBehaviour
{
    private const float CharTime;
    private const int MaxBurning;
    private static readonly int CharId;
    private static readonly Dictionary<int, Bounds> boundsCache;
    private static Shader burnShader;
    private static int burning, lights;
    private readonly List<Material> materials;
    private readonly List<(Renderer renderer, Material[] materials, UnityEngine.Rendering.ShadowCastingMode shadows)> originals;
    private readonly List<Collider> colliders;
    private Bounds bounds;
    private float startedAt;
    private int generation;
    private bool spread, crumbling, ownsLight;
    private Transform fx;
    private ParticleSystem flames, embers, smoke, ash;
    private float flameRate, emberRate, smokeRate;
    private Light glow;
    private FirePalette fire;
    public static bool Bounds(GameObject prop, out Bounds result) { /* removed */ }
    public static void Ignite(GameObject prop, Vector3 from, FirePalette fire { /* removed */ }
    private void Begin() { /* removed */ }
    private void BuildFx() { /* removed */ }
    private void Update() { /* removed */ }
    private static void SetRate(ParticleSystem system, float rate) { /* removed */ }
    private void Spread() { /* removed */ }
    private void Finish() { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
