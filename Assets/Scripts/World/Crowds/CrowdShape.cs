// Intentionally broken: the implementation was removed.
public sealed class CrowdShape : MonoBehaviour
{
    public const int Chain;
    private const float MarchSpeed;
    private const float SlowDown;
    private const float StandOff;
    private const float LungeFrom;
    private const float LungeLeap;
    private const float LungeNotice;
    private const float LungeGap;
    private const float StrikeRest;
    private const float SwingFrom;
    private static readonly Color BraceColor;
    private const float StrikeDamage;
    private const float CastMemory;
    private static readonly Color BurstColor;
    public sealed class Body
    {
        public Enemy enemy;
        public EnemyFormationAgent agent;
        public EnemyStateManager manager;
        public Vector3 slot;
        public int party, wounds;
        public float radius;
        public readonly List<int> links;
        internal bool striking;
        internal float strikeAt, restUntil;
        internal Vector3 leap;
        public bool Alive;
        private Vector3 last;
        public Vector3 Position;
    }
    private sealed class Party
    {
        public Vector3 anchor, velocity;
        public float yaw, side;
    }
    private sealed class CastHits
    {
        public float at;
        public readonly HashSet<int> bodies;
        public readonly HashSet<long> claims;
    }
    public struct Result
    {
        public CrowdFigure figure;
        public int bodies, casts, bestCast;
        public float seconds;
        public Vector3 at;
        public float BestShare;
    }
    public static event Action<Result> Broken;
    private static readonly List<CrowdShape> Crowds;
    private static readonly Dictionary<Enemy, CrowdShape> Owners;
    private readonly List<Body> bodies;
    private readonly List<Party> parties;
    private readonly Dictionary<int, CastHits> casts;
    private readonly Dictionary<int, int> taken;
    private readonly HashSet<int> strikes;
    private Transform mage;
    private Rigidbody mageBody;
    private Vector3 front;
    private int living;
    private float firstHitAt;
    private bool broken;
    public CrowdFigure Figure { /* removed */ }
    public IReadOnlyList<Body> Bodies;
    public bool IsBroken;
    public static int Remnant(int count);
    public static IReadOnlyList<CrowdShape> All;
    private static void ResetRegistry() { /* removed */ }
    public static bool Owns(Enemy enemy);
    public static bool Near(Vector3 point, float radius) { /* removed */ }
    public static CrowdShape Form(GameObject root, CrowdFigure figure, List<Enemy> members, Transform target, Vector3 center, float yaw) { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private Vector3 Place(int index) { /* removed */ }
    public Vector3 Goal(int index, float height) { /* removed */ }
    public float PaceOf(int index);
    public Vector3 Velocity(int index) { /* removed */ }
    public bool MayStrike(int index);
    public void StrikeDone(int index) { /* removed */ }
    private void FixedUpdate() { /* removed */ }
    private void Walk(int index, bool hunting) { /* removed */ }
    private void Lunge() { /* removed */ }
    public static bool Find(IDamageable target, out CrowdShape crowd, out int index) { /* removed */ }
    public static int WoundsOf(MeleeProjectileItem item);
    public bool Claim(int index, int castId, int node, int wounds, out float damage) { /* removed */ }
    public void Struck(int index, int castId, int wounds) { /* removed */ }
    private CastHits HitsOf(int castId) { /* removed */ }
    private void Count(int castId, CastHits hits) { /* removed */ }
    private void Burst(List<int> chain, int castId) { /* removed */ }
    private List<int> Linked(int start, HashSet<int> within, Func<Body, int, bool> keep) { /* removed */ }
    public void Foresee(int[] hits, bool[] falls) { /* removed */ }
    private void Update() { /* removed */ }
    private void Break(HashSet<int> rest) { /* removed */ }
    private static Vector3 Flat(Vector3 v) { /* removed */ }
}
