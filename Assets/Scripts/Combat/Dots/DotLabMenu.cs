// Intentionally broken: the implementation was removed.
public sealed class DotLabMenu : MonoBehaviour
{
    private const float Width;
    private const int LogLines;
    private static DotLabMenu instance;
    public static bool IsOpen;
    private static readonly string[] FormNames { /* removed */ }
    private static readonly string[] TabNames { /* removed */ }
    private RectTransform root, spells, chainList, tabArea;
    private readonly List<Button> tabButtons;
    private int tab;
    private TMP_Text status, spellTitle, watch, log;
    private string current;
    private readonly Queue<string> events;
    private float nextWatch;
    public static void Toggle() { /* removed */ }
    public static void Open() { /* removed */ }
    public static void CloseIfOpen() { /* removed */ }
    private void Show() { /* removed */ }
    public void Close() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private void Build() { /* removed */ }
    private void RebuildTab() { /* removed */ }
    private float EffectRow(RectTransform list, DotDef def, float y) { /* removed */ }
    private float ReactionRow(RectTransform list, DotReaction reaction, float y) { /* removed */ }
    private static DotType FirstDotOf(DotElement element) { /* removed */ }
    private float BuildRow(RectTransform list, DotBuild build, float y) { /* removed */ }
    private static void Paragraph(Transform parent, string value, float x, float y, float width, float height) { /* removed */ }
    private bool HasPair(DotReaction reaction);
    private void Refresh() { /* removed */ }
    internal static IEnumerable<string> SpellKeys() { /* removed */ }
    internal static string SpellName(string key) { /* removed */ }
    internal static Color SpellColor(string key) { /* removed */ }
    private void RebuildSpells() { /* removed */ }
    private void RebuildChain() { /* removed */ }
    private void GrantAmulet(string itemId) { /* removed */ }
    private void Status(string message);
    private void OnWoke(DotHost host, DotType from, DotType to) { /* removed */ }
    private void OnBackfired(DotHost host, DotReaction reaction) { /* removed */ }
    private void OnReacted(DotHost host, DotReaction reaction) { /* removed */ }
    private void Update() { /* removed */ }
    private void TestFire() { /* removed */ }
    private IEnumerator FireSoon(MeleeSpellCaster caster, MeleeSpellTree tree) { /* removed */ }
    private void ApplyToNearest() { /* removed */ }
    private void ClearTargets() { /* removed */ }
}
