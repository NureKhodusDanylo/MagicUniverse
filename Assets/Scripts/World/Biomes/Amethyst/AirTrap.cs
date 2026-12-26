// Intentionally broken: the implementation was removed.
public sealed class AirTrap : MonoBehaviour
{
    public const float Radius;
    public const float TriggerRadius;
    public const float FloorLift;
    private const float ColumnRadius;
    public const float BlastDelay;
    private const float OpenSeconds;
    private const float ColumnHeight;
    private const float Underdig;
    private static readonly Color StoneColor;
    private static readonly Color CrystalColor;
    private static readonly Color CrackDark;
    public Vector3 Centre { /* removed */ }
    public bool Armed;
    public bool ArmedForMage;
    public float BlastTime;
    public float Open;
    public Vector3? Landing { /* removed */ }
    private float sprungAt;
    private bool mageAway;
    private Transform glow, column;
    private Light lamp;
    private ParticleSystem swirl, streaks, suction;
    private Material columnMaterial, crackMaterial, glowMaterial;
    private static Material wallMaterial;
    private static Texture2D wallRamp;
    public static AirTrap Build(Transform parent, Vector3 centre) { /* removed */ }
    public bool Over(Vector3 point, float radius);
    private static float Bowl(float r);
    private static float Lift(float sink);
    public float FloorAt(Vector3 point) { /* removed */ }
    private Terrain terrain;
    private int pitX, pitZ, span;
    private float step, heightScale;
    private Vector3 origin;
    private float[,] level, drop, dug;
    private float shownOpen;
    private bool Survey(ref Vector3 centre) { /* removed */ }
    private float RestGround(float lx, float lz) { /* removed */ }
    private float GroundNow(float lx, float lz) { /* removed */ }
    private sealed class Sinker
    {
        public Mesh mesh;
        public Vector3[] rest, now;
        public float[] sink;
        public MeshRenderer renderer;
        public MeshCollider solid;
        public bool shutHidden, faceted;
    }
    private readonly List<Sinker> sinkers;
    private Sinker AddSinker(string name, List<Vector3> vertices, List<float> sinks, List<Vector2> uvs, List<int> tris, Material material, bool shutHidden, bool faceted) { /* removed */ }
    private void BuildWall(System.Random rng) { /* removed */ }
    private void BuildCracks(System.Random rng) { /* removed */ }
    private readonly List<(Transform part, Vector3 position, Quaternion rotation, Vector3 radial, float tilt)> rim;
    private void BuildRim(System.Random rng) { /* removed */ }
    private void Dig(float open) { /* removed */ }
    private void CarryUp() { /* removed */ }
    private void Raise(Rigidbody body) { /* removed */ }
    public void MageLeft();
    public void Spring() { /* removed */ }
    private void Update() { /* removed */ }
    private void Blow() { /* removed */ }
    private void Crumble() { /* removed */ }
    private void BuildSwirl() { /* removed */ }
    private static void Swirl(ParticleSystem.VelocityOverLifetimeModule drift, float orbit, float radial, float rise) { /* removed */ }
    private void BuildColumn() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private static Material WallMaterial { /* removed */ }
}
