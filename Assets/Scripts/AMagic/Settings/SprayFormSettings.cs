// Intentionally broken: the implementation was removed.
public class SprayFormSettings : ScriptableObject
{
    public float growDuration;
    public float duration;
    public float laserModifyScaleFactor;
    public ProjectileLaunchConfig projectileLaunchConfig { /* removed */ }
    public SphereDistributionConfig projectileSphereConfig { /* removed */ }
    public SphereDistributionConfig sphereModifyConfig { /* removed */ }
    public FanDistributionConfig sprayModifyConfig { /* removed */ }
    public float flyDistance;
    public float flyDuration;
    public AnimationCurve flyCurve;
}
