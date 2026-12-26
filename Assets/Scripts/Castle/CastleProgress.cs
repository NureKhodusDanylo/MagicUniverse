// Intentionally broken: the implementation was removed.
public static class CastleProgress
{
    public const int BiomeCount;
    public const string FinalCastleId;
    const string Key;
    class Data
    {
        public bool[] shards;
        public List<string> defeated;
        public List<string> portalFrom;
        public List<string> portalTo;
        public List<string> attemptIds;
        public List<int> attempts;
        public List<string> treasures;
        public int heat;
    }
    static Data data;
    public static event Action Changed;
    static Data D { /* removed */ }
    static void ResetStatics() { /* removed */ }
    static void Load() { /* removed */ }
    static void Save() { /* removed */ }
    public static int Heat;
    public static bool HasShard(int biome);
    public static int ShardCount { /* removed */ }
    public static bool GreatPortalOpen;
    public static IReadOnlyList<string> Treasures;
    public static bool IsDefeated(string castleId);
    public static int Attempt(string castleId) { /* removed */ }
    public static int CurrentSeed(string castleId);
    public static void RegisterAttemptFailed(string castleId) { /* removed */ }
    public static void RegisterVictory(string castleId,int biome,string portalTarget) { /* removed */ }
    public static void SetPortalTarget(string castleId,string target) { /* removed */ }
    public static string PortalTarget(string castleId) { /* removed */ }
    public static void AddTreasure(string id) { /* removed */ }
    public static void StartNewCycle() { /* removed */ }
    public static float HealthMultiplier;
    public static float DamageMultiplier;
}
