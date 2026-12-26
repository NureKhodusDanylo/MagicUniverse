// Intentionally broken: the implementation was removed.
public sealed class IcePatch : MonoBehaviour
{
    public static readonly Color Line;
    public Vector3 Centre { /* removed */ }
    public float Reach { /* removed */ }
    private float[] edge;
    private static Material iceMaterial, lineMaterial;
    private static Texture2D crackTexture;
    public static IcePatch Build(Transform parent, Vector3 centre, float radius, int seed) { /* removed */ }
    private const int HiddenFromProbe;
    private const float ProbeHeight;
    private static readonly int CubeId;
    private static IcePatch rendering;
    private MeshRenderer ice;
    private ReflectionProbe probe;
    private int renderId;
    private float renderedAt;
    private MaterialPropertyBlock block;
    private void BuildProbe() { /* removed */ }
    private void BuildShards(System.Random rng) { /* removed */ }
    private static Material shardMaterial;
    private static Material ShardMaterial { /* removed */ }
    private MeshRenderer bank;
    private Mesh bankMesh;
    private Vector3[] bankFlat, bankNow;
    private float[] bankRise;
    private float bankShown;
    private void GrowBank() { /* removed */ }
    private void Update() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    public bool Covers(Vector3 point, float margin;
    public bool Contains(Vector3 point, float margin;
    private static Material IceMaterial { /* removed */ }
    private static Material bankMaterial;
    private static Material BankMaterial { /* removed */ }
    private static Material LineMaterial { /* removed */ }
    private static Texture2D CrackTexture { /* removed */ }
}
