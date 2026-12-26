// Intentionally broken: the implementation was removed.
public static class CrowdBalanceReport
{
    private const string Output;
    private const int Players;
    private const float OriginHeight;
    private static readonly CrowdFigure[] Figures { /* removed */ }
    private static readonly string[] Starters { /* removed */ }
    private static IEnumerator<bool> work;
    public static string Progress { /* removed */ }
    public static void Run() { /* removed */ }
    private static void Tick() { /* removed */ }
    private static void Stop() { /* removed */ }
    private sealed class Field
    {
        public Vector3[] at;
        public List<int>[] links;
        public int[] wounds;
        public bool[] dead;
        public int Living { /* removed */ }
        public Field(CrowdFigure figure) { /* removed */ }
        private int Chain(int start, Func<int, bool> keep, List<int> chain) { /* removed */ }
        private readonly List<int> buffer;
        public int Fell(int[] hits, bool[] falls) { /* removed */ }
        public bool Holds(bool[] falls) { /* removed */ }
    }
    private static readonly float[] Distances { /* removed */ }
    private static readonly (float turn, float shift)[] Shake { /* removed */ }
    private static void Strike(StrikeForecast forecast, MeleeSpellTree tree, Field field, Vector3 mage, float yaw, float pitch, int[] hits) { /* removed */ }
    private static int Casts(MeleeSpellTree tree, CrowdFigure figure, int limit) { /* removed */ }
    private static MeleeSpellTree Single(MeleeProjectileItem item) { /* removed */ }
    private static IEnumerable<MeleeSpellTree> Pairs(MeleeProjectileItem parent, MeleeProjectileItem child) { /* removed */ }
    private static string N(float value);
    private static IEnumerator<bool> Work() { /* removed */ }
}
