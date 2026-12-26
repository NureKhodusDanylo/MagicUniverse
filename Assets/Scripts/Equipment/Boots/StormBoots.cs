// Intentionally broken: the implementation was removed.
public static class StormBoots
{
    public const int MaxTier;
    public struct Cost
    {
        public ShardType type;
        public int amount;
    }
    private static readonly int[] Own { /* removed */ }
    private static readonly string[] Names { /* removed */ }
    private static readonly HashSet<int> broken;
    private static readonly Dictionary<int, List<Cost>> costs;
    private static InventoryManager bag;
    private static int owned;
    public static event Action<int> Crafted;
    public static int Tier { /* removed */ }
    private static void ResetStatics() { /* removed */ }
    public static void ResetRun() { /* removed */ }
    private static void OnItem(string id, int count) { /* removed */ }
    public static string ItemId(int tier);
    public static string NameOf(int tier);
    public static int Required(int location);
    public static bool Fit(int location);
    public static bool Open(int location);
    public static void Break(int location) { /* removed */ }
    public static int Missing(int location);
    public static int NextTier;
    public static List<Cost> CostOf(int tier) { /* removed */ }
    private static ShardType ElementAt(int location);
    public static int BiomeOf(int location) { /* removed */ }
    public static Color ColorOf(int tier);
    public static int Have(ShardType type);
    public static float Progress { /* removed */ }
    public static bool CanCraft { /* removed */ }
    public static bool TryCraft() { /* removed */ }
}
