// Intentionally broken: the implementation was removed.
public sealed class FloatPose
{
    private static int[] muscles;
    private static float[] hang;
    private static bool[] arm;
    private static int legLead, kneeLead, legOther, kneeOther, armLeft, armRight;
    private readonly Animator animator;
    private readonly HumanPoseHandler handler;
    private HumanPose pose;
    private readonly float seed;
    private float weight, tilt, bank;
    public FloatPose(Animator animator) { /* removed */ }
    public static Animator Find(Component character) { /* removed */ }
    public void Dispose();
    public float Weight;
    private static void Build() { /* removed */ }
    public void Apply(bool on, Transform model, Vector3 velocity, float dt) { /* removed */ }
}
