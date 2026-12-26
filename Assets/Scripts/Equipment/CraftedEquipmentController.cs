// Intentionally broken: the implementation was removed.
public sealed class CraftedEquipmentController : MonoBehaviour
{
    private KeyCode cycleStaffKey;
    private KeyCode enchantStaffKey;
    private int enchantHits;
    private InventoryManager inventory;
    private CraftingService crafting;
    private StaffCatalog staffCatalog;
    private StaffCombatController staffCombat;
    private AmuletLoadout amulets;
    private ShardType? favourite;
    public static CraftedEquipmentController Active { /* removed */ }
    public event Action EquipmentChanged;
    public event Action<string> Feedback;
    private void Awake() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void Update() { /* removed */ }
    public bool Owns(string itemId);
    public bool TryEquipStaff(string itemId) { /* removed */ }
    public bool TryEquipAmulet(string itemId) { /* removed */ }
    public bool TryUnequipAmulet(string itemId) { /* removed */ }
    public bool Enchant(ShardType type) { /* removed */ }
    public bool EnchantWithNextShard() { /* removed */ }
    public bool CycleOwnedStaff() { /* removed */ }
    private void HandleCrafted(CraftBookEntry recipe, CraftingResult result) { /* removed */ }
    private void HandleEnemyDefeated(Enemy enemy) { /* removed */ }
}
public static class CraftedEquipmentBootstrap
{
    private static void Install() { /* removed */ }
    private static void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode);
    private static void Attach() { /* removed */ }
}
