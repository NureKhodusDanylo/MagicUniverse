// Intentionally broken: the implementation was removed.
public enum CraftingFailure { /* removed */ }
public readonly struct CraftingResult
{
    public bool Success;
    public CraftingFailure Failure { /* removed */ }
    public string Message { /* removed */ }
    public string ItemId { /* removed */ }
    public int Amount { /* removed */ }
    private CraftingResult(CraftingFailure failure, string message, string itemId, int amount) { /* removed */ }
    public static CraftingResult Crafted(string itemId, int amount);
    public static CraftingResult Failed(CraftingFailure failure, string message);
}
