// Intentionally broken: the implementation was removed.
public sealed class MeleeSpellDevPolygon : MonoBehaviour
{
    private const float Width;
    private static MeleeSpellDevPolygon instance;
    public static bool IsOpen;
    private RectTransform root, list, editor;
    private TMP_Text details, balance, status, lockNote;
    private TMP_InputField nameField;
    private MeleeProjectileDef current;
    private readonly List<Action> refreshers;
    private readonly List<Selectable> editable;
    private static readonly string[] SlotNames { /* removed */ }
    public static void Toggle() { /* removed */ }
    public static void Open() { /* removed */ }
    public static void CloseIfOpen() { /* removed */ }
    private void Show() { /* removed */ }
    public void Close() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private void Build() { /* removed */ }
    private void BuildEditor() { /* removed */ }
    private static T Next<T>(T value) where T : Enum { /* removed */ }
    private int SlotCode(int slot);
    private void CycleSlot(int slot) { /* removed */ }
    private void RebuildList() { /* removed */ }
    private void RefreshEditor() { /* removed */ }
    private void RefreshInfo() { /* removed */ }
    private void Changed(bool structural) { /* removed */ }
    private void Status(string message);
    private void Duplicate() { /* removed */ }
    private void DeleteCurrent() { /* removed */ }
    private void Rebalance() { /* removed */ }
    private void TestFire();
    private void TestFire(bool withChildren) { /* removed */ }
    private IEnumerator FireSoon(MeleeSpellCaster caster, MeleeSpellTree tree) { /* removed */ }
    private void ShowGallery() { /* removed */ }
    private void SpawnChest() { /* removed */ }
}
