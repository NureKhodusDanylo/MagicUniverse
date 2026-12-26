// Intentionally broken: the implementation was removed.
public class FeatherBurst : MonoBehaviour
{
    public float radius;
    public int featherCount;
    public int downCount;
    public Color featherColor;
    public Color sheenColor;
    public Color flashColor;
    public float flashIntensity;
    private ParticleSystem feathers, sheen, down;
    private Light flash;
    private float flashStart;
    private bool pending;
    private static Shader shader;
    private static Mesh feather;
    private void Awake() { /* removed */ }
    private void OnEnable();
    private void OnDisable() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void Burst() { /* removed */ }
    private static void Throw(ParticleSystem system, float reach, int count, float minSize, float maxSize, float minLife, float maxLife) { /* removed */ }
    private ParticleSystem Build(string name, Color color, float shade) { /* removed */ }
    private static Mesh Feather() { /* removed */ }
}
