// Intentionally broken: the implementation was removed.
public sealed class EquipmentInventoryPanel : MonoBehaviour
{
    private InventoryUIController inventoryUI;
    private CraftedEquipmentController equipment;
    private InventoryManager inventory;
    private StaffCombatController combat;
    private AmuletLoadout amulets;
    private RectTransform root;
    private RectTransform cards;
    private TMP_Text details;
    private TMP_Text enchantStatus;
    private TMP_FontAsset font;
    private readonly Dictionary<GameObject, bool> hidden;
    private readonly List<UnityEngine.UI.Button> enchantButtons;
    private bool visible;
    private bool dirty;
    private static void RegisterSceneBinding() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Bootstrap() { /* removed */ }
    private void Update() { /* removed */ }
    private bool TryBuild() { /* removed */ }
    private void BindEquipment() { /* removed */ }
    private void SetVisible(bool value) { /* removed */ }
    private void RebuildCards() { /* removed */ }
    private void Showcase(StaffDefinition staff) { /* removed */ }
    private void StaffCard(StaffDefinition staff, bool equipped, float x, float y) { /* removed */ }
    private void BootsCard() { /* removed */ }
    private UnityEngine.UI.RawImage bootsImage;
    private RectTransform bootsButton;
    private int bootsShown;
    private void MakeBoots() { /* removed */ }
    private void TurnBoots() { /* removed */ }
    private static void StaffImage(Transform parent, StaffDefinition staff, bool live, float x, float y, float width, float height) { /* removed */ }
    private string StaffStats(StaffDefinition staff) { /* removed */ }
    private void Card(string id, string title, string description, bool amulet, Sprite icon, bool selected, float x, float y, float width, float height, bool showName { /* removed */ }
    public void ActivateItem(string id, bool amulet) { /* removed */ }
    private void Enchant(ShardType type) { /* removed */ }
    private void RefreshEnchant() { /* removed */ }
    public void ShowDetails(string title, string description) { /* removed */ }
    public void HideDetails() { /* removed */ }
    private void MarkDirty();
    private void OnStaffEquipped(StaffDefinition _);
    private void OnInventoryChanged(string _, int count);
    public static RectTransform Rect(string name, Transform parent, float x, float y, float width, float height) { /* removed */ }
    public TMP_Text Label(string name, Transform parent, string value, float x, float y, float width, float height, float size, Color color) { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
