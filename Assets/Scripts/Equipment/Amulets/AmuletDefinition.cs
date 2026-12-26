// Intentionally broken: the implementation was removed.
public enum AmuletRarity { /* removed */ }
public enum AmuletDamageChannel { /* removed */ }
public enum AmuletTrigger { /* removed */ }
public enum AmuletEffectType { /* removed */ }
public sealed class AmuletModifiers
{
    public float maxHealthBonus;
    public float damageReduction;
    public float formDamageBonus;
    public float staffSpellDamageBonus;
    public float staffMeleeDamageBonus;
    public float moveSpeedBonus;
    public float cooldownReduction;
    public float resourceCostReduction;
    public float formCastSpeedBonus;
    public bool flowerSense;
    public bool enhancedDash;
    public float flatArmor;
    public float rampBonus;
    public float massiveDamageBonus;
    public float meleeArmorPierce;
}
public sealed class AmuletTriggeredEffect
{
    public AmuletTrigger trigger;
    public AmuletEffectType effectType;
    public float amount;
    public float duration;
    public float cooldown;
    public float chance;
    public float healthThreshold;
    public AmuletDamageChannel damageChannel;
}
public sealed class AmuletShardCost
{
    public ShardType shardType;
    public int amount;
}
public sealed class AmuletDefinition : ScriptableObject
{
    private string itemId;
    private string displayName;
    private string description;
    private AmuletRarity rarity;
    private Sprite icon;
    private AmuletShardCost[] shardCost;
    private string[] requiredFormIds;
    private AmuletModifiers modifiers;
    private AmuletTriggeredEffect[] effects;
    public string ItemId;
    public string DisplayName;
    public string Description;
    public AmuletRarity Rarity;
    public Sprite Icon;
    public AmuletShardCost[] ShardCost;
    public string[] RequiredFormIds;
    public AmuletModifiers Modifiers;
    public AmuletTriggeredEffect[] Effects;
    public bool HasStableId;
    private void OnValidate() { /* removed */ }
}
