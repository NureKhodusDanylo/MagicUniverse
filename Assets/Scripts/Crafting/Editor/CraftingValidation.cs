// Intentionally broken: the implementation was removed.
public static class CraftingValidation
{
    public static void InstallStarterCatalog() { /* removed */ }
    public static void Validate() { /* removed */ }
    public static void ValidateCompleteGraph() { /* removed */ }
    public static void ValidateRuntimeBridge() { /* removed */ }
    private static void ValidateCompleteRecipeGraph() { /* removed */ }
    private static void ValidateEquipmentCategory(CraftBookCategory category, string prefix, HashSet<string> formIds, HashSet<string> resultIds) { /* removed */ }
    private static void ValidateRecipe(CraftBookEntry recipe, string resultPrefix, HashSet<string> resultIds) { /* removed */ }
    private static void ExecuteWithExactCosts(CraftBookEntry recipe, MemoryUnlocks unlocks) { /* removed */ }
    private static void ValidateFailureIsAtomic(CraftBookEntry recipe, HashSet<string> formIds) { /* removed */ }
    private static MemoryUnlocks CreateUnlockedForms(IEnumerable<string> ids) { /* removed */ }
    private static void ValidateDuplicateCosts() { /* removed */ }
    private static void ValidateAtomicNotifications(InventoryManager inventory) { /* removed */ }
    private static T FindCategory<T>(IReadOnlyList<CraftBookCategory> categories) where T : CraftBookCategory { /* removed */ }
    private static int CountRecipes<T>(IReadOnlyList<CraftBookCategory> categories) where T : CraftBookCategory { /* removed */ }
    private static void DestroyGenerated(IReadOnlyList<CraftBookCategory> categories) { /* removed */ }
    private static void Require(bool condition, string message) { /* removed */ }
    private static T LoadOrCreate<T>(string path) where T : CraftBookCategory { /* removed */ }
    private sealed class MemoryInventory : ICraftingInventory
    {
        private readonly Dictionary<string, int> items;
        public event Action<string, int> ItemCountChanged;
        public int GetItemCount(string id) { /* removed */ }
        public bool CanAdd(string id, int amount);
        public void AddItem(string id, int amount) { /* removed */ }
        public bool TryRemoveItems(IReadOnlyDictionary<string, int> requested) { /* removed */ }
    }
    private sealed class MemoryUnlocks : IMagicFormUnlockStore
    {
        private readonly HashSet<string> forms;
        public bool IsUnlocked(string id);
        public bool Unlock(string id);
    }
}
