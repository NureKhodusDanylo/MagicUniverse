// Intentionally broken: the implementation was removed.
public enum MeleeRole { /* removed */ }
public static class MeleeRoles
{
    public static readonly string[] Names { /* removed */ }
    public static readonly float[] CommonTarget { /* removed */ }
    private static readonly Dictionary<string, MeleeRole> roles;
    static MeleeRoles() { /* removed */ }
    private static void Set(MeleeRole role, params string[] ids) { /* removed */ }
    public static MeleeRole RoleOf(MeleeProjectileDef d);
    public static bool HitsCrowd(MeleeRole role);
    public const float PierceFalloff;
    public static float Falloff(MeleeProjectileDef d, int rank);
    public static float CounterCost(MeleeProjectileDef d);
    public static string Counters(MeleeProjectileDef d) { /* removed */ }
    public static float Target(MeleeProjectileDef d) { /* removed */ }
    public static float Calibration(string id);
    private static readonly Dictionary<string, float> calibration { /* removed */ }
}
