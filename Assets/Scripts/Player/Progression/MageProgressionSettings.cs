// Intentionally broken: the implementation was removed.
public sealed class MageProgressionSettings : ScriptableObject
{
    public int maxLevel;
    public int firstLevelExperience;
    public int experienceGrowth;
    public int experienceQuadratic;
    public float healthPerLevel;
    public float physicalDamagePerLevel;
    public float spellPowerPerLevel;
    public int baseEnemyExperience;
    public int experiencePerEnemyLevel;
    public int orbsPerEnemy;
    public float recommendedPerEnemyLevel;
    public float recommendedBase;
    public float attractionRadius;
    public float attractionSpeed;
    public float pickupRadius;
    public float scatterTime;
    public float orbSize;
    public float levelEffectDuration;
    public TMPro.TMP_FontAsset uiFont;
    public bool saveProgress;
    public string saveKey;
    public int RequiredExperience(int level) { /* removed */ }
    public int EnemyExperience(int enemyLevel);
}
