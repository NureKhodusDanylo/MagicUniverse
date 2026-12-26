// Intentionally broken: the implementation was removed.
public sealed class AnvilForgeMenu : MonoBehaviour
{
    private const float Width;
    private const float StageY;
    private const float LinkWidth;
    public const int BaseShardCost;
    private static readonly Color Gold;
    private static readonly DotType[] Order;
    private static AnvilForgeMenu instance;
    public static bool IsOpen;
    private sealed class RelicTile
    {
        public DotType dot;
        public HudTile tile;
        public RawImage picture;
        public RectTransform price, done;
        public TMP_Text cost, count;
        public HudGlyph sign;
    }
    private sealed class Node
    {
        public DotElement element;
        public HudGlyph sign, arrow;
        public Color link;
    }
    private RectTransform root, window, spellList;
    private HudTile spellMedal, socket;
    private RawImage socketPicture;
    private HudGlyph socketPlus, socketLock, socketTake;
    private Image link;
    private TMP_Text spellName, dotName, details;
    private readonly List<RelicTile> relics;
    private readonly List<Node> ring;
    private readonly List<(HudTile tile, string key)> spellTiles;
    private readonly TMP_Text[] walletCounts;
    private readonly RectTransform[] walletCrystals;
    private readonly float[] walletDenied { /* removed */ }
    private string current;
    private DotType? tried;
    private AnvilGlade anvil;
    private Transform player;
    private float flashAt;
    public static void Open(AnvilGlade at) { /* removed */ }
    public static void CloseIfOpen() { /* removed */ }
    public static int ShardCost(string spell);
    private static DotType[] BuildOrder() { /* removed */ }
    private void Show() { /* removed */ }
    public void Close() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private static List<string> OwnedSpells() { /* removed */ }
    private static void SpellPicture(Transform parent, string key, float size) { /* removed */ }
    private static Color SpellColor(string key);
    private void Build() { /* removed */ }
    private void BuildWallet() { /* removed */ }
    private void BuildStage() { /* removed */ }
    private static HudGlyph.Kind Sign(DotElement element) { /* removed */ }
    private void BuildRing() { /* removed */ }
    private static Vector2 Around(float part);
    private void BuildRelics() { /* removed */ }
    private DotType? Held;
    private void Refresh() { /* removed */ }
    private void Choose(string key) { /* removed */ }
    private void Update() { /* removed */ }
    private static void Set(Graphic graphic, bool on) { /* removed */ }
    private void RefreshRing(DotType? shown, float beat) { /* removed */ }
    private void TryOn(DotType dot) { /* removed */ }
    private void ShowHeld() { /* removed */ }
    private void HideDetails() { /* removed */ }
    private void Forge(RelicTile relic) { /* removed */ }
    private static void Refuse(RelicTile relic) { /* removed */ }
    private IEnumerator Strike(Color color) { /* removed */ }
    private void Unforge() { /* removed */ }
    private void Celebrate(Color color) { /* removed */ }
}
