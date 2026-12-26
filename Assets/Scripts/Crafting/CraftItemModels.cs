// Intentionally broken: the implementation was removed.
public static class CraftItemModels
{
    private static readonly Color Gold;
    private const float HeadShare;
    public static GameObject Create(CraftItem item, Transform parent);
    public static GameObject Create(string itemId, string displayName, Transform parent) { /* removed */ }
    private static GameObject Plant(HerbCatalog.Herb herb, Transform parent) { /* removed */ }
    public static bool Knows(string itemId, string displayName) { /* removed */ }
    private static bool Fill(Kit kit, string id, string key) { /* removed */ }
    private static bool TryElement(string name, out ShardType type) { /* removed */ }
    private static GameObject Shard(ShardType type, Transform parent) { /* removed */ }
    private static GameObject Staff(string id, Transform parent) { /* removed */ }
    private static void Stone(Kit kit, string key) { /* removed */ }
    private static void RawGem(Kit kit, string key) { /* removed */ }
    private static void Essence(Kit kit, string key) { /* removed */ }
    private static void Dust(Kit kit) { /* removed */ }
    private static void Form(Kit kit, ShardType type) { /* removed */ }
    private static void Amulet(Kit kit, string id) { /* removed */ }
    private static void Potion(Kit kit, string key) { /* removed */ }
    private static void Herb(Kit kit, string key) { /* removed */ }
    private static void Vial(Kit kit) { /* removed */ }
    private static void Water(Kit kit) { /* removed */ }
    private static void Honey(Kit kit) { /* removed */ }
    private static void WindShard(Kit kit) { /* removed */ }
    private static void Root(Kit kit) { /* removed */ }
    private static void MagmaLeaf(Kit kit) { /* removed */ }
    private static void Ash(Kit kit) { /* removed */ }
    private static void Spore(Kit kit) { /* removed */ }
    private static void Shroom(Kit kit) { /* removed */ }
    private sealed class Kit
    {
        private const float GlowScale;
        private readonly List<(Color color, float glow, List<Vector3> triangles)> parts;
        private List<Vector3> Paint(Color color, float glow) { /* removed */ }
        public void Lathe(Color color, float glow, Vector3[] profile, int sides, Vector3 position, Vector3 euler, Vector3 scale, float turn { /* removed */ }
        public void Gem(Color color, float glow, Vector3 position, Vector3 euler, float radius) { /* removed */ }
        public void Crystal(Color color, float glow, Vector3 position, Vector3 euler, float radius, float height, int sides) { /* removed */ }
        public void Orb(Color color, float glow, Vector3 position, float radius, int sides, Vector3? scale { /* removed */ }
        public void Ring(Color color, float glow, Vector3 position, Vector3 euler, float radius, float thickness) { /* removed */ }
        public void Flame(Color color, float glow, Vector3 position, Vector3 euler, float radius, float height) { /* removed */ }
        public void Leaf(Color color, float glow, Vector3 position, Vector3 euler, float width, float length) { /* removed */ }
        public void Droplet(Color color, float glow, Vector3 position, Vector3 euler, float radius) { /* removed */ }
        public void Bolt(Color color, float glow, Vector3 position, float height) { /* removed */ }
        public void Flask(Color brew, Vector3 position, float size) { /* removed */ }
        public void ConeFlask(Color brew, Vector3 position) { /* removed */ }
        public GameObject Build(string name, Transform parent) { /* removed */ }
        private static void Quad(List<Vector3> list, Vector3 a, Vector3 b, Vector3 c, Vector3 d) { /* removed */ }
        private static void Tri(List<Vector3> list, Vector3 a, Vector3 b, Vector3 c) { /* removed */ }
    }
}
