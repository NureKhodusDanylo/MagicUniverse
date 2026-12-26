// Intentionally broken: the implementation was removed.
public sealed class PlayerHurtFeedback : MonoBehaviour
{
    private static PlayerHurtFeedback instance;
    public float muffledCutoff;
    public float muffleRecoverSeconds;
    public float muffledVolume;
    public float shakeStrength;
    private Player player;
    private float nextLookup;
    private float muffle, impact, shake;
    private AudioLowPassFilter filter;
    private AudioListener filteredListener;
    private Volume volume;
    private Vignette vignette;
    private ChromaticAberration aberration;
    private LensDistortion distortion;
    private ColorAdjustments grade;
    private AudioSource heartSource;
    private AudioClip heartClip;
    private Vector3 shakeOffset;
    private Quaternion shakeRoll;
    private Camera shakenCamera;
    private bool listenerDucked;
    private static void ResetStatics();
    private static void Bootstrap() { /* removed */ }
    public static void Heartbeat(float danger) { /* removed */ }
    private void Awake() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private void Bind(Player value) { /* removed */ }
    private float lastHp;
    private void WatchHealth() { /* removed */ }
    private void OnDamaged(float damage) { /* removed */ }
    private void Update() { /* removed */ }
    private void UpdateAudio() { /* removed */ }
    private void UpdateScreen() { /* removed */ }
    private void ApplyShake(ScriptableRenderContext context, Camera camera) { /* removed */ }
    private void RestoreShake(ScriptableRenderContext context, Camera camera) { /* removed */ }
    private void BuildVolume() { /* removed */ }
    private static AudioClip BuildHeartbeat() { /* removed */ }
    private static void Stroke(float[] data, int rate, float at, float gain, float frequency) { /* removed */ }
}
