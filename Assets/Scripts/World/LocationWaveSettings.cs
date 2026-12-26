// Intentionally broken: the implementation was removed.
public sealed class LocationWaveSettings : ScriptableObject
{
    public sealed class LaneSquad
    {
        public int lane;
        public int count;
        public float delay;
        public float distanceOffset;
    }
    public sealed class Pattern
    {
        public string name;
        public float weight;
        public int minimumLocation;
        public LaneSquad[] squads;
    }
    public enum FrontMode { /* removed */ }
    public int safeLocations;
    public int bossTimerLocation;
    public bool clearEnemiesInSafeZone;
    public float safeZoneClearDelay;
    public const int PatternGrid;
    public int laneCount;
    public FrontMode front;
    public float spawnDistance;
    public int columnWidth;
    public float rowSpacing;
    public float rankSpacing;
    public float marchUntil;
    public float marchSpeed;
    public float pursuitDistance;
    public float deadSquadCleanup;
    public float ambientInterval;
    public float ambientRateGrowth;
    public Vector2Int ambientSquadSize;
    public int ambientMaxAlive;
    public float ambientMaxAlivePerLocation;
    public float waveStartDelay;
    public int pulsesPerWave;
    public float extraPulsesPerLocation;
    public float pulseInterval;
    public float earlyPulseFraction;
    public float firstLocationCount;
    public float countGrowthPerLocation;
    public int waveMaxAlive;
    public float waveMaxAlivePerLocation;
    public Pattern[] patterns;
    public float assaultAfter;
    public float assaultAttackFraction;
    public Vector2 initialDelay;
    public float minimumShapeHold;
    public float assemblyTimeout;
    public float formationAttackFraction;
    public float transitionTime;
    public TMP_FontAsset bannerFont;
    public float bannerDuration;
    public float AmbientInterval(int location);
    public int AmbientMaxAlive(int location);
    public int PulsesFor(int location);
    public float CountScale(int location);
    public float AmbientCountScale(int location);
    public int WaveMaxAlive(int location);
    public Pattern PickPattern(int location, System.Random random, Pattern previous) { /* removed */ }
    private static bool Valid(Pattern pattern, int location, Pattern previous);
    public static LocationWaveSettings Load() { /* removed */ }
    private static LaneSquad L(int lane, int count, float delay { /* removed */ }
    private static LaneSquad[] Wedge(int tip, int halfWidth, int tipCount, int wingCount, float delay { /* removed */ }
    private static LaneSquad[] Ring(int step, int count, Func<int, float> delay { /* removed */ }
    private static int Wrap(int lane);
    private static LaneSquad[] Shift(LaneSquad[] squads, int lanes) { /* removed */ }
    private static LaneSquad[] Join(params LaneSquad[][] parts) { /* removed */ }
    public static Pattern[] DefaultPatterns() { /* removed */ }
}
