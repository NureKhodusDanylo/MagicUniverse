// Intentionally broken: the implementation was removed.
public sealed class GameCinematics : MonoBehaviour
{
    public static GameCinematics Instance { /* removed */ }
    public static bool Playing;
    private Player player;
    private PlayerController controller;
    private Transform model;
    private Vector3 spawn;
    private bool busy, skip, dead;
    private Canvas overlay;
    private Image black, flash;
    private TMP_Text title, subtitle, prompt;
    private readonly List<(Canvas canvas, CanvasGroup group, bool added, float alpha, bool enabled)> hud;
    private readonly List<(Behaviour behaviour, bool was)> paused;
    private static void Register() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) { /* removed */ }
    private static void Bootstrap() { /* removed */ }
    private void Awake() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private IEnumerator Start() { /* removed */ }
    private float Shield(float damage);
    private void Update() { /* removed */ }
    private IEnumerator Arrival(bool fromMenu, bool afterDeath { /* removed */ }
    private static Vector3 ClearApproach(Vector3 ground, Vector3 endPosition, Quaternion endRotation) { /* removed */ }
    private CinemachineFreeLook FollowCamera() { /* removed */ }
    private static IEnumerator RestoreBlend(CinemachineBrain brain, CinemachineBlendDefinition blend, float after) { /* removed */ }
    private const float ApproachDistance;
    private static Vector3 OnGround(Vector3 point) { /* removed */ }
    private static Vector3 Bezier(Vector3 a, Vector3 b, Vector3 c, float t);
    private IEnumerator RuneCircle(Vector3 center, float life) { /* removed */ }
    private IEnumerator SkyBeam(Vector3 ground) { /* removed */ }
    private IEnumerator Materialize() { /* removed */ }
    private void OnDied() { /* removed */ }
    public static void PlayDeath() { /* removed */ }
    public static void PlayArrival() { /* removed */ }
    private IEnumerator Death() { /* removed */ }
    private Bounds ModelBounds() { /* removed */ }
    private IEnumerator Shatter(Bounds body) { /* removed */ }
    private IEnumerator Soul(Vector3 from) { /* removed */ }
    private static Volume DeathGrade() { /* removed */ }
    private void Freeze(bool frozen) { /* removed */ }
    private void Pause(Behaviour behaviour) { /* removed */ }
    private void SetModelVisible(bool visible) { /* removed */ }
    private static void CameraShake(float strength, float duration) { /* removed */ }
    private static IEnumerator Shake(Transform camera, float strength, float duration) { /* removed */ }
    private void BuildOverlay() { /* removed */ }
    private Image FullScreen(string name, Color color) { /* removed */ }
    private TMP_Text Text(string name, float y, float size, Color color) { /* removed */ }
    private void SetBlack(float alpha);
    private void SetTitle(float alpha, float scale) { /* removed */ }
    private IEnumerator Flash(Color color, float duration) { /* removed */ }
    private void SetHud(float alpha) { /* removed */ }
    private void RestoreHud() { /* removed */ }
}
