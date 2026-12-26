// Intentionally broken: the implementation was removed.
public sealed class ShardInventory : MonoBehaviour
{
    public static ShardInventory Instance { /* removed */ }
    private InventoryManager inventory;
    private bool initialized;
    public event Action<ShardType, int> OnChanged;
    private void Awake() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    public int Get(ShardType type);
    public void Add(ShardType type, int amount;
    public bool TryConsume(ShardType type, int amount;
    public bool Has(ShardType type, int amount;
    private InventoryManager Inventory;
    private void HandleItemChanged(string itemId, int count) { /* removed */ }
    public static ShardInventory EnsureInstance() { /* removed */ }
}
