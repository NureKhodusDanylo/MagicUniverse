// Intentionally broken: the implementation was removed.
public enum StaffCombatEffect { /* removed */ }
public struct StaffFormModifier
{
    public ShardType formType;
    public float damageMultiplier;
    public float powerMultiplier;
    public float durationMultiplier;
}
public struct StaffMeleeComboStep
{
    public float damageMultiplier;
    public float cooldown;
    public float arc;
    public float radius;
    public float reach;
}
public sealed class StaffDefinition : ScriptableObject
{
    public string itemId;
    public string displayName;
    public string shortDescription;
    public Sprite icon;
    public int level;
    public GameObject modelPrefab;
    public Vector3 gripPosition;
    public Vector3 gripEulerAngles;
    public float modelScale;
    public float baseSpellDamage;
    public float globalSpellDamageMultiplier;
    public float castSpeedMultiplier;
    public StaffFormModifier[] formModifiers;
    public float baseMeleeDamage;
    public float comboResetTime;
    public StaffMeleeComboStep[] combo;
    public StaffCombatEffect meleeEffect;
    public float effectPower;
    public float effectDuration;
    public HitTraits meleeTraits;
    public ShardType counterForm;
    public HitTraits formTraits;
    public string counterDescription;
    public StaffLevel Stats;
    public string LevelNumeral;
    public int MeleeSpellCapacity;
    public float MeleeDamage;
    public float SpellDamageMultiplier;
    public float CastSpeed;
    public float BaseMeleeCooldown;
    public StaffFormModifier GetModifier(ShardType formType) { /* removed */ }
    public StaffMeleeComboStep GetComboStep(int index) { /* removed */ }
    private void OnValidate() { /* removed */ }
    private static StaffFormModifier Sanitize(StaffFormModifier value) { /* removed */ }
}
