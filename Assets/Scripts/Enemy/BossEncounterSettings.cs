// Intentionally broken: the implementation was removed.
public sealed class BossEncounterSettings : ScriptableObject
{
    public sealed class BossType
    {
        public string displayName;
        public GameObject prefab;
        public int firstEncounter;
        public float weight;
        public float healthMultiplier;
        public float damageMultiplier;
        public float speedMultiplier;
        public float sizeMultiplier;
        public float experienceMultiplier;
        public float bodyRadius;
        public float bodyHeight;
    }
    public bool encountersEnabled;
    public float firstBossDelay;
    public float interval;
    public float retryInterval;
    public float minimumDistance;
    public float maximumDistance;
    public int placementAttempts;
    public float offscreenPadding;
    public float maximumSlope;
    public float groundOffset;
    public LayerMask groundLayers;
    public LayerMask blockingLayers;
    public bool surfaceOnly;
    public float surfaceMinimumY;
    public EnemyProgressionSettings progression;
    public TMP_FontAsset uiFont;
    public float warningSeconds;
    public BossType[] bosses;
    public BossType Choose(int encounter) { /* removed */ }
    private static bool Eligible(BossType boss, int encounter);
}
