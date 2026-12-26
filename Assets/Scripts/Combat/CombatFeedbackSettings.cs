// Intentionally broken: the implementation was removed.
public sealed class CombatFeedbackSettings : ScriptableObject
{
    public Color playerHitColor;
    public float playerHitDuration;
    public float playerHitStrength;
    public Color crackColor;
    public float crackScale;
    public float crackWidth;
    public float hitPulseDuration;
    public float hitPulseStrength;
    public Color enemyImpact;
    public Color playerImpact;
    public int impactParticles;
    public int maximumParticles;
    public float impactSpeed;
    public float popupHold;
    public float popupTravel;
    public int maximumPopups;
    public int popupFontSize;
    public float slashRadiusMultiplier;
    public float slashWidthMultiplier;
    public float slashBrightness;
    public static CombatFeedbackSettings Load();
}
