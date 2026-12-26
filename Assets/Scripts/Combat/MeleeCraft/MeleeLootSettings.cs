// Intentionally broken: the implementation was removed.
public sealed class MeleeLootSettings : ScriptableObject
{
    public float enemyDropChance;
    public float dropChancePerLevel;
    public float maxEnemyDropChance;
    public float luckPerLevel;
    public float maxEnemyLuck;
    public float eliteLuck;
    public float bossDropChance;
    public int bossDropCount;
    public float bossLuck;
    public float crowdCleanChance;
    public float crowdChance;
    public int crowdPity;
    public float crowdCleanLuck;
    public float chestCellSize;
    public float chestCellChance;
    public float chestRadius;
    public float chestMinDistance;
    public int maxLiveChests;
    public int chestMinItems;
    public int chestMaxItems;
    public float chestItemChance;
    public float chestLuck;
    public float chestLuckPerCycle;
    public float ornateChestChance;
    public int ornateBonusItems;
    public float ornateLuck;
    public const float MaxLuck;
    private static MeleeLootSettings cached;
    public static MeleeLootSettings Load() { /* removed */ }
    public float EnemyDropChance(int level);
    public float EnemyLuck(int level, bool elite;
    public MeleeProjectileItem RollEnemyDrop(int level, bool elite;
    public MeleeProjectileItem RollEnemyDrop(int level, bool elite, Vector3 position);
    public float ChestLuck(bool ornate, Vector3 position);
    public MeleeProjectileItem[] RollChest(bool ornate, int seed, Vector3 position) { /* removed */ }
}
