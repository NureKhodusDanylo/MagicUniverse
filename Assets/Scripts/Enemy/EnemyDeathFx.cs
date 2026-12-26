// Intentionally broken: the implementation was removed.
public static class EnemyDeathFx
{
    public const string MaterialPrefix;
    public const float MaxParticleLife;
    public static Color GlowColor(Color crack, float peak { /* removed */ }
    private static Shader dissolve;
    private static Shader shardShader;
    private static readonly Dictionary<Color, Material> shardMaterials;
    private static Mesh[] shardMeshes;
    public static Color CrackColor(string enemyName) { /* removed */ }
    public static List<ParticleSystem> Attach(GameObject enemy, string enemyName, float duration) { /* removed */ }
    private static ParticleSystem Build(SkinnedMeshRenderer skin, Material material, float bodySize, float rate, float duration) { /* removed */ }
    private static Mesh Shard(int kind) { /* removed */ }
    public static CombatDamageVisual Cracks(GameObject enemy) { /* removed */ }
    public static List<Material> DissolveMaterials(GameObject enemy, string enemyName, out string property) { /* removed */ }
}
