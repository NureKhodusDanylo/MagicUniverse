// Intentionally broken: the implementation was removed.
namespace Assets.Scripts.Enemy.BiomeFormations
{
    public enum SquadBand { /* removed */ }
    public sealed class SquadMember
    {
        public GameObject prefab;
        public Vector2Int count;
        public SquadBand band;
        public string archetype;
    }
    public sealed class SquadComposition
    {
        public string squadName;
        public string idea;
        public float weight;
        public int minimumLevel;
        public List<SquadMember> members;
        public float innerRadius;
        public float outerRadius;
        public float outerOrbit;
        public int MaximumCount { /* removed */ }
    }
}
