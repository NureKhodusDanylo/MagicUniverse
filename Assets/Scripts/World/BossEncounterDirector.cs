// Intentionally broken: the implementation was removed.
public sealed class BossEncounterDirector : MonoBehaviour
{
    private BossEncounterSettings settings;
    public BossEncounterSettings Settings;
    public Enemy ActiveBoss { /* removed */ }
    public float RemainingSeconds { /* removed */ }
    public int EncounterCount { /* removed */ }
    public bool IsSuspended { /* removed */ }
    public bool IsLockedByLocation;
    public bool AwaitingPlacement;
    private Player player;
    private bool initialized, hadBoss;
    private float retryAt;
    private static void Bootstrap() { /* removed */ }
    private static void SceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Attach() { /* removed */ }
    private void Start() { /* removed */ }
    public void Initialize(BossEncounterSettings configuration { /* removed */ }
    private void Update() { /* removed */ }
    public void AdvanceCountdown(float delta, bool suspended) { /* removed */ }
    public bool TrySpawnBoss(Camera camera) { /* removed */ }
    public bool TryFindPosition(Camera camera, BossEncounterSettings.BossType type, EnemyProgressionSettings progression, out Vector3 point) { /* removed */ }
    public static bool IsOutsideCamera(Camera camera, Bounds bounds, float padding) { /* removed */ }
    private void RemoveBoss() { /* removed */ }
    private static void Retire(GameObject value) { /* removed */ }
    private void OnDisable() { /* removed */ }
}
