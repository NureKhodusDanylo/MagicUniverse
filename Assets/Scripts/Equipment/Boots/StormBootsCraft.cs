// Intentionally broken: the implementation was removed.
public sealed class StormBootsCraft : MonoBehaviour
{
    private const float FuseAt;
    public static bool Playing { /* removed */ }
    private readonly List<(Behaviour behaviour, bool was)> paused;
    private Player player;
    private Transform figure;
    private Vector3 rest;
    private CinemachineVirtualCamera view;
    private CinemachineBlendDefinition blend;
    private bool blending, begun;
    private float lift, spin, crouch, leftKnee, rightKnee, arms;
    private static void ResetStatics();
    private void OnEnable();
    private void OnDisable() { /* removed */ }
    private void OnCrafted(int tier) { /* removed */ }
    private IEnumerator Make(int tier) { /* removed */ }
    private static float Hump(float x, float from, float top, float to);
    private struct Piece
    {
        public Transform body;
        public float angle, delay, radius;
        public bool left;
    }
    private List<Piece> Shards(int tier, Vector3 ground) { /* removed */ }
    private static void Spiral(List<Piece> shards, float t, Vector3 ground, Vector3 left, Vector3 right) { /* removed */ }
    private GameObject Loose(int tier, bool left) { /* removed */ }
    private static void Fly(Transform boot, bool left, float t, float k, Vector3 forge, Vector3 ahead, Color color) { /* removed */ }
    private static void Snap(int tier, bool left, Color color) { /* removed */ }
    private static void Land(Vector3 ground, Color color) { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private static void Leg(HumanBodyBones upper, HumanBodyBones lower, HumanBodyBones foot, Vector3 right, float crouch, float knee) { /* removed */ }
    private static void Turn(HumanBodyBones bone, Vector3 axis, float degrees) { /* removed */ }
    private void Begin() { /* removed */ }
    private void Pause(Behaviour part) { /* removed */ }
    private static float Shield(float damage);
    private void End() { /* removed */ }
    private Vector3 Open(Vector3 at) { /* removed */ }
    private void Follow(Vector3 at) { /* removed */ }
    private IEnumerator Close(CinemachineVirtualCamera old) { /* removed */ }
    private void CloseNow(CinemachineVirtualCamera old) { /* removed */ }
    private static Vector3 Flat(Vector3 v) { /* removed */ }
}
