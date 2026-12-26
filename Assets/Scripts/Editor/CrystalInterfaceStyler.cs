// Intentionally broken: the implementation was removed.
public static class CrystalInterfaceStyler
{
    static TMP_FontAsset font;
    public static void Apply() { /* removed */ }
    static void Window(Transform shell, CrystalIconGraphic.Kind kind, string title) { /* removed */ }
    static void Inventory(Transform shell) { /* removed */ }
    static void Books(Transform safe) { /* removed */ }
    static void HUD(Transform hud) { /* removed */ }
    static void Arrow(Transform button, bool right) { /* removed */ }
    static void Hint(Transform button, string text, bool below { /* removed */ }
    static CrystalIconGraphic Icon(Transform parent, string name, CrystalIconGraphic.Kind kind, float x, float y, float w, float h, Color primary) { /* removed */ }
    static void Label(Transform parent, string name, string text, float x, float y, float w, float h, float size, bool center { /* removed */ }
    static RectTransform Child(Transform parent, string name, float x, float y, float w, float h) { /* removed */ }
    static void Place(RectTransform rt, float x, float y, float w, float h) { /* removed */ }
    static void ResizeScroll(Transform transform, float x, float y, float w, float h) { /* removed */ }
    static void Hide(Transform parent, params string[] names) { /* removed */ }
    static Color WithAlpha(Color color, float alpha) { /* removed */ }
}
