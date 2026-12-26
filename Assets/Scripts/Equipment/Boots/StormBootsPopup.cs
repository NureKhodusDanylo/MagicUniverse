// Intentionally broken: the implementation was removed.
public sealed class StormBootsPopup : MonoBehaviour
{
    public const float Seconds;
    private const string Layer;
    private const int Picture;
    public static event System.Action Landed;
    public static bool Showing;
    private static StormBootsPopup instance;
    private static Texture2D raysTexture, glowTexture;
    private RenderTexture picture;
    private Transform booth, pivot;
    private RectTransform boots, rays, glow;
    private Image flash;
    private RawImage raysImage, glowImage, bootsImage;
    private ParticleSystem fountain;
    private Color color;
    private float startedAt, sparkDebt;
    private Vector2 sway;
    private static void ResetStatics() { /* removed */ }
    public static void Show(int tier, Color color) { /* removed */ }
    private void Build(int tier, Color tint) { /* removed */ }
    private void Lamp(Vector3 at, Color tint, float strength, int layer) { /* removed */ }
    private RectTransform Child(string title, float size) { /* removed */ }
    private RawImage Picturing(string title, Texture texture, float size, out RectTransform rect) { /* removed */ }
    private void Update() { /* removed */ }
    private void Animate(float t) { /* removed */ }
    private static float Plateau(float t) { /* removed */ }
    private static Color With(Color c, float a) { /* removed */ }
    private static Vector2 FeetOnScreen() { /* removed */ }
    private Vector2 Canvas(Vector2 pixels) { /* removed */ }
    private void Fountain(float t) { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private static Texture2D RaysTexture { /* removed */ }
    private static Texture2D GlowTexture;
    private static Texture2D Paint(string title, int size, System.Func<float, float, float> alpha) { /* removed */ }
}
