// Intentionally broken: the implementation was removed.
public sealed class StormBootsHUD : MonoBehaviour
{
    private const float Picture;
    private static readonly Color Gold;
    public static Vector2 TileOnScreen;
    private const float Need;
    private static StormBootsHUD instance;
    private Canvas canvas;
    private HudLayer layer;
    private RectTransform tile, fillRect;
    private RawImage dark, fill;
    private Image flare;
    private HudCrystal ring;
    private readonly RawImage[] need;
    private RectTransform needStrip;
    private HudKey key;
    private int shown;
    private float filled, popAt;
    private static void RegisterSceneBinding() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Bootstrap() { /* removed */ }
    private void OnEnable();
    private void OnDisable();
    private void OnLanded();
    public static RenderTexture PictureOf(int tier);
    private void Start() { /* removed */ }
    private void LateUpdate() { /* removed */ }
}
