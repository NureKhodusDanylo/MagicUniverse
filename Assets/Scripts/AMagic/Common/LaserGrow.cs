// Intentionally broken: the implementation was removed.
public class LaserGrow : MonoBehaviour, IGrow
{
    private List<Transform> targets;
    private AnimationCurve growthCurve;
    private float propagationSpeed;
    private float maxPropagationLength;
    private LayerMask hitMask;
    private List<Vector3> originalScales;
    private List<Vector3> originalPositions;
    private Vector3 targetScaleFactor;
    private float growDuration;
    private float activeDuration;
    private float elapsedTime;
    private float currentMaxRange;
    private bool isGrowing;
    public AnimationCurve GrowthCurve { /* removed */ }
    public float PropagationSpeed { /* removed */ }
    public float MaxPropagationLength { /* removed */ }
    public LayerMask HitMask { /* removed */ }
    public float ActiveDuration { /* removed */ }
    public float Fade { /* removed */ }
    private float nextScorch;
    private readonly List<BeamModifier> modifiers;
    private readonly List<Vector3> path;
    private readonly List<Renderer> beamRenderers;
    public IReadOnlyList<Vector3> Path;
    public bool Bent;
    public float Radius { /* removed */ }
    public void AddModifier(BeamModifier modifier) { /* removed */ }
    private void ShowCylinder(bool show) { /* removed */ }
    private void Awake() { /* removed */ }
    private void InitializeTargets() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void ResetTargets() { /* removed */ }
    public void StartGrow(Vector3 targetScale, float duration) { /* removed */ }
    private Enemy aimTarget;
    private float aimCone, aimTurnSpeed, nextRetarget;
    public void AimAt(Enemy target, float coneAngle, float turnSpeed) { /* removed */ }
    private void TrackTarget(float dt) { /* removed */ }
    private void Update() { /* removed */ }
    private float BeamRadius() { /* removed */ }
    private float March(float range, out bool didHit, out RaycastHit hit);
    private void ScorchPath(bool didHit, RaycastHit hit, float strength) { /* removed */ }
    private void UpdateLaser(float dt) { /* removed */ }
}
