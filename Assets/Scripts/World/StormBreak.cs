// Intentionally broken: the implementation was removed.
public sealed class StormBreak : MonoBehaviour
{
    private const float ShockSeconds;
    private static AudioClip blast, clack;
    private Mesh disc;
    private Material ring, shell;
    private ParticleSystem splinters, glints;
    private AudioSource voice;
    private float shakeAt;
    private void OnEnable();
    private void OnDisable();
    private void Start() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private static StormBreak instance;
    private void Awake();
    public static void Shake(float size, float seconds) { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void OnBroken(int location) { /* removed */ }
    private void Splinters(Vector3 at, Vector3 outward, Color color) { /* removed */ }
    private IEnumerator Shock(Vector3 at, Color color) { /* removed */ }
    private Transform Piece(string title, Mesh mesh, Material material) { /* removed */ }
    private static Mesh ball;
    private static Mesh BallMesh() { /* removed */ }
    private static Mesh Disc() { /* removed */ }
    private AudioSource Voice() { /* removed */ }
    public static void PlayClack(float pitch) { /* removed */ }
    private static AudioClip Blast { /* removed */ }
    private static AudioClip Clack { /* removed */ }
    private static void Ping(float[] data, int rate, float at, float pitch, float decay, float gain) { /* removed */ }
    private static AudioClip Clip(string title, float[] data, int rate) { /* removed */ }
}
