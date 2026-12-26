// Intentionally broken: the implementation was removed.
public class MusketMuzzleFx : MonoBehaviour
{
    public Color fireColor;
    public Color sparkColor;
    public Color smokeColor;
    public Color flashColor;
    public float flashIntensity;
    public float lockBack;
    private ParticleSystem fire, sparks, smoke, pan;
    private Light flash;
    private float flashStart;
    private bool pending;
    private static Shader shardShader;
    private static Mesh puff, chip;
    private void Awake() { /* removed */ }
    private void OnEnable();
    private void OnDisable() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private ParticleSystem Build(string name, Color color, float shade, Mesh mesh, float coneAngle, float spin) { /* removed */ }
    private static Mesh Blob() { /* removed */ }
    private static Mesh Chip() { /* removed */ }
    private static Mesh Faceted(string name, Vector3[] points, int[] faces) { /* removed */ }
}
