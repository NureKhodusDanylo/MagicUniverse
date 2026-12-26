// Intentionally broken: the implementation was removed.
public static class TurquoiseLagoon
{
    public static readonly Vector2 Basin;
    public const float BasinRadius;
    public static readonly Vector2 Wake;
    public static readonly Vector2 Tower;
    public const float TerraceRadius;
    public static readonly Vector2 Well;
    private static float wellTop;
    public const float Reach;
    private const float ShapedWithin;
    public const float Deepest;
    public const float BeachWidth;
    public static float WaterLevel { /* removed */ }
    public static bool Ready { /* removed */ }
    private static Vector2 origin;
    private static float metres;
    private static readonly List<Vector3> reserved;
    private static void ResetStatics() { /* removed */ }
    public static void Prepare(TerrainNoise noise, Vector3 terrainPosition, Vector3 terrainSize, int chunkX, int chunkZ, int samples) { /* removed */ }
    public static float Shape(float sampleX, float sampleZ, float raw) { /* removed */ }
    public static bool Near(float x, float z, float margin { /* removed */ }
    public static float Inland(float x, float z);
    public static bool IsWater(float x, float z);
    public static bool IsBare(float x, float z);
    public static bool KeepsClear(float x, float z) { /* removed */ }
    public static bool IsReserved(float x, float z, float margin { /* removed */ }
    public static void Reserve(float x, float z, float radius) { /* removed */ }
    private static float Circle(float x, float z, float cx, float cz, float radius) { /* removed */ }
    private static float Causeway(float x, float z, float ax, float az, float bx, float bz, float radius) { /* removed */ }
    private static float Join(float a, float b, float soft) { /* removed */ }
    private static float Noise(float x, float z, float scale, float shift);
    private static float Land(float x, float z, out float mainland) { /* removed */ }
    private static float Profile(float x, float z) { /* removed */ }
    private static float Relief(float x, float z) { /* removed */ }
    private static float Terrace(float height, float x, float z, Vector2 at, float radius, float top, float bank);
    private static float Smooth(float t);
}
