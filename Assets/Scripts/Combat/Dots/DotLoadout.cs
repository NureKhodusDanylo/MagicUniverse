// Intentionally broken: the implementation was removed.
public static class DotLoadout
{
    private const string PrefsKey;
    public const string StaffKey;
    public const int MaxPerSpell;
    private sealed class Entry
    {
        public string spell;
        public List<DotType> dots;
    }
    private sealed class Store
    {
        public List<Entry> entries;
    }
    private static Dictionary<string, List<DotType>> map;
    private static readonly List<DotType> None;
    public static event Action Changed;
    public static void ResetRun() { /* removed */ }
    public static string MeleeKey(string projectileId);
    public static string FormKey(ShardType form);
    public static DotType? Innate(string spell) { /* removed */ }
    public static DotType? Effective(string spell) { /* removed */ }
    public static IReadOnlyList<DotType> Get(string spell) { /* removed */ }
    public static void Add(string spell, DotType dot) { /* removed */ }
    public static void RemoveAt(string spell, int index) { /* removed */ }
    public static void Move(string spell, int index, int delta) { /* removed */ }
    public static void Clear(string spell) { /* removed */ }
    public static void ClearAll() { /* removed */ }
    public const float MeleeShare;
    public static void OnSpellHit(string spell, IDamageable target, float hitDamage, Transform source) { /* removed */ }
    public static void OnMeleeHit(string spell, IDamageable target, float hitDamage, Transform source);
    private static void Ensure() { /* removed */ }
    private static void Save() { /* removed */ }
}
