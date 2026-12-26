// Intentionally broken: the implementation was removed.
public sealed class AirFlight : MonoBehaviour
{
    public const float Height;
    private const float CrouchSeconds;
    private const float ApexSpeed;
    private const float SinkGravity;
    private const float FallSpeed;
    private const float Pivot;
    public static bool Active { /* removed */ }
    private static AirFlight instance;
    private enum Phase { /* removed */ }
    private Phase phase;
    private float phaseAt, flightAt, riseSeconds;
    private PlayerController mover;
    private Rigidbody body;
    private Transform model;
    private float spin, pitch, roll, squashY;
    private Vector3 lean;
    private static void ResetStatics() { /* removed */ }
    private void Awake();
    private void OnDisable() { /* removed */ }
    public static void Begin(AirTrap trap) { /* removed */ }
    private void Enter(Phase next) { /* removed */ }
    private float PhaseAge;
    private IEnumerator Fly(AirTrap trap) { /* removed */ }
    private void Place(Transform mage, Vector3 position) { /* removed */ }
    private Vector3 ModelForward() { /* removed */ }
    private void TurnModelTo(Quaternion facing, float rate) { /* removed */ }
    private void Finish() { /* removed */ }
    private Animator animator;
    private HumanPoseHandler poseHandler;
    private HumanPose pose;
    private float poseWeight;
    private readonly float[] poseMix;
    private const int Poses;
    private static int[] muscles;
    private static float[][] poseValues;
    private static float[] flailAmount, flailBeat;
    private void FindModel() { /* removed */ }
    private static void BuildPoses() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private ParticleSystem streaks;
    private void EnsureFx() { /* removed */ }
    private CinemachineVirtualCamera rig;
    private CinemachineBrain brain;
    private CinemachineVirtualCameraBase freeLook;
    private CinemachineVirtualCameraBase.StandbyUpdateMode freeLookStandby;
    private CinemachineBlendDefinition brainBlend;
    private int restoreBlendIn;
    private Vector3 startPosition, follow, followVelocity, look, lookVelocity;
    private Quaternion startRotation;
    private float surface;
    private float startFov, cameraAt, yaw, distance, lift, fov, distanceVelocity, liftVelocity, fovVelocity, back, shake, reach;
    private static int ViewBlockers;
    private void StartCamera(AirTrap trap) { /* removed */ }
    private void Cut() { /* removed */ }
    private void Update() { /* removed */ }
    private void UpdateCamera(float dt) { /* removed */ }
    private static float Grounding(Vector3 point) { /* removed */ }
}
