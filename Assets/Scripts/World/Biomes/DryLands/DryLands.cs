// Intentionally broken: the implementation was removed.
public static class DryLands
{
    public enum Kind { /* removed */ }
    public sealed class Place
    {
        public Kind kind;
        public Vector2Int cell;
        public Vector2 at;
        public float yaw;
        public float radius;
        public float ground;
        public int seed;
    }
    public const float Cell;
    private const float Bank;
    private const int Seed;
    private static readonly Kind[] Desert { /* removed */ }
    private static readonly Place Nothing;
    private static readonly ConcurrentDictionary<Vector2Int, Place> places;
    private static TerrainNoise noise;
    private static bool ready;
    private static Vector2 origin;
    private static float metres;
    private static void ResetStatics() { /* removed */ }
    public static void Prepare(TerrainNoise land, Vector3 terrainPosition, Vector3 terrainSize, int chunkX, int chunkZ, int samples) { /* removed */ }
    public static float Inside(float x, float z, int biome, float soft) { /* removed */ }
    public static Place In(Vector2Int cell) { /* removed */ }
    public static Vector2Int CellOf(float x, float z);
    private static int Mod(int value, int by);
    private static Place Settle(Vector2Int cell) { /* removed */ }
    private static float RadiusOf(Kind kind) { /* removed */ }
    public static bool HasPond(Kind kind);
    private static float BareRadius(Kind kind) { /* removed */ }
    private static Place Around(float x, float z, float margin, out float distance) { /* removed */ }
    public static bool KeepsClear(float x, float z, float margin;
    public static bool IsBare(float x, float z) { /* removed */ }
    public static Vector3 Outside(Vector3 spot, float margin) { /* removed */ }
    public static float Shape(float sampleX, float sampleZ, float raw) { /* removed */ }
    private static float Rolled(float x, float z) { /* removed */ }
    private static float Dunes(float x, float z, float raw, float amount) { /* removed */ }
}
