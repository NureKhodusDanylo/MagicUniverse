// Intentionally broken: the implementation was removed.
public static class ReaperReap
{
    public const string ClipPath;
    private const string Folder;
    private static readonly string[] ArmBones { /* removed */ }
    private const float WhirlIn;
    private const float SlamIn;
    private const float HaftDip;
    private const float FramesPerSecond;
    public static void BakeAll(Animator animator, AnimatorStateMachine machine, string idleState, string runState, string attackState) { /* removed */ }
    public const string ComboPath;
    public const float ChopStart;
    private struct Pose
    {
        public float time;
        public Vector3 grip, haft, blade;
        public Pose(float time, Vector3 grip, Vector3 haft, Vector3 blade) { /* removed */ }
    }
    private static readonly Pose[] Combo { /* removed */ }
    private static AnimationClip BakeCombo(Animator animator, AnimationClip idle, float length, string path) { /* removed */ }
    private static void WriteRotations(AnimationClip clip, Animator animator, Dictionary<string, Transform> bones, string[] names, Dictionary<string, List<Quaternion>> keys, float length, int frames) { /* removed */ }
    private static AnimationClip SaveClip(AnimationClip clip, string path) { /* removed */ }
    private static float GripRoll(Animator animator, AnimationClip idle) { /* removed */ }
    private static AnimationClip Bake(Animator animator, AnimationClip source, string path, float roll, bool reap) { /* removed */ }
    private static void Sample(Animator animator, AnimationClip clip, float time) { /* removed */ }
    private static float Window(float t, float rise, float full, float fade, float end) { /* removed */ }
    private static void Reach(Transform upper, Transform lower, Transform end, Vector3 target, float weight) { /* removed */ }
    private static Vector3 Flat(Vector3 v) { /* removed */ }
}
