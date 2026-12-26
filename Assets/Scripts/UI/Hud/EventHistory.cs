// Intentionally broken: the implementation was removed.
public sealed class EventHistory : MonoBehaviour
{
    public const KeyCode Key;
    private const int Kept;
    private const float Step;
    private sealed class Record
    {
        public string key, name;
        public HudIcon icon;
        public HudGlyph.Kind? badge;
        public Color color;
        public int amount;
        public bool land;
    }
    private sealed class Row
    {
        public RectTransform rect, picture;
        public CanvasGroup group;
        public HudCrystal plate;
        public TMP_Text title;
        public string shown;
    }
    private static readonly List<Record> records;
    private static int version;
    private static EventHistory instance;
    public static bool Open { /* removed */ }
    public static int Count;
    private HudLayer layer;
    private RectTransform panel, thumb;
    private CanvasGroup panelGroup;
    private readonly List<Row> rows;
    private MageProgression mage;
    private int first, drawnVersion;
    private float openness;
    private static void ResetStatics() { /* removed */ }
    private static void Bind() { /* removed */ }
    private static void Loaded(Scene scene, LoadSceneMode mode) { /* removed */ }
    public static void Write(HudIcon icon, Color color, string name, int amount { /* removed */ }
    private static void Put(Record record) { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private static readonly Color Gold;
    private static void Defeated(Enemy enemy) { /* removed */ }
    private static void Entered(int location, int biome, bool first) { /* removed */ }
    private static void Pacified(int location);
    private static void Booted(int tier);
    private static void Levelled(int before, int after);
    private static void Crafted(CraftBookEntry recipe, CraftingResult result) { /* removed */ }
    private void Awake() { /* removed */ }
    private void Update() { /* removed */ }
    private static bool Typing { /* removed */ }
    private void Draw(int last) { /* removed */ }
}
