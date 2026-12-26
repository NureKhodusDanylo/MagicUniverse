// Intentionally broken: the implementation was removed.
namespace Assets.Scripts.Enemy.BiomeFormations
{
    public sealed class BiomeFormationDatabase : ScriptableObject
    {
        public static readonly string[] BiomeNames { /* removed */ }
        public BiomeFormationSet[] biomes;
        public BiomeFormationSet GetBiomeSet(int biomeIndex) { /* removed */ }
        private void OnEnable() { /* removed */ }
        public void EnsureInitialized() { /* removed */ }
        public static BiomeFormationDatabase CreateDefaultDatabase() { /* removed */ }
    }
}
