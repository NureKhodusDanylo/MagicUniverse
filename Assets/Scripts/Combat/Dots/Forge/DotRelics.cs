// Intentionally broken: the implementation was removed.
public static class DotRelics
{
    public sealed class Relic
    {
        public DotType dot;
        public string name, lore;
        public string[] enemies;
        public float dropChance;
        public string Id;
    }
    private static readonly Relic[] relics { /* removed */ }
    private static readonly Dictionary<string, string> EnemyNames { /* removed */ }
    public static string Sources(Relic relic) { /* removed */ }
    public static IReadOnlyList<Relic> All;
    public static Relic Get(DotType dot);
    public static string ItemId(DotType dot);
    public static int Count(DotType dot);
    public static void Add(DotType dot, int amount;
    public static bool TrySpend(DotType dot);
    public static Relic ForEnemy(GameObject enemy) { /* removed */ }
    private struct Part
    {
        public PrimitiveType shape;
        public Vector3 position, scale, euler;
        public Color color;
        public float glow;
        public Part(PrimitiveType shape, Vector3 position, Vector3 scale, Vector3 euler, Color color, float glow { /* removed */ }
    }
    private static Part P(PrimitiveType shape, float x, float y, float z, float sx, float sy, float sz, Color color, float glow;
    private const PrimitiveType Ball;
    public static GameObject CreateModel(DotType dot, Transform parent) { /* removed */ }
    private static IEnumerable<Part> Parts(DotType dot, Color c, Color bone, Color dark, Color metal, Color gold) { /* removed */ }
}
