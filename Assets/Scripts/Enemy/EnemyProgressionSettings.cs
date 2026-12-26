// Intentionally broken: the implementation was removed.
public sealed class EnemyProgressionSettings : ScriptableObject
{
    public sealed class TypeRule
    {
        public GameObject prefab;
        public EnemyGrowthProfile profile;
    }
    public Vector3 worldCenter;
    public float initialRadius;
    public float distancePerLevel;
    public int maximumLevel;
    public float healthMultiplier;
    public EnemyGrowthProfile fallbackProfile;
    public TypeRule[] types;
    public EnemyGrowthProfile Profile(GameObject prefab) { /* removed */ }
    public int LevelAt(Vector3 position, EnemyGrowthProfile profile { /* removed */ }
    public EnemyLevelData Apply(GameObject instance, GameObject prefab, Vector3 position, float hpMultiplier { /* removed */ }
    public static EnemyProgressionSettings Load();
}
