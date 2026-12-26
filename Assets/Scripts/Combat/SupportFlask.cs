// Intentionally broken: the implementation was removed.
public class SupportFlask : ArtilleryProjectile
{
    public enum Effect { /* removed */ }
    public Effect effect;
    public float potency;
    public float shieldDuration;
    public string onlyNamePrefix;
    public static bool NameMatches(string name, string prefixes) { /* removed */ }
    protected override void Explode() { /* removed */ }
}
