// Intentionally broken: the implementation was removed.
public sealed class SummonRise : MonoBehaviour
{
    public struct Look
    {
        public Material sigil, pillar, mote;
        public Color color;
    }
    private const float DrawTime;
    private const float Depth;
    private static readonly int IntensityId;
    private static readonly int ProgressId;
    private static readonly int ColorId;
    private static readonly int SpeedId;
    private static readonly int RiseId;
    private static Mesh disc, tube;
    private GameObject minion;
    private Look look;
    private MaterialPropertyBlock block;
    public static void Play(GameObject minion, Vector3 ground, Look look) { /* removed */ }
    private IEnumerator Start() { /* removed */ }
    private void Pose(Vector3 standing, Quaternion upright, Quaternion lean, float height, float t) { /* removed */ }
    private static float Spike(float time, float at, float length);
    private void Set(Renderer renderer, float intensity, float progress, float brightness, float speed { /* removed */ }
    private Renderer Part(string name, Mesh mesh, Material material, Vector3 position, Vector3 scale) { /* removed */ }
    private ParticleSystem Debris() { /* removed */ }
    private static void Emit(ParticleSystem system, int count, float minSpeed, float maxSpeed) { /* removed */ }
}
