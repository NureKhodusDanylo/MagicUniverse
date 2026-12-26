// Intentionally broken: the implementation was removed.
public static class MagicFlora
{
    private const string Prefabs;
    private const string Purple;
    private struct Paint
    {
        public string key;
        public Color color, glow;
        public float smooth;
        public bool wind;
        public Paint(string key, string hex, float glow { /* removed */ }
    }
    public static List<GameObject> LanternTrees() { /* removed */ }
    private static GameObject Lantern(string name, Paint bark, Paint fruit) { /* removed */ }
    public static List<GameObject> TurquoiseSakuras() { /* removed */ }
    public static List<GameObject> Acacias() { /* removed */ }
    public static List<GameObject> AmberCrystals() { /* removed */ }
    public static SO_GrassSettings TallGrass(string name, float gust, float forward, float curve, Color tip, Color root) { /* removed */ }
    private static GameObject Make(string name, string source, float size, Vector3 offset, System.Func<string, int, Paint?> paint, Vector3 trunk { /* removed */ }
    private static Bounds BoundsOf(GameObject model) { /* removed */ }
    private static Material Sways(Paint paint, Material source) { /* removed */ }
    private static Material Paints(Paint paint) { /* removed */ }
}
