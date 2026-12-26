// Intentionally broken: the implementation was removed.
public static class MeleeSpellUI
{
    private static TMP_FontAsset font;
    public static readonly string[] ActivationNames { /* removed */ }
    public static readonly Color[] ActivationColors { /* removed */ }
    public static TMP_FontAsset Font { /* removed */ }
    public static RectTransform Rect(string name, Transform parent, float x, float y, float width, float height);
    public static RectTransform Stretch(string name, Transform parent, float left { /* removed */ }
    public static TMP_Text Label(Transform parent, string value, float x, float y, float width, float height, float size, Color color) { /* removed */ }
    public static Button Button(Transform parent, string text, float x, float y, float width, float height, Action onClick, float size { /* removed */ }
    public static RectTransform Panel(Transform parent, string name, float x, float y, float width, float height, Color fill) { /* removed */ }
    public static RectTransform Scroll(Transform parent, float x, float y, float width, float height) { /* removed */ }
    public static Slider Slider(Transform parent, float x, float y, float width, string label, float min, float max, bool whole, Func<float> get, Action<float> set, Func<float, string> format, Action changed, System.Collections.Generic.List<Action> refreshers) { /* removed */ }
    public static Button Cycle(Transform parent, float x, float y, float width, string label, Func<string> get, Action next, Action changed, System.Collections.Generic.List<Action> refreshers) { /* removed */ }
    public static TMP_InputField Input(Transform parent, float x, float y, float width, float height, Action<string> changed) { /* removed */ }
    public static MeleeProjectileCardView Card(Transform parent, MeleeProjectileItem item, float x, float y, float width, float height) { /* removed */ }
    public static string Details(MeleeProjectileItem item, float staffDamage) { /* removed */ }
    public static string Details(MeleeProjectileDef def, float staffDamage) { /* removed */ }
    public static void Glyph(MeleeSpellLineGraphic g, MeleeProjectileDef def, Vector2 c, float r) { /* removed */ }
    private static void Poly(MeleeSpellLineGraphic g, Vector2 c, float r, float[] xy, float width, Color color) { /* removed */ }
    private static void Star(MeleeSpellLineGraphic g, Vector2 c, float outer, float inner, int count, float width, Color color) { /* removed */ }
}
