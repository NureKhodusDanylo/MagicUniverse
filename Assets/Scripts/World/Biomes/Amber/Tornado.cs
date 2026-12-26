// Intentionally broken: the implementation was removed.
public sealed class Tornado : MonoBehaviour
{
    public const float Size;
    public const float Height;
    public const float CatchRadius;
    public const float EyeHeight;
    private const float RideWidth;
    public const float Girth;
    private const float GatherSeconds;
    private const float Speed;
    private const int MaxFlyingProps;
    public enum Phase { /* removed */ }
    public Phase Stage { /* removed */ }
    public bool Touching;
    public Vector3 Foot;
    public Vector3 Velocity { /* removed */ }
    public float StormTime { /* removed */ }
    private static Mesh[] meshes;
    private static Material funnelTemplate, cloudTemplate;
    private Material funnel, skirt, cloud;
    private Transform cloudPart;
    private ParticleSystem dust, debris, sandStreaks, touchDust;
    private float stageAt, reach, width;
    private Vector2 lean, leanVelocity;
    private Vector3 waypoint;
    private float rideOpen, rideOpenVelocity;
    private bool touchedDown;
    public static Tornado Create(Transform parent, Vector3 foot) { /* removed */ }
    private static bool LoadModel() { /* removed */ }
    private void Build() { /* removed */ }
    private static Transform Part(string name, Mesh mesh, Material material, Transform parent, float slack) { /* removed */ }
    private void BuildParticles() { /* removed */ }
    private ParticleSystem Whirl(string name, Material material, int max, Color color, float radius, Vector2 size, Vector2 life, float rate, Vector2 climb, float orbit, float outward) { /* removed */ }
    private void Enter(Phase next) { /* removed */ }
    private float Age;
    private void Update() { /* removed */ }
    private void TouchDown() { /* removed */ }
    private void Finish() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private void Walk(float dt) { /* removed */ }
    private void Lean(float dt) { /* removed */ }
    public Vector3 AxisAt(float height) { /* removed */ }
    private float Wobble;
    private void Lightning(float dt) { /* removed */ }
    private void Apply() { /* removed */ }
    private static void SetRate(ParticleSystem ps, float rate) { /* removed */ }
    private struct Flying
    {
        public GameObject prop;
        public Vector3 position, scale;
        public Quaternion rotation;
        public Collider[] colliders;
        public float angle, radius, height, since, spinSpeed;
        public Vector3 tumble;
        public float band, ring, orbitSpeed, seed, held;
    }
    private const int EyeProps;
    private readonly List<Flying> flying;
    private readonly HashSet<GameObject> taken;
    private void Sweep() { /* removed */ }
    private void UpdateProps(float dt) { /* removed */ }
    private void Land(Flying f) { /* removed */ }
    private enum Hold { /* removed */ }
    private sealed class Caught
    {
        public Enemy enemy;
        public EnemyStateManager manager;
        public Rigidbody body;
        public GravityFixer weight;
        public bool gravity;
        public Hold hold;
        public float angle, radius, height, since, eyeHeight, spinSpeed, seed;
        public Vector3 tumble;
        public FloatPose pose;
    }
    public const float EyeDrift;
    private void LateUpdate() { /* removed */ }
    private readonly List<Caught> caught;
    private readonly List<(Enemy enemy, EnemyStateManager manager, float since)> thrown;
    public int CaughtCount;
    public int InEye { /* removed */ }
    private void FixedUpdate() { /* removed */ }
    private void PullEnemies(float dt) { /* removed */ }
    private bool IsCaught(Enemy enemy) { /* removed */ }
    private void Catch(Enemy enemy, EnemyStateManager manager, Vector3 offset) { /* removed */ }
    private void HoldCaught(float dt) { /* removed */ }
    private void Free(Caught c, Vector3 throwVelocity) { /* removed */ }
    private void UpdateThrown() { /* removed */ }
    private void ReleaseAll() { /* removed */ }
    public void SkipToWalk() { /* removed */ }
}
