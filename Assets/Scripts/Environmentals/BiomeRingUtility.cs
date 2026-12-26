// Intentionally broken: the implementation was removed.
public static class BiomeRingUtility
{
    public const int Count;
    private static readonly float[] Starts { /* removed */ }
    private static readonly float[] Ends { /* removed */ }
    private static readonly Vector4[] Profiles { /* removed */ }
    public static Vector2 Band(int index);
    public static int GetIndex(float hue) { /* removed */ }
    public static int BordersBetween(float from, float to) { /* removed */ }
    public static float GetBoundaryFeather(float ringDensity) { /* removed */ }
    public static float GetRegionBlend(float hue, float ringDensity, out int first, out int second) { /* removed */ }
    public static Vector4 GetTerrainProfile(float hue, float ringDensity) { /* removed */ }
    public static Vector4 GetTerrainProfile(int index);
}
