// Intentionally broken: the implementation was removed.
public sealed class MeleeProjectileItem
{
    public const int MaxSlots;
    public static readonly float[] LevelBudget { /* removed */ }
    public static readonly string[] LevelNames { /* removed */ }
    public static readonly Color[] LevelColors { /* removed */ }
    private static readonly float[] LevelWeight { /* removed */ }
    public string uid;
    public string baseId;
    public int level;
    public MeleeSpellActivation[] slots;
    public float cooldownRoll;
    public float speedRoll;
    private MeleeProjectileDef resolved;
    public MeleeProjectileDef Base;
    public bool Valid;
    public string Title;
    public MeleeProjectileDef Def { /* removed */ }
    public void Invalidate();
    private MeleeProjectileDef Resolve() { /* removed */ }
    private static string NewUid();
    public static MeleeProjectileItem Basic(MeleeProjectileDef def) { /* removed */ }
    public static MeleeProjectileItem Roll(MeleeProjectileDef def, float luck { /* removed */ }
    private static int RollLevel(float luck) { /* removed */ }
    public static string Deviation(float roll) { /* removed */ }
}
