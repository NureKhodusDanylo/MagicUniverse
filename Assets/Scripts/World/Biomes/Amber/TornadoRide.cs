// Intentionally broken: the implementation was removed.
public sealed class TornadoRide : MonoBehaviour
{
    private const float SpinSeconds;
    public static bool Active { /* removed */ }
    private static TornadoRide instance;
    private enum Phase { /* removed */ }
    private Phase phase;
    private float phaseAt, immuneUntil;
    private Tornado storm;
    private PlayerController mover;
    private Rigidbody body;
    private GravityFixer weight;
    private Transform model;
    private Quaternion modelRotation;
    private bool hadGravity, eyeToast;
    private static void ResetStatics() { /* removed */ }
    private void Awake();
    private void OnDisable() { /* removed */ }
    public static bool Inside(Tornado tornado);
    public static bool InEye(Tornado tornado);
    public static float EyeLevel(Tornado tornado);
    private void Enter(Phase next) { /* removed */ }
    private float Age;
    private void Update() { /* removed */ }
    private void FixedUpdate() { /* removed */ }
    private IEnumerator Ride(Tornado tornado) { /* removed */ }
    private Vector3 lastPlace, flightDir;
    private float tumblePitch, tumbleRoll, tumbleWeight;
    private Animator flailAnimator;
    private HumanPoseHandler flailHandler;
    private HumanPose flailPose;
    private static int[] flailMuscles;
    private static float[] flailRest, flailAmount, flailBeat;
    private void Track(Vector3 position, float dt) { /* removed */ }
    private void ShowTumble() { /* removed */ }
    private static void BuildFlail() { /* removed */ }
    private static Vector3 Way(float degrees);
    private void Place(Transform mage, Vector3 position) { /* removed */ }
    private void HoldInEye(float dt) { /* removed */ }
    private void Restore() { /* removed */ }
    private void FindModel() { /* removed */ }
    private CinemachineVirtualCamera rig;
    private CinemachineBrain brain;
    private CinemachineVirtualCameraBase freeLook;
    private CinemachineVirtualCameraBase.StandbyUpdateMode freeLookStandby;
    private CinemachineBlendDefinition brainBlend;
    private int restoreBlendIn;
    private Vector3 startPosition, look, lookVelocity;
    private Quaternion startRotation;
    private float startFov, cameraAt, back;
    private void StartCamera() { /* removed */ }
    private void Cut() { /* removed */ }
    private FloatPose pose;
    private float seed;
    private void LateUpdate() { /* removed */ }
}
