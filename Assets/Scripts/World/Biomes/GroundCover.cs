// Intentionally broken: the implementation was removed.
public static class GroundCover
{
    public enum Land { /* removed */ }
    private struct Ask
    {
        public Vector2 band;
        public float amount;
        public Color color;
    }
    private static readonly int BandId;
    private static readonly int[] LandBandIds { /* removed */ }
    private static readonly int[] LandColorIds { /* removed */ }
    private static readonly int ShoreId;
    private static readonly Dictionary<object, Ask> asks;
    private static Material ground, source;
    private static readonly Ask[] lands;
    private static Vector4 shore;
    private static Color sand;
    private static void ResetStatics() { /* removed */ }
    public static void Set(object owner, Vector2 band, float amount, Color color) { /* removed */ }
    public static void SetLand(Land land, Vector2 band, Color color, float amount) { /* removed */ }
    public static void SetShore(Vector4 centreRadiusLevel, Color color) { /* removed */ }
    public static void ReleaseLand(Land land) { /* removed */ }
    private static bool AnyLand { /* removed */ }
    public static void Release(object owner) { /* removed */ }
    private static void Restore() { /* removed */ }
    private static void Apply() { /* removed */ }
}
