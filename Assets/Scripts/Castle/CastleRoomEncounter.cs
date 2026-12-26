// Intentionally broken: the implementation was removed.
public sealed class CastleRoomEncounter : MonoBehaviour
{
    private static readonly HashSet<string> cleared;
    private readonly List<Enemy> enemies;
    private CastleRoomGenerator generator;
    private CastleLayout.Room room;
    private Transform layout;
    private int tier, index;
    private string key;
    private bool started;
    private EnemyFormationSettings formation;
    private CastleRoomRule rule;
    public CastleRoomGenerator Generator;
    public CastleLayout.Room Room;
    public bool IsCleared { /* removed */ }
    public bool IsLocked;
    public IReadOnlyList<Enemy> Enemies;
    public int Count;
    public float Health;
    public float Damage;
    private static void ResetSession();
    public static void ResetRun();
    public static void ForgetCastle(int seed) { /* removed */ }
    public void Configure(CastleRoomGenerator source,CastleLayout.Room plan,int roomIndex) { /* removed */ }
    public Vector3 World(Vector3 roomLocal);
    public Vector3 Local(Vector3 world);
    public bool Contains(Vector3 world,float margin { /* removed */ }
    private void Update() { /* removed */ }
    private void Begin() { /* removed */ }
    private void Complete() { /* removed */ }
    static FormationEnemySpawner spawner;
    static FormationEnemySpawner Spawner;
    public int Biome;
    public static int CastleTier;
    public int Level;
    public int Kills { /* removed */ }
    public int Alive { /* removed */ }
    public SquadComposition PickSquad(System.Random rng,int biome { /* removed */ }
    public int SpawnSquad(SquadComposition plan,int wave,bool elite,float healthScale { /* removed */ }
    public Enemy SpawnChampion(float healthScale,float size) { /* removed */ }
    public bool AllEnemiesDead { /* removed */ }
    public Enemy Spawn(Vector3 local,float healthScale { /* removed */ }
    public void SpawnRing(int count,float healthScale { /* removed */ }
    public void Hurt(float amount) { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
public abstract class CastleRoomRule
{
    public static CastleRoomRule Create(CastleLayout.Room room) { /* removed */ }
    public abstract void Begin(CastleRoomEncounter e);
    public abstract bool Tick(CastleRoomEncounter e);
    public virtual void End(CastleRoomEncounter e) { /* removed */ }
    protected static Transform Props(CastleRoomEncounter e) { /* removed */ }
}
sealed class ArenaRule : CastleRoomRule
{
    int wave, waves;
    float nextWaveAt;
    System.Random rng;
    SquadComposition last;
    public override void Begin(CastleRoomEncounter e) { /* removed */ }
    bool EliteWave(CastleRoomEncounter e);
    void Spawn(CastleRoomEncounter e) { /* removed */ }
    public override bool Tick(CastleRoomEncounter e) { /* removed */ }
}
sealed class MinibossRule : CastleRoomRule
{
    Enemy elite;
    float nextCall;
    int calls;
    public override void Begin(CastleRoomEncounter e) { /* removed */ }
    public override bool Tick(CastleRoomEncounter e) { /* removed */ }
}
sealed class BossRule : CastleRoomRule
{
    CastleBossArena arena;
    public override void Begin(CastleRoomEncounter e) { /* removed */ }
    public override bool Tick(CastleRoomEncounter e);
}
