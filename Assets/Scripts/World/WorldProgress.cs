// Intentionally broken: the implementation was removed.
public static class WorldProgress
{
    public static bool Active { /* removed */ }
    public static int CurrentLocation { /* removed */ }
    public static int DeepestLocation { /* removed */ }
    public static int Wave { /* removed */ }
    public static int BossTimerLocation { /* removed */ }
    public static bool BossTimerUnlocked;
    public static event Action<int, int, bool> LocationEntered;
    public static event Action<int, int> WaveStarted;
    private static readonly System.Collections.Generic.Dictionary<int, float> pacified;
    public static int WaveLocation { /* removed */ }
    public static bool LastEntryStartedWave { /* removed */ }
    public static event Action<int> LocationPacified;
    public static bool IsPacified(int location);
    public static float PacifiedSince(int location);
    public static void Pacify(int location) { /* removed */ }
    private static void ResetStatics() { /* removed */ }
    public static void Begin(int location, int bossTimerLocation) { /* removed */ }
    public static void End();
    public const float ReturnSeconds;
    private static readonly System.Collections.Generic.Dictionary<int, float> leftAt;
    public static bool Enter(int location, int biome, int firstWaveLocation, bool waveSpent { /* removed */ }
}
