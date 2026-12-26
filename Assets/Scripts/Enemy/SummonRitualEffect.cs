// Intentionally broken: the implementation was removed.
public sealed class SummonRitualEffect : MonoBehaviour
{
    public Animator animator;
    public string castState;
    public float appearStart;
    public float fullAt;
    public float fadeStart;
    public float fadeEnd;
    public Material sigilMaterial;
    public Material vortexMaterial;
    public Material moteMaterial;
    public float sigilRadius;
    public float vortexHeight;
    public float vortexRadius;
    public Color moteColor;
    public Color lightColor;
    public float lightIntensity;
    private static readonly int IntensityId;
    private static readonly int ProgressId;
    private static readonly int SpeedId;
    private static readonly int StrandsId;
    private GameObject visuals;
    private Renderer sigil;
    private Renderer[] vortices;
    private ParticleSystem motes;
    private Light glow;
    private MaterialPropertyBlock block;
    private Enemy owner;
    private float shown, drawn;
    private void Awake() { /* removed */ }
    private void Update() { /* removed */ }
    private void Apply(float intensity, float progress) { /* removed */ }
    private Renderer Part(string name, Mesh mesh, Material material, Vector3 position, Vector3 scale) { /* removed */ }
    private ParticleSystem Motes() { /* removed */ }
    internal static Mesh Disc() { /* removed */ }
    internal static Mesh Tube(float bottomRadius, float topRadius, int segments { /* removed */ }
}
