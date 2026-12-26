// Intentionally broken: the implementation was removed.
public static class MageGap
{
    public const float DamagePerLevel;
    public const float RewardPerLevel;
    public const int OverFrom;
    public const float OverStep;
    public const int Pressing;
    public static int MageLevel;
    public static int Recommended(int enemyLevel) { /* removed */ }
    public static bool Disabled;
    public static int Of(int enemyLevel);
    public static int At(Vector3 point);
    public static int OfLocation(int location) { /* removed */ }
    private static readonly Vector3 Centre;
    private static float[] inner;
    private static float innerAt;
    public static float InnerRadius(int location) { /* removed */ }
    public static string Marks(int gap);
    private static float atMageUntil;
    private static int atMage;
    private static Transform atMageOf;
    public static int AtMage { /* removed */ }
    public static float DamageMultiplier(int gap);
    public static float DamageFrom(Component attacker) { /* removed */ }
    public static float RewardMultiplier(int gap) { /* removed */ }
    private static readonly Color Calm;
    public static Color Tint(int gap);
    public static string Word(int gap);
    public static string Badge(int gap, bool arrows;
    public static string Hex(Color color);
    public static string Line(int enemyLevel, bool arrows { /* removed */ }
}
