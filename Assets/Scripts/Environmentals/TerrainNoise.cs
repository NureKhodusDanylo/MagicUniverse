// Intentionally broken: the implementation was removed.
public class TerrainNoise : MonoBehaviour, IInitializable
{
    public float scale;
    public float heightMultiplier;
    public int terrainWidth;
    public int terrainHeight;
    public Vector2 offsetRange;
    public float hillsScale;
    public float hillsHeight;
    public float warpStrength;
    public float ridgeScale;
    public float ridgeHeight;
    public float ridgeCoverage;
    public float terraceStep;
    public float terraceStrength;
    public static float GlobalXOffset;
    public static float GlobalYOffset;
    public static bool OffsetsInitialized;
    public float MaxHeight;
    public void Init() { /* removed */ }
    public void InitWithGridCoordinates(int chunkGridX, int chunkGridZ) { /* removed */ }
    public IEnumerator InitWithGridCoordinatesAsync(int chunkGridX, int chunkGridZ) { /* removed */ }
    private void EnsureOffsets() { /* removed */ }
    private float[,] ComputeHeights(int chunkGridX, int chunkGridZ, int res, float sizeY) { /* removed */ }
    public float SampleHeight(float globalX, float globalZ);
    public float SampleRaw(float globalX, float globalZ) { /* removed */ }
    private static float Fbm(float x, float y, int octaves) { /* removed */ }
    private static float Ridged(float x, float y, int octaves) { /* removed */ }
}
