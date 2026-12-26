// Intentionally broken: the implementation was removed.
public static class StaffCatalogInstaller
{
    private const string Root;
    private const string StaffRoot;
    private const string CatalogPath;
    private sealed class Preset
    {
        public string file;
        public string id;
        public string name;
        public string description;
        public float melee;
        public float globalSpell;
        public float castSpeed;
        public ShardType affinity;
        public float affinityDamage;
        public float affinityPower;
        public float affinityDuration;
        public StaffCombatEffect effect;
        public float effectPower;
        public float effectDuration;
        public float comboStyle;
    }
    public static void Install() { /* removed */ }
    public static void Validate() { /* removed */ }
    private static StaffDefinition CreateOrUpdate(Preset preset) { /* removed */ }
    private static StaffFormModifier[] BuildModifiers(Preset preset) { /* removed */ }
    public static void ApplyCounters(StaffDefinition staff, string file) { /* removed */ }
    private static StaffMeleeComboStep[] BuildCombo(float style) { /* removed */ }
    private static Preset[] CreatePresets() { /* removed */ }
    private static Preset New(string file, string id, string name, string description, float melee, float globalSpell, float castSpeed, ShardType affinity, float affinityDamage, float affinityPower, float affinityDuration, StaffCombatEffect effect, float effectPower, float effectDuration, float comboStyle) { /* removed */ }
    private static void EnsureFolder(string parent, string child) { /* removed */ }
}
