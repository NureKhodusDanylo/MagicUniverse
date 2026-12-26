// Intentionally broken: the implementation was removed.
public sealed class Campfire : MonoBehaviour
{
    public const float WarmRadius;
    private static readonly Color Flame;
    public static float ThawStepSecondsOverride;
    private static void ResetStatics() { /* removed */ }
    public bool Lit { /* removed */ }
    public Vector2Int Cell { /* removed */ }
    public System.Action<Campfire> Ignited;
    private Transform flame, ember;
    private GameObject litOnly;
    private ParticleSystem wisp;
    private GameObject[] thaw;
    private float litAt;
    private Light lamp;
    private float nextSparks;
    private static Material heatMaterial;
    private static Texture2D heatTexture;
    public static Campfire Build(Transform parent, Vector3 at, Vector2Int cell, int seed, bool lit) { /* removed */ }
    private void Compose(System.Random rng) { /* removed */ }
    private static void Tongue(Transform parent, Vector3 at, Vector3 size, Material material, float yaw, float speed) { /* removed */ }
    private sealed class Lick : MonoBehaviour
    {
        public float speed;
        private Vector3 size;
        private float seed, yaw;
        private void Start() { /* removed */ }
        private void Update() { /* removed */ }
    }
    private static Material HeatMaterial { /* removed */ }
    private static Texture2D HeatTexture { /* removed */ }
    public void Ignite(bool quiet { /* removed */ }
    public bool Warms(Vector3 point);
    private void Update() { /* removed */ }
}
