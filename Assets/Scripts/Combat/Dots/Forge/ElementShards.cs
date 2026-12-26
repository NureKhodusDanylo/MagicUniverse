// Intentionally broken: the implementation was removed.
public static class ElementShards
{
    public sealed class Element
    {
        public ShardType type;
        public string name, form;
        public Color color;
        public int[] biomes;
        public DotType[] dots;
        public string Hex;
    }
    public const int FormShardCost;
    public const float NativeChance;
    public static readonly string[] BiomeNames { /* removed */ }
    private static readonly Element[] elements { /* removed */ }
    private static readonly Dictionary<ShardType, Material> materials;
    public static IReadOnlyList<Element> All;
    public static Element Get(ShardType type);
    public static Element OfDot(DotType dot) { /* removed */ }
    public static Element OfBiome(int biome) { /* removed */ }
    public static ShardType Roll(Vector3 position) { /* removed */ }
    public static Mesh Mesh(ShardType type);
    public static Material Material(ShardType type) { /* removed */ }
    private static readonly Dictionary<Color, Material> glows;
    public static Material Glow(Color color, float emission) { /* removed */ }
    public static GameObject CreateVisual(ShardType type, Transform parent, int layer { /* removed */ }
    private static void AddGlow(Transform root, Color color) { /* removed */ }
    public static void Normalize(Transform target, Renderer renderer, float size) { /* removed */ }
}
public static class WorldBiome
{
    public static int At(Vector3 position) { /* removed */ }
}
