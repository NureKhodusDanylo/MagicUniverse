// Intentionally broken: the implementation was removed.
public sealed class CombatDamageNumbers : MonoBehaviour
{
    private sealed class Popup
    {
        public TMP_Text label;
        public RectTransform rect;
        public Vector2 start, bend;
        public float age;
        public bool incoming, active;
    }
    private static CombatDamageNumbers instance;
    private readonly List<Popup> pool;
    private RectTransform canvasRect;
    private CombatFeedbackSettings settings;
    private TMP_FontAsset font;
    private ArcaneHUDController hud;
    private float nextLookup;
    public int Capacity;
    public static Color? Tint { /* removed */ }
    private static void ResetStatics();
    public static void Show(Vector3 world, float damage, bool incoming, CombatFeedbackSettings config) { /* removed */ }
    public void Initialize(CombatFeedbackSettings config) { /* removed */ }
    public void Spawn(Vector2 screen, float damage, bool incoming) { /* removed */ }
    private void Update();
    public void Advance(float delta) { /* removed */ }
    private Vector2 Destination(bool incoming) { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
