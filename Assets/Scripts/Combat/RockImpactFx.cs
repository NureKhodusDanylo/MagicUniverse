// Intentionally broken: the implementation was removed.
public class RockImpactFx : MonoBehaviour
{
    public float radius;
    public int chunkCount;
    public int gravelCount;
    public int ringCount;
    public int cloudCount;
    public Color rockColor;
    public Color dustColor;
    public Color cloudColor;
    public Color flashColor;
    public float flashIntensity;
    private ParticleSystem chunks, gravel, ring, cloud;
    private Light flash;
    private float flashStart;
    private bool pending;
    private static Shader shader;
    private static Mesh[] rocks;
    private static Mesh puff;
    public static Mesh Puff;
    private void Awake() { /* removed */ }
    private void OnEnable();
    private void OnDisable() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void Impact() { /* removed */ }
    private static void Burst(ParticleSystem system, int count, float spread) { /* removed */ }
    private static void Spin(ParticleSystem system, float speed) { /* removed */ }
    private static void Grow(ParticleSystem system, AnimationCurve curve) { /* removed */ }
    private ParticleSystem Build(string name, Color color, float shade, Mesh[] meshes, float height, ParticleSystemShapeType emitFrom, bool collide) { /* removed */ }
    private static Mesh Blob(string name, int variant) { /* removed */ }
}
