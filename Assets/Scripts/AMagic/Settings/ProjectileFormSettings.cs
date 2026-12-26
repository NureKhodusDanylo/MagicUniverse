// Intentionally broken: the implementation was removed.
public class ProjectileFormSettings : ScriptableObject
{
    public float force;
    public float torqueStrength;
    public float growDuration;
    public float duration;
    public LinearDistributionConfig laserModifyConfig { /* removed */ }
    public ProjectileLaunchConfig projectileModifyConfig { /* removed */ }
    public float projectileModifyScaleMultiplier;
    public float fortificationHP;
    public float fortificationGrowDuration;
    public float fortificationUndergroundOffset;
    public float fortificationVisualScaleMultiplier;
    public Color fortificationDamageFlashColor;
    public float fortificationDamageFlashDuration;
    public SphereDistributionConfig sphereModifyConfig { /* removed */ }
    public FanDistributionConfig sprayModifyConfig { /* removed */ }
    public int sprayRepeatCount;
}
