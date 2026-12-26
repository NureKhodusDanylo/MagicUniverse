// Intentionally broken: the implementation was removed.
public struct HitTraits
{
    public float armorPierce;
    public float percentMaxHp;
    public float ramp, rampMax;
    public float execute;
    public float shieldDamage;
    public string channel;
    public bool rider;
    public bool Any;
    public float ShieldMultiplier;
    public bool IsMelee;
    public HitTraits With(HitTraits extra) { /* removed */ }
}
public static class DamageRamp
{
    public const float Window;
    private struct State
    {
        public float multiplier, lastHit;
    }
    private static readonly Dictionary<(IDamageable, string), State> states;
    private static float sweptAt;
    public static float Next(IDamageable target, string channel, float step, float max) { /* removed */ }
    private static void Sweep(float now) { /* removed */ }
}
