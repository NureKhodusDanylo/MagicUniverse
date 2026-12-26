// Intentionally broken: the implementation was removed.
public sealed class StaffRuntime
{
    public StaffDefinition Definition { /* removed */ }
    public ShardType? Enchantment { /* removed */ }
    public int EnchantmentHitsRemaining { /* removed */ }
    public bool IsEnchanted;
    public StaffRuntime(StaffDefinition definition) { /* removed */ }
    public void Equip(StaffDefinition definition) { /* removed */ }
    public bool Enchant(ShardType shardType, int successfulHits) { /* removed */ }
    public bool ConsumeHitCharge() { /* removed */ }
    public void ClearEnchantment() { /* removed */ }
}
