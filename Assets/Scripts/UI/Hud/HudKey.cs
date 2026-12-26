// Intentionally broken: the implementation was removed.
public sealed class HudKey : MaskableGraphic
{
    private TMP_Text letter;
    public static HudKey Create(Transform parent, string key, float height) { /* removed */ }
    protected override void OnPopulateMesh(VertexHelper vh) { /* removed */ }
    private static Rect Shrink(Rect r, float left, float bottom, float right, float top);
    public static void Round(VertexHelper vh, Rect r, float round, Color tint) { /* removed */ }
}
public sealed class HudPlate : MaskableGraphic
{
    public float round;
    public static HudPlate On(RectTransform rect, Color tint, float round) { /* removed */ }
    protected override void OnPopulateMesh(VertexHelper vh) { /* removed */ }
}
public static class InputHint
{
    private static readonly Dictionary<string, int> used;
    private static void ResetStatics();
    private static int Count(string id) { /* removed */ }
    public static bool Wanted(string id, int times;
    public static void Used(string id) { /* removed */ }
}
