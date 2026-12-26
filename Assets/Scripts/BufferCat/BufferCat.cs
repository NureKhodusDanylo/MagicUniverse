// Intentionally broken: the implementation was removed.
public enum BufferCanKind { /* removed */ }
public sealed class BufferCat : MonoBehaviour
{
    public Transform body, head, throwArm, throwElbow, offArm, offElbow, heldCan;
    public Transform[] tail;
    public Renderer heldLabel;
    public BufferCan canPrefab;
    public float noticeRange;
    public float minThrowRange;
    public float throwInterval;
    public float flightSpeed;
    Player player;
    Transform target;
    Quaternion[] tailRest;
    Quaternion throwArmRest, throwElbowRest, offArmRest, offElbowRest, headRest;
    float nextThrow, nextSearch, flexUntil;
    bool throwing;
    int cycle;
    Vector3 bodyRest;
    void Awake() { /* removed */ }
    void Update() { /* removed */ }
    void Idle(float t) { /* removed */ }
    IEnumerator Throw() { /* removed */ }
    IEnumerator Pose(float seconds, float armX, float elbowX) { /* removed */ }
    void Release(BufferCanKind kind) { /* removed */ }
}
public sealed class BufferCan : MonoBehaviour
{
    public Renderer label;
    public Mesh burstMesh, shardMesh;
    public float burstRadius;
    public float lifetime;
    static readonly Color[] Colors { /* removed */ }
    BufferCanKind kind;
    bool popped;
    public static Color ColorOf(BufferCanKind kind);
    public void ColorLabel(Renderer target, BufferCanKind kind) { /* removed */ }
    public void Launch(BufferCanKind canKind, Vector3 velocity) { /* removed */ }
    void OnCollisionEnter(Collision collision);
    void Pop() { /* removed */ }
}
public sealed class BufferCanBurst : MonoBehaviour
{
    Transform puff;
    Transform[] shards;
    Vector3[] velocity;
    float radius;
    const float Life;
    float age;
    public static void Spawn(Vector3 position, Color color, float radius, Mesh puffMesh, Mesh shardMesh, Material material) { /* removed */ }
    static Transform Part(Transform parent, Mesh mesh, Material material) { /* removed */ }
    void Update() { /* removed */ }
}
public sealed class BufferCatBuffState : MonoBehaviour
{
    public const float VitalityBonus;
    public const float VitalitySeconds;
    readonly float[] until;
    readonly object[] keys { /* removed */ }
    Player player;
    PlayerController controller;
    public static BufferCatBuffState For(Player player) { /* removed */ }
    public bool IsActive(BufferCanKind kind);
    public void Apply(BufferCanKind kind) { /* removed */ }
    void Update() { /* removed */ }
    void OnDisable() { /* removed */ }
}
