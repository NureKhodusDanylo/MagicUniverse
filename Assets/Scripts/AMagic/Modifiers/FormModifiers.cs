// Intentionally broken: the implementation was removed.
public static class FormModifiers
{
    private static FormModifier[] all;
    private static void ResetStatics();
    public static IReadOnlyList<FormModifier> All;
    public static bool Owns(FormModifier modifier);
    public static void Grant(FormModifier modifier) { /* removed */ }
    public static List<FormModifier> OwnedFor(ShardType form) { /* removed */ }
    private static void ListenForKills() { /* removed */ }
    private static void OnDefeated(Enemy enemy) { /* removed */ }
    private const int GlyphBeads;
    public static GameObject CreateGlyph(FormModifier modifier, Transform parent) { /* removed */ }
}
