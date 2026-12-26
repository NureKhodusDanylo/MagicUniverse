// Intentionally broken: the implementation was removed.
public sealed class CraftingService : MonoBehaviour
{
    public static CraftingService Instance { /* removed */ }
    private InventoryManager inventory;
    private MagicFormUnlockRegistry formUnlocks;
    private bool transactionInProgress;
    public event Action<CraftBookEntry, CraftingResult> CraftCompleted;
    public event Action<CraftBookEntry, CraftingResult> CraftFailed;
    public ICraftingInventory Inventory;
    private void Awake() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    public CraftingResult TryCraft(CraftBookEntry recipe, int playerLevel) { /* removed */ }
    public CraftingResult Evaluate(CraftBookEntry recipe, int playerLevel);
    public int GetShardCount(ShardType type);
    public bool TryConsumeShard(ShardType type, int amount;
    public static CraftingResult Evaluate(CraftBookEntry recipe, int playerLevel, ICraftingInventory inventory, IMagicFormUnlockStore unlocks) { /* removed */ }
    public static CraftingResult Execute(CraftBookEntry recipe, int playerLevel, ICraftingInventory inventory, IMagicFormUnlockStore unlocks) { /* removed */ }
    public static Dictionary<string, int> AggregateIngredients(CraftBookEntry recipe) { /* removed */ }
    public bool IsIngredientOwned(CraftItem ingredient) { /* removed */ }
    public int GetIngredientOwnedCount(CraftItem ingredient) { /* removed */ }
    public static bool IsFormRequirement(string itemId) { /* removed */ }
    public static string CanonicalFormId(string itemId) { /* removed */ }
    private static void Publish(Action<CraftBookEntry, CraftingResult> handlers, CraftBookEntry recipe, CraftingResult result) { /* removed */ }
    private static void Restore(ICraftingInventory inventory, Dictionary<string, int> items) { /* removed */ }
    private InventoryManager ResolveInventory() { /* removed */ }
    private MagicFormUnlockRegistry ResolveUnlocks() { /* removed */ }
    public static CraftingService EnsureInstance() { /* removed */ }
}
