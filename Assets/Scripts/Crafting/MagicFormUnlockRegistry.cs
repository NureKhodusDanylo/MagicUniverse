// Intentionally broken: the implementation was removed.
public sealed class MagicFormUnlockRegistry : MonoBehaviour, IMagicFormUnlockStore
{
    public static MagicFormUnlockRegistry Instance { /* removed */ }
    private List<string> unlockedFormIds;
    private readonly HashSet<string> unlocked;
    public event Action<string> FormUnlocked;
    private void Awake() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    public bool IsUnlocked(string formId);
    public bool Unlock(string formId) { /* removed */ }
    public static MagicFormUnlockRegistry EnsureInstance() { /* removed */ }
}
