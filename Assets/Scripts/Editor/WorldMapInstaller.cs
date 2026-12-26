// Intentionally broken: the implementation was removed.
public static class WorldMapInstaller
{
    private const string MapDataDir;
    private static TMP_FontAsset font;
    public static void BuildMapUI() { /* removed */ }
    private static void EnsurePointTypes(out MapPointType castle, out MapPointType portal, out MapPointType shrine, out MapPointType resource, out MapPointType quest, out MapPointType dungeon, out MapPointType landmark) { /* removed */ }
    private static MapPointType GetOrCreateType(string fileName, string categoryId, string displayName, MapPointIcon icon, Color color, bool alwaysVisible, float radius) { /* removed */ }
    private static WorldMapService EnsureWorldMapService(MapPointType castle, MapPointType portal, MapPointType shrine, MapPointType resource, MapPointType quest, MapPointType dungeon, MapPointType landmark) { /* removed */ }
    private static void BuildMinimapHUD(Transform hud, WorldMapUIController ui) { /* removed */ }
    private static void BuildFullscreenWindow(RectTransform safeArea, WorldMapUIController ui) { /* removed */ }
    private static Button CreateTextButton(string name, Transform parent, string label, float x, float y, float w, float h) { /* removed */ }
    private static void SetupHoverHint(RectTransform button, string text) { /* removed */ }
    private static RectTransform CreateRect(string name, Transform parent, float x, float y, float w, float h) { /* removed */ }
    private static void Stretch(RectTransform rt) { /* removed */ }
    private static ArcanePanelGraphic CreatePanel(string name, Transform parent, float x, float y, float w, float h, bool slot { /* removed */ }
    private static RectTransform CreateText(string name, Transform parent, string value, float x, float y, float w, float h, float size, Color color) { /* removed */ }
    private static void CreateRule(Transform parent, float x, float y, float w) { /* removed */ }
    private static RectTransform Child(Transform parent, string name, float x, float y, float w, float h) { /* removed */ }
    private static void Place(RectTransform rt, float x, float y, float w, float h) { /* removed */ }
}
