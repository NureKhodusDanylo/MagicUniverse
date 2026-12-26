// Intentionally broken: the implementation was removed.
public sealed class ResourceInventoryPanel : MonoBehaviour
{
    private const int ResourcesTab;
    private const float Width;
    private static readonly Color Faint;
    private InventoryUIController window;
    private InventoryManager bag;
    private GameObject panel;
    private RectTransform root, content;
    private TMP_Text heading;
    private string ownHeading;
    private Color headingColor;
    private float ownHeight, height;
    private bool dirty;
    private static void RegisterSceneBinding() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Bootstrap() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private void OnCount(string item, int count);
    private void LateUpdate() { /* removed */ }
    private bool TryBuild() { /* removed */ }
    public static void EmptySlots(GameObject panel) { /* removed */ }
    private void Rebuild() { /* removed */ }
    private void Tile(float x, float down, float side, Texture picture, int count, Color color, string title, int stars) { /* removed */ }
    private void Name(string title, Color color) { /* removed */ }
}
