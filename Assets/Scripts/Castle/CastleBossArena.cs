// Intentionally broken: the implementation was removed.
public sealed class CastleBossArena : MonoBehaviour
{
    public static readonly string[] BossNames { /* removed */ }
    public bool Defeated { /* removed */ }
    CastleRoomEncounter encounter;
    CastleRoomGenerator kit;
    Enemy boss;
    int biome, mechanic;
    bool phaseTwo;
    float nextEvent, nextHit, mechanicSwitch;
    Transform hazards;
    readonly List<Renderer> lavaTiles;
    readonly HashSet<int> lava;
    readonly List<Transform> beams;
    readonly List<GameObject> cores;
    readonly List<(Transform ring,float radius,bool push,HashSet<int> done)> rings;
    readonly List<Enemy> illusions;
    Transform water;
    float pulseTimer;
    public void Begin(CastleRoomEncounter e) { /* removed */ }
    void Update() { /* removed */ }
    void StartPhaseTwo() { /* removed */ }
    void Setup() { /* removed */ }
    void Clear() { /* removed */ }
    Vector3 PlayerLocal;
    void HurtTick(float amount) { /* removed */ }
    void Move(Vector3 localDelta) { /* removed */ }
    void Ember() { /* removed */ }
    void Orrery() { /* removed */ }
    void Sun() { /* removed */ }
    void Verdant() { /* removed */ }
    IEnumerator RootStrike(Transform mark) { /* removed */ }
    public void CoreDestroyed(GameObject core) { /* removed */ }
    void Tidal() { /* removed */ }
    void Frost() { /* removed */ }
    void Rose() { /* removed */ }
    void Victory() { /* removed */ }
    void TakeShard() { /* removed */ }
    void Collapse();
    IEnumerator CollapseRoutine() { /* removed */ }
}
public sealed class CastleCore : MonoBehaviour, IDamageable, ICastleSpellReceiver
{
    public CastleBossArena arena;
    float hp;
    public float HP;
    public void TakeDamage(float damage) { /* removed */ }
    public bool ReceiveSpell(ShardType form,Transform owner) { /* removed */ }
    void Hit() { /* removed */ }
}
