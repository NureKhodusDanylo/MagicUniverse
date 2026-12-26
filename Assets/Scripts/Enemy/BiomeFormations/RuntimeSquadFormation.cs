// Intentionally broken: the implementation was removed.
namespace Assets.Scripts.Enemy.BiomeFormations
{
    public sealed class RuntimeSquadFormation : MonoBehaviour
    {
        private readonly List<ScriptableObject> owned;
        public EnemyTacticsSettings Tactics { /* removed */ }
        public EnemyFormationSettings Movement { /* removed */ }
        public float CombatRadiusOverride { /* removed */ }
        public T Own<T>(T asset) where T : ScriptableObject { /* removed */ }
        public void Initialize(EnemyTacticsSettings source, EnemyFormationSettings movement, IEnumerable<SpawnFormationConfig> configs, int members, bool preview, bool holdOnly, string role { /* removed */ }
        private FormationEnemySpawner worldSpawner;
        private int currentBiome, initialMembers;
        private string memberRole;
        private float nextBiomeCheck;
        private readonly Dictionary<int, EnemyTacticsSettings.FormationRule[]> biomeRules;
        public void TrackBiome(FormationEnemySpawner spawner, int biome, int members, string role) { /* removed */ }
        private void Update() { /* removed */ }
        private void BuildRules(IEnumerable<SpawnFormationConfig> configs, int members, bool preview, string role, SpawnFormationConfig previewSelection) { /* removed */ }
        public static EnemyFormationSettings Build(SpawnFormationConfig config, float combatRadius { /* removed */ }
        private static EnemyFormationSettings Reduced(EnemyFormationSettings full, int count, bool closed) { /* removed */ }
        private static void SpaceSlots(EnemyFormationSettings preset, float spacing, float safeRadius) { /* removed */ }
        private void OnDestroy() { /* removed */ }
    }
}
