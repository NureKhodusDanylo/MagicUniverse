// Intentionally broken: the implementation was removed.
public enum DotType { /* removed */ }
public enum DotElement { /* removed */ }
public sealed class DotDef
{
    public DotType type;
    public DotElement element;
    public string name, original, influenceName, influence;
    public Color color;
    public int ticks;
    public float interval;
    public float ratio;
    public float chain;
    public int maxStacks;
    public bool exclusive;
    public float drift;
    public string Hex;
    public string Glyph;
}
public enum DotReactionType { /* removed */ }
public enum DotBackfire { /* removed */ }
public sealed class DotReaction
{
    public DotReactionType type;
    public DotElement from, to;
    public string name, description;
    public Color color;
    public DotBackfire backfire;
    public string backfireName, backfireDescription;
    public string Hex;
}
public sealed class DotBuild
{
    public string name, idea;
    public DotType[] chain;
}
public static class DotCatalog
{
    public const float SlowFactor;
    public const float SplashRadius;
    public const float ExecuteThreshold;
    public const int FreezeAfterFrost;
    public const float WardFactor;
    public const float HealShare;
    public static readonly string[] BackfireNames { /* removed */ }
    public static readonly string[] BackfireRules { /* removed */ }
    public const float PoisonMaxHealthShare;
    public static readonly string[] ElementNames { /* removed */ }
    public static readonly string[] ElementGlyphs { /* removed */ }
    public static readonly Color[] ElementColors { /* removed */ }
    public static readonly DotElement[] Ring { /* removed */ }
    public const string RingText;
    public static string ElementHex(DotElement element);
    public static DotElement Next(DotElement element) { /* removed */ }
    public static DotElement Previous(DotElement element) { /* removed */ }
    public static DotElement ElementOf(DotType type);
    public static DotReaction ReactionInto(DotElement element);
    public static readonly string[] Glyphs { /* removed */ }
    private static readonly DotDef[] all { /* removed */ }
    private static readonly DotReaction[] reactions { /* removed */ }
    private static DotReaction R(DotReactionType type, DotElement to, string name, Color color, string description, DotBackfire backfire, string backfireName, string backfireCause) { /* removed */ }
    private static readonly DotBuild[] builds { /* removed */ }
    public static IReadOnlyList<DotDef> All;
    public static IReadOnlyList<DotReaction> Reactions;
    public static IReadOnlyList<DotBuild> Builds;
    public static DotDef Get(DotType type);
    public static DotReaction ReactionOf(DotType first, DotType second) { /* removed */ }
    public static string DotsOf(DotElement element) { /* removed */ }
    public static string RingHints(DotType type) { /* removed */ }
    public static DotReaction BackfireOf(DotType first, DotType second);
}
