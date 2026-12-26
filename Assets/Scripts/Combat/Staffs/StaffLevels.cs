// Intentionally broken: the implementation was removed.
public readonly struct StaffLevel
{
    public readonly int meleeSlots;
    public readonly float cooldown;
    public readonly float damage;
    public readonly float castSpeed;
    public StaffLevel(int meleeSlots, float cooldown, float damage, float castSpeed) { /* removed */ }
}
public static class StaffLevels
{
    public const int Max;
    private static readonly StaffLevel[] Table { /* removed */ }
    private static readonly string[] Numerals { /* removed */ }
    public static int Clamp(int level);
    public static StaffLevel Get(int level);
    public static string Numeral(int level);
}
