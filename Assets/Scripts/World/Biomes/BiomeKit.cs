// Intentionally broken: the implementation was removed.
public static class BiomeKit
{
    public const int Ruby;
    public static readonly string[] Names { /* removed */ }
    public static readonly Color[] Tints { /* removed */ }
    public static int OverrideBiome;
    public static int BiomeAt(Vector3 position);
    public static int LocationAt(Vector3 position);
    public static int LoopAt(Vector3 position);
    public static int LevelAt(Vector3 position) { /* removed */ }
    public static float EnvDamage(Vector3 position);
    private static Player player;
    private static PlayerController mover;
    private static Rigidbody body;
    public static Player MagePlayer { /* removed */ }
    public static Transform Mage;
    public static PlayerController Mover { /* removed */ }
    public static Rigidbody Body { /* removed */ }
    public static bool WindowOpen;
    public static bool PressedE;
    public static float Flat(Vector3 offset);
    public static float MageDistance(Vector3 point);
    public static void Launch(Vector3 velocity) { /* removed */ }
    public static void HurtMage(float damage) { /* removed */ }
    public static void HealMage(float share) { /* removed */ }
    private static readonly List<Enemy> hitList;
    public static int HurtEnemies(Vector3 at, float radius, float damage, string channel) { /* removed */ }
    public static bool Ground(ref Vector3 point) { /* removed */ }
    public static int Hash(int seed, Vector2Int cell, int salt) { /* removed */ }
    private static readonly Dictionary<string, Mesh> meshes;
    private static Mesh Cached(string key, System.Func<Mesh> build) { /* removed */ }
    private static Mesh Faceted(List<Vector3> triangles, Vector3? convexCentre { /* removed */ }
    public static Mesh Frustum(int sides, float top) { /* removed */ }
    public static Mesh Cone(int sides);
    public static Mesh Prism(int sides);
    private static readonly int[] IcoFaces { /* removed */ }
    public static Mesh Rock(int variant) { /* removed */ }
    public static Mesh Ball;
    public static Mesh Bead { /* removed */ }
    public static Mesh Crystal { /* removed */ }
    public static Mesh Disc(int sides) { /* removed */ }
    public static Mesh Flake { /* removed */ }
    public static Transform Drape(Transform parent, string name, Vector3 centre, float radius, Material material, int seed, float lift { /* removed */ }
    private static float Height(Vector3 point, float fallback);
    private sealed class OwnedMesh : MonoBehaviour
    {
        public Mesh mesh;
        private void OnDestroy() { /* removed */ }
    }
    private static int groundLayer;
    public static int GroundLayer;
    public static Transform Walkable(Transform part) { /* removed */ }
    private static Mesh cube;
    public static Mesh Cube { /* removed */ }
    private static readonly Dictionary<Color, Material> matte;
    private static Shader lit, flat;
    private static Shader Lit;
    private static Shader FlatShader;
    public static Material Mat(Color color, float glow { /* removed */ }
    public static Material Glass(Color color, float glow { /* removed */ }
    public static Material Unlit(Color color) { /* removed */ }
    public static Transform Part(Transform parent, string name, Mesh mesh, Vector3 position, Vector3 scale, Material material, Vector3 euler { /* removed */ }
    public static Transform Group(Transform parent, string name, Vector3 position { /* removed */ }
    public static Light Lamp(Transform parent, Vector3 position, Color color, float range, float intensity) { /* removed */ }
    public static TextMeshPro Prompt(Transform parent, float height) { /* removed */ }
    public static void FaceCamera(Transform label) { /* removed */ }
    public static LineRenderer Beam(Transform parent, Color color, float height, float width);
    public static ParticleSystem Loop(Transform parent, string name, Vector3 position, Color color, float rate, float life, Vector2 size, Vector3 velocity, float radius, bool mist { /* removed */ }
    public static void Shatter(Vector3 at, Color color, int count, float speed, float size) { /* removed */ }
    public static void DropShards(Vector3 at, int count, ShardType? type { /* removed */ }
    public static ShardType ElementOf(int biome);
    public static void Toast(HudIcon sign, string title, Color color);
    public static int Reagents(string id);
    public static void AddReagent(string id, int amount;
    public static bool SpendReagent(string id);
}
