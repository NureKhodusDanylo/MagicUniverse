// Intentionally broken: the implementation was removed.
public static class GameCraftingCatalog
{
    public static CraftBookCategory[] Populate(CraftBookCategory[] existing) { /* removed */ }
    public static List<CraftBookEntry> CreateStaffRecipes() { /* removed */ }
    public static List<CraftBookEntry> CreateAmuletRecipes() { /* removed */ }
    private static T CreateCategory<T>(string name, List<CraftBookEntry> recipes) where T : CraftBookCategory { /* removed */ }
    private static bool IsGeneratedCategory(CraftBookCategory category) { /* removed */ }
    private static CraftItem Shard(ShardType type, int amount);
    private static CraftItem Form(ShardType type);
    private static CraftItem Form(string id) { /* removed */ }
    private static ShardType StrongestAffinity(StaffDefinition staff) { /* removed */ }
    private static string ShardName(ShardType type) { /* removed */ }
}
