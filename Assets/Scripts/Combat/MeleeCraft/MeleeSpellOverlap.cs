// Intentionally broken: the implementation was removed.
public static class MeleeSpellOverlap
{
    public const float Cell;
    private const float Step;
    private static readonly float[] FreeDistances { /* removed */ }
    public sealed class Result
    {
        public readonly List<(int a, int b)> pairs;
        public bool[] overlapping;
        public int With(int index) { /* removed */ }
        public int Partner(int index) { /* removed */ }
    }
    public static Result Check(MeleeSpellTree tree) { /* removed */ }
    public static int PairsWith(MeleeSpellTree tree, int index);
    public static bool PlaceFree(MeleeSpellTree tree, int index) { /* removed */ }
    private static List<Vector3> Simulate(MeleeProjectileDef def, MeleeSpellFrame from, out MeleeSpellFrame end, out float life) { /* removed */ }
    private static bool Overlap(List<Vector3> a, float startA, List<Vector3> b, float startB) { /* removed */ }
}
