// Intentionally broken: the implementation was removed.
namespace Assets.Scripts.Enemy.BiomeFormations
{
    public sealed class BiomeFormationSet
    {
        public int biomeIndex;
        public string biomeName;
        public List<SpawnFormationConfig> formations;
        public List<SquadComposition> squads;
        public SquadComposition PickSquad(System.Random random, int level) { /* removed */ }
        public BiomeFormationSet() { /* removed */ }
        public BiomeFormationSet(int index, string name) { /* removed */ }
        public SpawnFormationConfig PickRandom(System.Random random) { /* removed */ }
    }
}
