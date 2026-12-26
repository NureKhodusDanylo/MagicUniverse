// Intentionally broken: the implementation was removed.
public struct HudIcon
{
    private HudGlyph.Kind? glyph;
    private MapSymbolGraphic.Kind? symbol;
    private CrystalIconGraphic.Kind? crystal;
    private Sprite sprite;
    private Texture texture;
    private MeleeProjectileDef strike;
    public bool Bare { /* removed */ }
    public static implicit operator HudIcon(HudGlyph.Kind kind) { /* removed */ }
    public static implicit operator HudIcon(MapSymbolGraphic.Kind kind) { /* removed */ }
    public static implicit operator HudIcon(CrystalIconGraphic.Kind kind) { /* removed */ }
    public static HudIcon Strike(MeleeProjectileDef projectile) { /* removed */ }
    public static HudIcon Of(Sprite picture) { /* removed */ }
    public static HudIcon Of(Texture picture) { /* removed */ }
    public static HudIcon Shard(ShardType type) { /* removed */ }
    private static readonly RenderTexture[] shardPictures;
    public static RenderTexture ShardPicture(ShardType type) { /* removed */ }
    public static HudIcon Item(string itemId, string name);
    public static HudIcon Herb(HerbCatalog.Herb herb);
    public static HudIcon Relic(DotType dot);
    public static HudIcon Form(ShardType type);
    public string Key;
    public Graphic Build(Transform parent, float size, Color color) { /* removed */ }
}
public sealed class HudLayer : MonoBehaviour
{
    public static bool Clear;
    public CanvasGroup Group { /* removed */ }
    public float Want;
    public static HudLayer Build(GameObject host, int order) { /* removed */ }
    public static void Fit(GameObject host) { /* removed */ }
    private void LateUpdate() { /* removed */ }
    public static RectTransform Child(string name, Transform parent, float x, float y, float width, float height) { /* removed */ }
    public static RectTransform Pin(RectTransform rect, float anchorX, float anchorY, float pivotX, float pivotY, float x, float y) { /* removed */ }
    private static Material outlined;
    private static Material Outlined { /* removed */ }
    public static TMP_Text Text(Transform parent, float x, float y, float width, float height, float size, Color color, TextAlignmentOptions align { /* removed */ }
    public static Image Bar(Transform parent, float x, float y, float width, float height, Color color) { /* removed */ }
}
