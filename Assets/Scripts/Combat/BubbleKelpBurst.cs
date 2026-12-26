// Intentionally broken: the implementation was removed.
public class BubbleKelpBurst : MonoBehaviour
{
    public float radius;
    public int bubbleCount;
    public int kelpCount;
    public int dropletCount;
    public Color bubbleColor;
    public Color kelpColor;
    public Color kelpTipColor;
    public Color dropletColor;
    public Color flashColor;
    public float flashIntensity;
    private ParticleSystem bubbles, kelp, kelpTips, droplets;
    private Light flash;
    private float flashStart;
    private bool pending;
    private static Shader shardShader;
    private static Material clearMaterial;
    private static Mesh bubble, ribbon;
    private void Awake() { /* removed */ }
    private void OnEnable();
    private void OnDisable() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void Burst() { /* removed */ }
    private static void Throw(ParticleSystem system, float reach, int count, float minSize, float maxSize, float minLife, float maxLife) { /* removed */ }
    private static Material Shard(string name, Color color, float shade) { /* removed */ }
    private ParticleSystem Build(string name, Mesh mesh, Material material, Color tint, float gravity, bool lands) { /* removed */ }
    private static Mesh Bubble() { /* removed */ }
    private static Mesh Ribbon() { /* removed */ }
}
