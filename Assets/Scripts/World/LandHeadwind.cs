// Intentionally broken: the implementation was removed.
public sealed class LandHeadwind : MonoBehaviour
{
    public const int From;
    public const float Reach;
    public const float BorderDrift;
    public const float GatherSeconds;
    private const float WarnEvery;
    public static float Power { /* removed */ }
    public static float Strength { /* removed */ }
    public static float Gust { /* removed */ }
    public static float GustHit { /* removed */ }
    public static float Factor { /* removed */ }
    public static float Drift { /* removed */ }
    public static Vector3 Axis { /* removed */ }
    public static int Facing { /* removed */ }
    public static float Gathering { /* removed */ }
    public static float BrokenAt { /* removed */ }
    public static event Action<int> Broken;
    private bool riding;
    private float rideFrom, warnedAt;
    private int warnedLocation;
    private static void ResetStatics() { /* removed */ }
    private static void Clear() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void Update() { /* removed */ }
    private static float Measure(Transform mage) { /* removed */ }
    private void Gather() { /* removed */ }
    private void Break() { /* removed */ }
    private void Blow(bool blowing) { /* removed */ }
    private bool HoldRides(Rigidbody body, Transform mage, Vector3 axis, float speedOut) { /* removed */ }
    private void Warn(Transform mage) { /* removed */ }
    private static Vector3 Flat(Vector3 v) { /* removed */ }
}
