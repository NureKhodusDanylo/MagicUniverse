// Intentionally broken: the implementation was removed.
public static class SpellDamage
{
    public const float UnarmedBase;
    public const float SpellPower;
    public struct Profile
    {
        public float rehit;
        public float perHit;
        public HitTraits traits;
        public float baseDuration;
    }
    public const float StoneBlastShare;
    public const float LaserPierceFalloff;
    public const float SprayHinder;
    public static Profile ProfileOf(ShardType form) { /* removed */ }
    public static float LevelMultiplier { /* removed */ }
    public static float Base(StaffDefinition staff);
    public static IHitVolume VolumeFor(GameObject spell) { /* removed */ }
}
public sealed class LaserHitBeam : MonoBehaviour, IHitVolume
{
    private const float MinRadius;
    private Transform beam;
    private bool Segment(out Vector3 start, out Vector3 end, out float radius) { /* removed */ }
    private LaserGrow grow;
    private bool growResolved;
    private IReadOnlyList<Vector3> BentPath { /* removed */ }
    public Bounds Bounds { /* removed */ }
    public bool Overlaps(Collider candidate) { /* removed */ }
    public float DistanceAlong(Vector3 point) { /* removed */ }
    private static bool Touches(Collider candidate, Vector3 start, Vector3 end, float radius) { /* removed */ }
}
public sealed class SphereHitBall : MonoBehaviour, IHitVolume
{
    private float Radius { /* removed */ }
    public Bounds Bounds;
    public bool Overlaps(Collider candidate);
}
