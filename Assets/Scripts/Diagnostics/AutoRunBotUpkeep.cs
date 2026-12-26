// Intentionally broken: the implementation was removed.
public sealed class AutoRunBotUpkeep
{
    private readonly StaffCombatController combat;
    private readonly MeleeSpellCaster caster;
    private CraftedEquipmentController equipment;
    private AmuletLoadout amulets;
    private AmuletDefinition[] amuletCatalog;
    private float nextStaff, nextAmulets, nextMap, nextEnchant, nextBoots;
    public AutoRunBotUpkeep(StaffCombatController combat, MeleeSpellCaster caster) { /* removed */ }
    public void Calm() { /* removed */ }
    public bool makesBoots;
    public bool Saves(ShardType type) { /* removed */ }
    private void MakeBoots() { /* removed */ }
    public void Fight() { /* removed */ }
    private void EquipBestStaff() { /* removed */ }
    private void EquipAmulets() { /* removed */ }
    private void RebuildSpellMap() { /* removed */ }
    private static float Score(MeleeProjectileItem item) { /* removed */ }
    public bool ForgeDot(AnvilGlade at) { /* removed */ }
    public bool WantsForge() { /* removed */ }
}
