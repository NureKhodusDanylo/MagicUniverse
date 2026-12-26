// Intentionally broken: the implementation was removed.
public class IceShardExplosion : MonoBehaviour
{
    public float radius;
    public int shrapnelCount;
    public int shardCount;
    public int frostCount;
    public int spikeCount;
    public float pieceSize;
    public Color iceColor;
    public Color spikeColor;
    public Color frostColor;
    public Color flashColor;
    public float flashIntensity;
    private ParticleSystem shrapnel, shards, frost, spikes;
    private Light flash;
    private float flashStart;
    private bool pending;
    private static Shader shardShader;
    private static Mesh[] shardMeshes;
    private void Awake() { /* removed */ }
    private void OnEnable();
    private void OnDisable() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void Burst() { /* removed */ }
    private static void Sideways(ParticleSystem system, float minLift, float maxLift) { /* removed */ }
    private ParticleSystem Build(string name, Color color, float shade, Mesh[] meshes, float height, ParticleSystemShapeType emitFrom) { /* removed */ }
    private static Mesh Shard(int kind) { /* removed */ }
}
