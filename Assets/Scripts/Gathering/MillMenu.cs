// Intentionally broken: the implementation was removed.
public sealed class MillMenu : MonoBehaviour
{
    public const int ShardsPerHerb;
    public const float BonusShardChance;
    private const float Width;
    private const float StoneX;
    private static readonly Color Gold;
    private static MillMenu instance;
    public static bool IsOpen;
    private sealed class Plant
    {
        public HerbCatalog.Herb herb;
        public HudTile tile;
        public RawImage picture;
        public TMP_Text count;
    }
    private RectTransform root, window, wheel;
    private HudTile stone;
    private readonly List<Plant> plants;
    private readonly RectTransform[] crystals;
    private readonly TMP_Text[] counts;
    private readonly float[] grownAt { /* removed */ }
    private TMP_Text title;
    private MillSite site;
    private Plant pointed;
    private float spin, nextPour;
    public static void Open(MillSite mill) { /* removed */ }
    public static void CloseIfOpen() { /* removed */ }
    private void Show() { /* removed */ }
    public void Close() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private void Build() { /* removed */ }
    private static float ColumnX(int biome);
    private void Refresh() { /* removed */ }
    private void Update() { /* removed */ }
    private sealed class Gains
    {
        public readonly int[] shards;
        public readonly List<(HudIcon icon, Color color)> treasures;
        public Color lastColor;
        public int plants;
    }
    private void Throw(Plant plant) { /* removed */ }
    private void ThrowAll() { /* removed */ }
    private void GrindInto(HerbCatalog.Herb herb, int amount, Gains gains) { /* removed */ }
    private void Finish(Gains gains) { /* removed */ }
    private void Fly(Plant plant, float wait);
}
