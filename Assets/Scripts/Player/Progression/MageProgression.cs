// Intentionally broken: the implementation was removed.
public sealed class MageProgression : MonoBehaviour
{
    private MageProgressionSettings settings;
    private int level;
    private int experience;
    public static MageProgression Active { /* removed */ }
    public MageProgressionSettings Settings;
    public Player Player { /* removed */ }
    public int Level;
    public int Experience;
    public bool IsMaxLevel;
    public int RequiredExperience;
    public float Progress;
    public float PhysicalDamageBonus;
    public float HealthBonus;
    public float SpellDamageMultiplier;
    public event Action Changed;
    public event Action<int, int> LevelIncreased;
    private bool initialized, dirty, ownsSettings;
    private float saveAt;
    private sealed class SaveData
    {
        public int level;
        public int experience;
    }
    private static void ResetStatics() { /* removed */ }
    private static void Bootstrap() { /* removed */ }
    private static void SceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Attach() { /* removed */ }
    private void Awake();
    public void Initialize(MageProgressionSettings configuration { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void Update() { /* removed */ }
    private void OnApplicationPause(bool paused) { /* removed */ }
    private void OnApplicationQuit();
    public void Save() { /* removed */ }
    public void ResetProgress() { /* removed */ }
    public static void EraseSave() { /* removed */ }
    public void AddExperience(int amount) { /* removed */ }
    private void ApplyStats() { /* removed */ }
    private void OnEnemyDefeated(Enemy enemy) { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
