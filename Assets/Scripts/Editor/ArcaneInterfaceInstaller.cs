// Intentionally broken: the implementation was removed.
public static class ArcaneInterfaceInstaller
{
    const string RootName;
    const string Folder;
    static TMP_FontAsset font;
    static Sprite solidSprite;
    static Transform safe;
    static UIManager manager;
    static InventoryUIController inventory;
    static BestiaryUIController bestiary;
    static CraftBookUIController craft;
    static GameObject cardTemplate, ingredientTemplate;
    public static void Install() { /* removed */ }
    static TMP_FontAsset CreateFont() { /* removed */ }
    static Sprite CreateSolidSprite() { /* removed */ }
    static RectTransform Rect(string name, Transform parent, float x, float y, float w, float h) { /* removed */ }
    static void Stretch(RectTransform rt) { /* removed */ }
    static RectTransform Center(string name, Transform parent, float x, float y, float w, float h) { /* removed */ }
    static ArcanePanelGraphic Panel(string name, Transform parent, float x, float y, float w, float h, bool slot { /* removed */ }
    static TextMeshProUGUI Text(string name, Transform parent, string value, float x, float y, float w, float h, float size { /* removed */ }
    static Image Img(string name, Transform parent, float x, float y, float w, float h, Color color, Sprite sprite { /* removed */ }
    static Button Button(string name, Transform parent, string label, float x, float y, float w, float h, UnityAction callback { /* removed */ }
    static void Rule(Transform parent, float x, float y, float w, Color? color { /* removed */ }
    static ArcanePanelGraphic Seal(Transform parent, float x, float y, float size, Color color) { /* removed */ }
    static RectTransform Window(string name, string title, string subtitle, string index, out Button close) { /* removed */ }
    static void BuildHUD() { /* removed */ }
    static void BuildCompass(Transform hud, Player player) { /* removed */ }
    static void BuildInventory() { /* removed */ }
    static ScrollRect Scroll(Transform parent, string name, float x, float y, float w, float h, out RectTransform content) { /* removed */ }
    static void BuildBestiary() { /* removed */ }
    static void BuildCraftBook() { /* removed */ }
    static GameObject MakeCard(Transform parent, string name, float w, float h) { /* removed */ }
    static GameObject MakeIngredient(Transform parent) { /* removed */ }
    static void Set(Object target, string name, object value) { /* removed */ }
    static T[] GetArray<T>(Object target, string name) where T : Object { /* removed */ }
    static void SetArray(Object target, string name, Object[] objects) { /* removed */ }
    static void SetAssets(Object target, string field, string filter, string folder) { /* removed */ }
    public static void Polish() { /* removed */ }
    static void AddCardFallback(Transform card) { /* removed */ }
    static GameObject MarkerTemplate(Transform parent, string name, bool enemy) { /* removed */ }
}
