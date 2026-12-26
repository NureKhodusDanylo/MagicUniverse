// Intentionally broken: the implementation was removed.
public static class BiomeEnvironmentSetup
{
    private const string SP;
    private const string Env;
    private const string GrassRoot;
    private const string Styles;
    public static void Apply() { /* removed */ }
    public static void Configure(GenerateEnvironmental g) { /* removed */ }
    private static void MarkFarVisible(BiomeSettings biome) { /* removed */ }
    private static Tier T(string name, List<GameObject> prefabs, float density, int groupMin, int groupMax, float groupRadius, float spacing, float scaleMin, float scaleMax, float align { /* removed */ }
    private static Tier Tint(Tier tier, Color color, float hueJitter) { /* removed */ }
    private static Tier Around(Tier tier, int anchorTier, float minDistance, float maxDistance) { /* removed */ }
    private static void Grass(BiomeSettings b, SO_GrassSettings style, float density, float height, float width, float hueShift, Vector2 sat, Vector2 val, float flowers, float flowerHue, float flowerSat, float magic) { /* removed */ }
    private static SO_GrassSettings Style(string name, SO_GrassSettings template, Material material, int blades, int segments, float radius, float forward, float curve, float bottom, float minW, float maxW, float maxH, float wind) { /* removed */ }
    private static Material CrystalGrassMaterial(Material source) { /* removed */ }
    private static List<GameObject> P(params string[] paths) { /* removed */ }
    private static List<GameObject> Range(string prefix, int first, int last, params string[] extra) { /* removed */ }
}
