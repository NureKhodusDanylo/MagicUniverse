// Intentionally broken: the implementation was removed.
public sealed class AmberBiome : MonoBehaviour
{
    public const int Biome;
    public static readonly Color Sand;
    private const float FirstStorm;
    public static bool Here { /* removed */ }
    public static AmberBiome Instance { /* removed */ }
    public static Tornado Storm;
    private Tornado storm;
    private Transform mage;
    private float nextStorm;
    private static void ResetStatics() { /* removed */ }
    private static void RegisterSceneBinding() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Bootstrap() { /* removed */ }
    private void OnEnable();
    private void OnDisable() { /* removed */ }
    public static bool InAmber(Vector3 point) { /* removed */ }
    private void Update() { /* removed */ }
    public void Ended(Tornado finished) { /* removed */ }
    public Vector3? Ahead(float distance, float spread) { /* removed */ }
    public Tornado Summon(Vector3? spot) { /* removed */ }
}
