// Intentionally broken: the implementation was removed.
public sealed class AmuletLoadout : MonoBehaviour
{
    private int maxSlots;
    private List<AmuletDefinition> equipped;
    private List<AmuletDefinition> catalog;
    private readonly Dictionary<string, float> cooldowns;
    private readonly Dictionary<AmuletDamageChannel, float> queuedBonusDamage;
    private Player player;
    private PlayerController playerController;
    private bool subscribed;
    private float barrier;
    private float hasteBonus;
    private float hasteUntil;
    private Coroutine hasteRoutine;
    public static AmuletLoadout Active { /* removed */ }
    public int MaxSlots;
    public int EquippedCount;
    public float Barrier;
    public IReadOnlyList<AmuletDefinition> Equipped;
    public IReadOnlyList<AmuletDefinition> Catalog;
    public event Action LoadoutChanged;
    public event Action<AmuletDefinition, AmuletTriggeredEffect> EffectTriggered;
    public event Action<float> ResourceRestoreRequested;
    public event Action<float> CooldownRefundRequested;
    private void Awake() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void Subscribe() { /* removed */ }
    private void Unsubscribe() { /* removed */ }
    public bool Equip(AmuletDefinition definition) { /* removed */ }
    public bool EquipById(string itemId) { /* removed */ }
    public bool Unequip(AmuletDefinition definition) { /* removed */ }
    public bool UnequipById(string itemId) { /* removed */ }
    public bool IsEquipped(string itemId) { /* removed */ }
    public AmuletDefinition FindDefinition(string itemId) { /* removed */ }
    public void RegisterDefinition(AmuletDefinition definition) { /* removed */ }
    public float ModifyDamage(float baseDamage, AmuletDamageChannel channel) { /* removed */ }
    public float FormCastSpeedMultiplier { /* removed */ }
    public float Sum(System.Func<AmuletDefinition, float> pick) { /* removed */ }
    public bool HasFlowerSense;
    public bool HasEnhancedDash;
    public float ModifyCooldown(float baseCooldown) { /* removed */ }
    public float ModifyResourceCost(float baseCost) { /* removed */ }
    public void NotifySpellCast();
    public void NotifyMeleeHit();
    public void NotifyEnemyDefeated();
    public float ConsumeTriggeredBonusDamage(AmuletDamageChannel channel) { /* removed */ }
    private float ModifyIncomingDamage(float damage) { /* removed */ }
    private void HandleDamageTaken(float damage) { /* removed */ }
    private void Trigger(AmuletTrigger trigger) { /* removed */ }
    private void TriggerForDefinition(AmuletDefinition definition, AmuletTrigger trigger) { /* removed */ }
    private void ApplyEffect(AmuletDefinition definition, AmuletTriggeredEffect effect) { /* removed */ }
    private void ApplyHaste(float amount, float duration) { /* removed */ }
    private IEnumerator HasteRoutine() { /* removed */ }
    private void Recalculate() { /* removed */ }
    private void ApplyMoveSpeed() { /* removed */ }
    private float GetCooldownReduction() { /* removed */ }
    private float GetResourceCostReduction() { /* removed */ }
    private float GetHighestLowHealthThreshold() { /* removed */ }
    private void LoadCatalogIfNeeded() { /* removed */ }
    private void SanitizeEquipped() { /* removed */ }
    private static bool IdEquals(string left, string right) { /* removed */ }
}
public static class AmuletLoadoutBootstrap
{
    private static void Install() { /* removed */ }
    private static void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode);
    private static void AttachToPlayers() { /* removed */ }
}
