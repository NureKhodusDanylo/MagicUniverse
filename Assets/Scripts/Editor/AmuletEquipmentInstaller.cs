// Intentionally broken: the implementation was removed.
public static class AmuletEquipmentInstaller
{
    public const string AssetFolder;
    private sealed class EffectSpec
    {
        public AmuletTrigger trigger;
        public AmuletEffectType type;
        public float amount;
        public float duration;
        public float cooldown;
        public float chance;
        public float threshold;
        public AmuletDamageChannel channel;
    }
    private sealed class Spec
    {
        public string id;
        public string title;
        public string description;
        public AmuletRarity rarity;
        public float health;
        public float defense;
        public float formDamage;
        public float spellDamage;
        public float meleeDamage;
        public float flatArmor, rampBonus, massiveDamage, meleePierce;
        public float speed;
        public float cooldown;
        public float resource;
        public float castSpeed;
        public bool flowerSense;
        public bool enhancedDash;
        public ShardType[] shards;
        public int[] amounts;
        public string[] forms;
        public EffectSpec[] effects;
    }
    public static void CreateCatalog() { /* removed */ }
    public static void ValidateSystem() { /* removed */ }
    private static void CreateOrUpdate(Spec spec) { /* removed */ }
    private static void SetFloat(SerializedObject data, string property, float value) { /* removed */ }
    private static void SetCosts(SerializedProperty array, Spec spec) { /* removed */ }
    private static void SetStrings(SerializedProperty array, string[] values) { /* removed */ }
    private static void SetEffects(SerializedProperty array, EffectSpec[] values) { /* removed */ }
    private static List<Spec> BuildSpecs() { /* removed */ }
    private static EffectSpec Fx(AmuletTrigger trigger, AmuletEffectType type, float amount, float duration, float cooldown, AmuletDamageChannel channel { /* removed */ }
    private static void EnsureFolder(string path) { /* removed */ }
    private static void Require(bool condition, string message) { /* removed */ }
}
