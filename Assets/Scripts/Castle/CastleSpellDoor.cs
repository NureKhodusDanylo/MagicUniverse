// Intentionally broken: the implementation was removed.
public interface ICastleSpellReceiver
{
    bool ReceiveSpell(ShardType form, Transform owner);
}
public class CastleSpellDoor : MonoBehaviour, ICastleSpellReceiver
{
    private ShardType requiredForm;
    private Transform leftLeaf, rightLeaf;
    private BoxCollider barrier;
    private TextMesh[] labels;
    private int castleSeed, doorIndex;
    public ShardType RequiredForm;
    public bool IsOpen { /* removed */ }
    public bool IsOpening { /* removed */ }
    public Collider Barrier;
    private static readonly HashSet<string> opened;
    private string Key;
    private static void ResetSession();
    public static void ResetRun();
    public void Configure(int seed,int index,ShardType form,Transform left,Transform right,BoxCollider collider,TextMesh[] text) { /* removed */ }
    public bool ReceiveSpell(ShardType form,Transform owner) { /* removed */ }
    private IEnumerator Open() { /* removed */ }
    private void CompleteOpening() { /* removed */ }
    private void SetLabel(string text) { /* removed */ }
    public static string FormName(ShardType form);
}
