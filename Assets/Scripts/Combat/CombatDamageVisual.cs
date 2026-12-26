// Intentionally broken: the implementation was removed.
public sealed class CombatDamageVisual : MonoBehaviour
{
    private sealed class Layer
    {
        public Renderer source, overlay;
        public GameObject go;
    }
    public const string OverlayName;
    private readonly List<Layer> layers;
    private Material material;
    private MaterialPropertyBlock block;
    private CombatFeedbackSettings settings;
    private float missingHealth, pulse, deathFade;
    private bool shattering;
    private Color? raceColor;
    private bool initialized;
    public float MissingHealth;
    public float Pulse;
    public int OverlayCount;
    public void Initialize(CombatFeedbackSettings config { /* removed */ }
    public void Shatter(float progress) { /* removed */ }
    public void Hit(float healthFraction, float severity) { /* removed */ }
    public void Healed(float healthFraction) { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void Apply() { /* removed */ }
    public static Color? RaceColor(string enemyName) { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private static void Retire(Object value) { /* removed */ }
}
