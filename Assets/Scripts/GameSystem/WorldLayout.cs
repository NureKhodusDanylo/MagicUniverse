// Intentionally broken: the implementation was removed.
public static class WorldLayout
{
    public const float BiomeScale;
    public const float BaseRingDensity;
    public const float RingDensity;
    public const float BiomeTime;
    public const float CycleLength;
    public static readonly Vector3 Center;
    public static float DistanceFromCenter(Vector3 position);
    public static float Remoteness(Vector3 position);
    public static float HueAt(Vector3 position);
    private static float UnwrappedHue(float distance);
    public static int LocationIndex(Vector3 position) { /* removed */ }
}
