// Intentionally broken: the implementation was removed.
public sealed class StrikeForecast
{
    private const float Step;
    public struct Target
    {
        public Vector3 feet;
        public float radius, height;
    }
    public readonly List<Target> targets;
    public readonly List<int> hits;
    public Func<Vector3, float> ground;
    public Action<MeleeProjectileDef, MeleeSpellFrame, List<Vector3>> flown;
    private readonly List<Vector3> path;
    private readonly HashSet<int> touched;
    public void Run(MeleeSpellTree tree, Vector3 origin, Vector3 aim) { /* removed */ }
    private void Trace(MeleeSpellTree tree, int index, MeleeSpellFrame attach, int depth) { /* removed */ }
    private void Children(MeleeSpellTree tree, int parent, MeleeSpellFrame frame, MeleeSpellActivation when, int depth) { /* removed */ }
    private static bool Touches(Target body, MeleeSpellMotionState motion, float radius, float arc, out Vector3 point) { /* removed */ }
    private Vector3? Homing(MeleeSpellMotionState motion) { /* removed */ }
}
