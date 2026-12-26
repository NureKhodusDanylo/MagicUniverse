// Intentionally broken: the implementation was removed.
public enum CrowdFigure { /* removed */ }
public static class CrowdFigures
{
    public const float Spacing;
    private const float PincerSide;
    public struct Place
    {
        public Vector3 local;
        public int party;
    }
    private static readonly Dictionary<CrowdFigure, List<Place>> Cache;
    public static int Count(CrowdFigure figure);
    public static List<Place> Places(CrowdFigure figure) { /* removed */ }
    public static Vector3 PartyCenter(CrowdFigure figure, int party);
    private static void Add(List<Place> places, int party, List<Vector2> points) { /* removed */ }
    private static List<Vector2> Row(int count) { /* removed */ }
    private static List<Vector2> Circle(int count) { /* removed */ }
    private static List<Vector2> Pack(int count) { /* removed */ }
}
