// Intentionally broken: the implementation was removed.
public enum BodyClass { /* removed */ }
public sealed class EnemyDefense : MonoBehaviour
{
    public const float ArmorFloor;
    public const float ArmorPerLevel;
    public const float ReferenceHit;
    public const float ShieldRegenDelay;
    public static readonly float[] ClassArmor { /* removed */ }
    public static readonly float[] ClassMass { /* removed */ }
    public static readonly float[] ClassPercentShare { /* removed */ }
    public const float BossPercentShare;
    public static readonly string[] ClassNames { /* removed */ }
    public BodyClass bodyClass;
    public float armor;
    public float shieldCharges;
    public bool manual;
    public string archetypeId;
    private Enemy enemy;
    private bool boss, bossChecked;
    private float shield, lastHitAt, nextCharge;
    public float Armor { /* removed */ }
    public float Shield;
    public float ShieldMax;
    public float Mass;
    public bool IsBoss;
    public bool Massive;
    public float PercentShare;
    public static EnemyDefense Of(IDamageable target);
    public static float PowerScale { /* removed */ }
    public void Configure(Enemy owner) { /* removed */ }
    public float Absorb(float damage, float armorPierce, float shieldMultiplier, bool secondary, out bool blocked) { /* removed */ }
    private void Update() { /* removed */ }
    private static string PrefabName(string objectName) { /* removed */ }
    public struct Preset
    {
        public BodyClass bodyClass;
        public float armor, shieldCharges;
    }
    private static Preset P(BodyClass c, float armor { /* removed */ }
    public static readonly Dictionary<string, Preset> Defaults { /* removed */ }
}
