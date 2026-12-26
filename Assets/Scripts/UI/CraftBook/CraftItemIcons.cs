// Intentionally broken: the implementation was removed.
public static class CraftItemIcons
{
    private const string ViewName;
    private const int StillSize;
    public static void Apply(GameObject card, CraftItem item, bool live) { /* removed */ }
    public static bool Apply(Image icon, CraftItem item, bool live) { /* removed */ }
    private static RawImage FindView(Image icon) { /* removed */ }
    private static RawImage CreateView(Image icon) { /* removed */ }
}
public sealed class CraftItemSpinner : MonoBehaviour
{
    private const int Size;
    private const float Spin;
    private RawImage view;
    private string key;
    private Func<Transform, GameObject> build;
    public void Show(string liveKey, Func<Transform, GameObject> model) { /* removed */ }
    private void Update() { /* removed */ }
}
