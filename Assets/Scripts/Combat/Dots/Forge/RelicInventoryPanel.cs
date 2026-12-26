// Intentionally broken: the implementation was removed.
public sealed class RelicInventoryPanel : MonoBehaviour
{
    private const string RelicsPanel;
    private const int RelicsTab;
    private const float Tile;
    private InventoryUIController inventoryUI;
    private GameObject panel;
    private RectTransform root, grid;
    private TMP_Text title, details;
    private readonly List<(RawImage image, DotType dot)> previews;
    private string shown;
    private static void RegisterSceneBinding() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Bootstrap() { /* removed */ }
    private void Update() { /* removed */ }
    private bool TryBuild() { /* removed */ }
    private void Rebuild() { /* removed */ }
    private void CreateCell(DotRelics.Relic relic, int count, float x, float y) { /* removed */ }
    private void ShowDetails(DotRelics.Relic relic, int count) { /* removed */ }
}
