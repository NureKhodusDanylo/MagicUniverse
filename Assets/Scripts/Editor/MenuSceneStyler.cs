// Intentionally broken: the implementation was removed.
public static class MenuSceneStyler
{
    private static TMP_FontAsset titleFont;
    private static TMP_FontAsset fallbackFont;
    public static void BuildMenuScene() { /* removed */ }
    private static GameObject CreateRectObject(string name, Transform parent) { /* removed */ }
    private static void Stretch(RectTransform rt) { /* removed */ }
    private static void Place(RectTransform rt, float anchorMinX, float anchorMinY, float anchorMaxX, float anchorMaxY, float posX, float posY, float width, float height) { /* removed */ }
    private static void SetupText(TextMeshProUGUI tmp, string text, float fontSize, Color color, TextAlignmentOptions alignment, bool useTitleFont) { /* removed */ }
    private static Button CreateArcaneButton(string name, Transform parent, string labelText, CrystalIconGraphic.Kind iconKind, Color accentColor, float height) { /* removed */ }
    private static GameObject CreateTabContentPanel(string name, Transform parent) { /* removed */ }
    private static GameObject CreateOptionCardShell(Transform parent, string titleText) { /* removed */ }
    private static void CreateDropdownCard(Transform parent, string title, string[] options, int defaultIdx, UnityAction<int> onChange) { /* removed */ }
    private static void CreateToggleCard(Transform parent, string title, bool defaultVal, UnityAction<bool> onChange) { /* removed */ }
    private static void CreateSliderCard(Transform parent, string title, float minVal, float maxVal, float defaultVal, bool isInt, UnityAction<float> onChange) { /* removed */ }
    private static void CreateKeybindCard(Transform parent, string actionName, string keyBadgeText) { /* removed */ }
}
