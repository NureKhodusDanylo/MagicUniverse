// Intentionally broken: the implementation was removed.
public static class MeleeProjectileInventory
{
    private const string PrefsKey;
    private static List<MeleeProjectileItem> items;
    private sealed class Save
    {
        public List<MeleeProjectileItem> items;
    }
    public static event Action Changed;
    private static void Ensure() { /* removed */ }
    public static void ResetRun() { /* removed */ }
    public static List<MeleeProjectileItem> Sorted() { /* removed */ }
    public static int Total { /* removed */ }
    public static int DistinctKinds { /* removed */ }
    public static int CountOf(string baseId) { /* removed */ }
    public static void Add(MeleeProjectileItem item) { /* removed */ }
    public static MeleeProjectileItem Take(MeleeProjectileItem item) { /* removed */ }
    public static void Return(IEnumerable<MeleeProjectileItem> returned) { /* removed */ }
    public static void Clear() { /* removed */ }
    public static MeleeProjectileDef RollKind(float luck { /* removed */ }
    public static MeleeProjectileItem RollDrop(float luck;
    public static MeleeProjectileItem RollDrop(float luck, IReadOnlyList<string> favoured) { /* removed */ }
    private static bool Drops(MeleeProjectileDef def);
    private static float Weight(MeleeProjectileDef def, float luck) { /* removed */ }
    public static void GrantAll(int perKind) { /* removed */ }
    private static void Persist() { /* removed */ }
}
