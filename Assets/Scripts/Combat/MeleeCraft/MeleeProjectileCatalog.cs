// Intentionally broken: the implementation was removed.
public enum MeleeShape { /* removed */ }
public enum MeleeMotion { /* removed */ }
public enum MeleeTier { /* removed */ }
public enum MeleeTrail { /* removed */ }
public sealed class MeleeProjectileDef
{
    public string id, name, description;
    public MeleeTier tier;
    public MeleeShape shape;
    public float hue, hue2;
    public MeleeMotion motion;
    public float motionAmp;
    public float cooldown;
    public float speed, range;
    public float gravity, homing, growth;
    public bool pierce;
    public float tick;
    public const float SizeScale;
    public float WorldSize;
    public MeleeSpellActivation[] slots;
    public float spin, pulse, flicker;
    public int satellites;
    public bool sparks;
    public MeleeTrail trail;
    public MeleeBoon boon;
    public float boonPower, boonDuration;
    public float armorPierce, percentHp, ramp, rampMax, execute;
    public bool custom;
    public float damage;
    public Color Color;
    public Color Color2;
    public bool Static;
    public HitTraits Traits { /* removed */ }
    public MeleeProjectileDef Clone() { /* removed */ }
}
public static class MeleeProjectileCatalog
{
    private const MeleeSpellActivation C;
    private const MeleeSpellActivation H;
    private const MeleeSpellActivation E;
    public static readonly float[] TierBudget { /* removed */ }
    public static readonly string[] TierNames { /* removed */ }
    public static readonly string[] ShapeNames { /* removed */ }
    public static readonly string[] MotionNames { /* removed */ }
    public static readonly float[] TierDropWeight { /* removed */ }
    public static readonly Color[] TierColors { /* removed */ }
    public const float ReferenceCooldown;
    public const float SlotValue;
    public static readonly float[] BoonShare { /* removed */ }
    private const string CustomPrefsKey;
    private static List<MeleeProjectileDef> all, customs, everything;
    private static Dictionary<string, MeleeProjectileDef> byId;
    private sealed class CustomSave
    {
        public List<MeleeProjectileDef> items;
    }
    public static IReadOnlyList<MeleeProjectileDef> All { /* removed */ }
    public static IReadOnlyList<MeleeProjectileDef> Catalogue { /* removed */ }
    public static IReadOnlyList<MeleeProjectileDef> Customs { /* removed */ }
    public const string Starter;
    public static MeleeProjectileDef Get(string id) { /* removed */ }
    private static void Ensure() { /* removed */ }
    private static void Reindex() { /* removed */ }
    public static MeleeProjectileDef CreateCustom(MeleeProjectileDef source) { /* removed */ }
    public static void DeleteCustom(MeleeProjectileDef def) { /* removed */ }
    public static void SaveCustoms() { /* removed */ }
    public static float Hits(MeleeProjectileDef d);
    public static float Area(MeleeProjectileDef d);
    public static float Reach(MeleeProjectileDef d) { /* removed */ }
    public static float Utility(MeleeProjectileDef d);
    public static float HitFactor(MeleeProjectileDef d);
    public static float TargetHits(MeleeProjectileDef d) { /* removed */ }
    public static float Effectiveness(MeleeProjectileDef d);
    public const float MeleeShare;
    public static float Value(MeleeProjectileDef d, float levelBudget;
    public static void Balance(MeleeProjectileDef d, float levelBudget { /* removed */ }
    public static float Index(MeleeProjectileDef d);
    public static string SlotCode(MeleeProjectileDef d) { /* removed */ }
    public static string ToCsv() { /* removed */ }
    private static MeleeSpellActivation[] S(params MeleeSpellActivation[] slots);
    private static List<MeleeProjectileDef> Build() { /* removed */ }
}
