// Intentionally broken: the implementation was removed.
public interface ICraftingInventory
{
    event Action<string, int> ItemCountChanged;
    int GetItemCount(string itemId);
    bool CanAdd(string itemId, int amount);
    bool TryRemoveItems(IReadOnlyDictionary<string, int> items);
    void AddItem(string itemId, int amount);
}
public interface IMagicFormUnlockStore
{
    bool IsUnlocked(string formId);
    bool Unlock(string formId);
}
