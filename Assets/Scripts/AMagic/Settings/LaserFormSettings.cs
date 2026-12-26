// Intentionally broken: the implementation was removed.
public class LaserFormSettings : ScriptableObject
{
    public float duration;
    public float laserScaleMultiplier;
    public float laserDurationMultiplier;
    public float growDuration;
    public AnimationCurve growthCurve;
    public float propagationSpeed;
    public float maxPropagationLength;
    public bool aimAssist;
    public float aimAssistAngle;
    public float aimTurnSpeed;
    public LinearDistributionConfig laserModifyConfig { /* removed */ }
    public float perpendicularAngle;
    public ProjectileLaunchConfig projectileLaunchConfig { /* removed */ }
    public SphereDistributionConfig projectileSphereConfig { /* removed */ }
    public SphereDistributionConfig sphereModifyConfig { /* removed */ }
    public FanDistributionConfig sprayModifyConfig { /* removed */ }
}
