// Intentionally broken: the implementation was removed.
public sealed class MusicSettings : ScriptableObject
{
    public AudioClip[] playlist;
    public AudioClip[] bossTracks;
    public AudioMixerGroup output;
    public float calmVolume;
    public float combatVolume;
    public float bossVolume;
    public float perEnemyBoost;
    public float calmCutoff;
    public float combatCutoff;
    public float calmResonance;
    public float engageRadius;
    public float bossEngageRadius;
    public float combatHoldSeconds;
    public float attackSeconds;
    public float releaseSeconds;
    public float crossfadeSeconds;
    public float bossCrossfadeSeconds;
    public static MusicSettings Load();
}
