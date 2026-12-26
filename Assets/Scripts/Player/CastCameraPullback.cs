// Intentionally broken: the implementation was removed.
public class CastCameraPullback : MonoBehaviour
{
    public float distanceMultiplier;
    public float extraHeight;
    public float centreScreenX;
    public float pullTime;
    public float returnTime;
    public float holdAfterCast;
    public MagicFormSelector selector;
    public MagicWeapon weapon;
    private CinemachineFreeLook freeLook;
    private readonly CinemachineFreeLook.Orbit[] baseOrbits;
    private readonly float[] baseScreenX;
    private float blend;
    private float lastWantedTime;
    private bool captured;
    private void Awake() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void Capture() { /* removed */ }
    private void OnDisable() { /* removed */ }
}
