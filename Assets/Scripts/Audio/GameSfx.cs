// Intentionally broken: the implementation was removed.
public sealed class GameSfx : MonoBehaviour
{
    private sealed class Tune
    {
        public float volume;
        public int voices;
        public bool ui;
    }
    private static readonly Dictionary<string, Tune> Tunes { /* removed */ }
    private static readonly Tune Default;
    private const int PoolSize;
    private static GameSfx instance;
    private readonly Dictionary<string, AudioClip[]> library;
    private readonly Dictionary<string, int> lastVariant;
    private readonly Dictionary<string, float> lastPlayed;
    private readonly Dictionary<string, List<AudioSource>> playing;
    private readonly List<AudioSource> pool;
    private readonly Dictionary<AudioSource, (float volume, bool ui)> levels;
    public static GameSfx Instance { /* removed */ }
    private static void Bootstrap();
    private void Awake() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    public static bool Has(string id);
    public static void Reload() { /* removed */ }
    public static AudioSource Play(string id, float volume;
    public static AudioSource PlayAt(string id, Vector3 position, float volume;
    public static AudioSource StartLoop(string id, Vector3 position, float volume;
    public static void StopLoop(AudioSource source) { /* removed */ }
    private AudioSource Launch(string id, Vector3? position, float volume, float pitch, bool loop) { /* removed */ }
    private static bool IsVariant(AudioClip clip, AudioClip[] clips) { /* removed */ }
    private AudioSource FreeVoice() { /* removed */ }
    private static float Remaining(AudioSource s);
    private Transform listenerTransform;
    private Transform Listener() { /* removed */ }
    private void ApplyVolumes() { /* removed */ }
}
