// Intentionally broken: the implementation was removed.
public sealed class DotInstance
{
    public DotDef def;
    public float hitDamage;
    public int ticksLeft, ticksDone, stacks;
    public float timer;
    public float vulnerability;
    public float dealt;
    public Transform source;
    public readonly HashSet<DotType> boosts;
    public float tickedAt;
    public bool consumed;
    public bool reborn;
    public float nextOnHit;
    public bool catalyzed;
    public bool Live;
    public bool Boosted(DotType type);
    public int MaxStacks;
}
public sealed class DotHost : MonoBehaviour
{
    public const int MaxDepth;
    private const float HasteRate;
    public static readonly HashSet<DotHost> Active;
    public static event Action<DotHost, DotType, DotType> Woke;
    public static event Action<DotHost, DotType, float, bool> Ticked;
    public static event Action<DotHost, DotReaction> Reacted;
    public static event Action<DotHost, DotReaction> Backfired;
    private static int effectScope;
    public static bool InEffect;
    private readonly List<DotInstance> chain;
    private readonly Dictionary<DotReactionType, float> reactionReady;
    private readonly Dictionary<DotReactionType, float> backfireReady;
    private float wardUntil, enrageUntil, regenUntil, immuneUntil;
    private IDamageable target;
    private Enemy enemy;
    private EnemyStateManager mover;
    private PlayerController playerMover;
    private Rigidbody body;
    private Collider hull;
    private float frozenUntil, shatter;
    private int frostCount;
    private bool deathHandled;
    private ParticleSystem aura;
    public IReadOnlyList<DotInstance> Chain;
    public IDamageable Target;
    public bool Dead;
    public Vector3 Center;
    public Vector3 Head;
    public bool Frozen;
    public bool Iced;
    public float Shatter;
    public bool Necrosis { /* removed */ }
    public string FlashText { /* removed */ }
    public float FlashUntil { /* removed */ }
    public DotReaction LastReaction { /* removed */ }
    public float ReactionUntil { /* removed */ }
    public float DamageTakenMultiplier { /* removed */ }
    public float SpeedMultiplier;
    private float hinderUntil, hinderFactor;
    public void Hinder(float factor, float seconds) { /* removed */ }
    public bool Warded;
    public bool Enraged;
    public bool Regenerating;
    public bool Immune;
    public float OutgoingMultiplier;
    public bool HasStatus;
    public void Immunize(float seconds);
    public static DotHost Of(IDamageable target);
    public static DotHost Ensure(IDamageable target) { /* removed */ }
    private void Awake() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    public bool Has(DotType type);
    public DotInstance Find(DotType type) { /* removed */ }
    public void Apply(DotType type, float hitDamage, Transform source) { /* removed */ }
    private DotInstance LastLive() { /* removed */ }
    public void Clear() { /* removed */ }
    public void Freeze(float seconds);
    public void Ice(float seconds, float multiplier) { /* removed */ }
    public float Incoming(float damage) { /* removed */ }
    public void AfterHit() { /* removed */ }
    private void Update() { /* removed */ }
    private void FixedUpdate() { /* removed */ }
    private void EndLinks() { /* removed */ }
    private void OnDeath() { /* removed */ }
    private void Refresh(DotInstance instance) { /* removed */ }
    private void FrostHit() { /* removed */ }
    private void Tick(int index, int depth, bool bonus, bool allowWake { /* removed */ }
    private float BaseTickDamage(DotInstance instance) { /* removed */ }
    private float DoomDamage(DotInstance doom, float multiplier) { /* removed */ }
    private void Deal(DotInstance instance, float damage) { /* removed */ }
    private void Wake(int index, DotType from, int fromIndex, int depth) { /* removed */ }
    private void React(DotReaction reaction, DotInstance waker, DotInstance woken) { /* removed */ }
    private void Backfire(DotReaction reaction, DotInstance first, DotInstance second) { /* removed */ }
    private void ShowReactionText(string text, Color color) { /* removed */ }
    public string ReactionText { /* removed */ }
    private int NextLive(int after, int skip { /* removed */ }
    private int LiveCount() { /* removed */ }
    private bool IsMoving();
    private static Vector3 Body(Component other);
    private static void Hit(IDamageable victim, float damage, Color? tint { /* removed */ }
    private static void Heal(Transform source, float amount) { /* removed */ }
    private List<Enemy> Around(Vector3 center, float radius, bool includeSelf) { /* removed */ }
    private List<Enemy> ByDistance(List<Enemy> list) { /* removed */ }
    private Enemy Nearest(float radius, DotType? without) { /* removed */ }
    private void Explode(float damage, float radius, Color color, bool includeSelf) { /* removed */ }
    private static void Blast(Vector3 at, float radius, Color color) { /* removed */ }
    private void Pull(Vector3 center, float radius, float strength, Color color) { /* removed */ }
    private void Knock(Vector3 center, float radius, float strength) { /* removed */ }
    private void SpawnPuddle(Color color) { /* removed */ }
    private void EmitAura() { /* removed */ }
    private void EmitBurst(DotDef def, int count) { /* removed */ }
    public string Describe() { /* removed */ }
}
