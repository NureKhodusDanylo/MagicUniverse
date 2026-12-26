// Intentionally broken: the implementation was removed.
public static class WandCells
{
    public const int Max;
    private const string PrefsKey;
    private static bool loaded;
    private static int count;
    private static readonly int[] shards;
    private static long claimed;
    public static event Action Changed;
    public static int Count { /* removed */ }
    public static int Shards(int loop) { /* removed */ }
    public static int ShardsForNext;
    public static bool CanCraft;
    public static bool Claimed(int location) { /* removed */ }
    public static int AddShard(int loop, int location) { /* removed */ }
    public static bool Craft() { /* removed */ }
    public static bool GrantCell() { /* removed */ }
    public static void ResetRun() { /* removed */ }
    private static void Load() { /* removed */ }
    private static void Save() { /* removed */ }
}
