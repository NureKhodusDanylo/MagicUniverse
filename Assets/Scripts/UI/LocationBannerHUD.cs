// Intentionally broken: the implementation was removed.
public sealed class LocationBannerHUD : MonoBehaviour
{
    private LocationWaveSettings settings;
    private GameObject canvasObject;
    private RectTransform safeArea, group;
    private CanvasGroup fade;
    private const float Height;
    private static (string text, HudIcon? icon, Color color)? waiting;
    private TMP_Text title;
    private RectTransform rule, sign;
    private float shownAt;
    private static void ResetStatics();
    public static void Announce(string text, HudIcon? icon, Color color);
    public Canvas Canvas;
    public string Title;
    public void Setup(LocationWaveSettings configuration) { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void Entered(int location, int biome, bool firstVisit);
    private void Build(TMP_FontAsset font) { /* removed */ }
    private TMP_Text Label(string name, TMP_FontAsset font, Vector2 position, Vector2 size, int fontSize, Color color) { /* removed */ }
    public void Show(int location, int biome, bool firstVisit) { /* removed */ }
    private void Open(string text, HudIcon? icon, Color color, float seconds) { /* removed */ }
    public static string BiomeName(int biome) { /* removed */ }
    private void Update() { /* removed */ }
    private void Animate(float age) { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
