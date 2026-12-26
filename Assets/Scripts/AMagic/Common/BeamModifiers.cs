// Intentionally broken: the implementation was removed.
public struct BeamCursor
{
    public Vector3 Position;
    public Vector3 Direction;
    public Vector3 Up;
    public float Travelled;
    public float Time;
    public int Bounces;
}
public abstract class BeamModifier
{
    public virtual bool KeepsAim;
    public virtual void Begin(ref BeamCursor c) { /* removed */ }
    public virtual void Step(ref BeamCursor c, float ds) { /* removed */ }
    public virtual bool OnHit(ref BeamCursor c, RaycastHit hit);
}
public sealed class BeamCurve : BeamModifier
{
    private readonly float degreesPerMeter, roll;
    private Vector3 axis;
    public BeamCurve(float degreesPerMeter, float roll) { /* removed */ }
    public override bool KeepsAim;
    public override void Begin(ref BeamCursor c);
    public override void Step(ref BeamCursor c, float ds) { /* removed */ }
}
public sealed class BeamWave : BeamModifier
{
    private readonly float amplitude, wavelength, scroll, roll;
    private Vector3 axis;
    public BeamWave(float amplitude, float wavelength, float scroll, float roll) { /* removed */ }
    public override void Begin(ref BeamCursor c) { /* removed */ }
    public override void Step(ref BeamCursor c, float ds) { /* removed */ }
}
public sealed class BeamBounce : BeamModifier
{
    private readonly int maxBounces;
    private int bounces;
    public BeamBounce(int maxBounces);
    public override void Begin(ref BeamCursor c);
    public override bool OnHit(ref BeamCursor c, RaycastHit hit) { /* removed */ }
}
public sealed class BeamChain : BeamModifier
{
    private readonly int maxJumps;
    private readonly float jumpRange;
    private readonly System.Collections.Generic.HashSet<Enemy> struck;
    private int jumps;
    public BeamChain(int maxJumps, float jumpRange) { /* removed */ }
    public override void Begin(ref BeamCursor c) { /* removed */ }
    public override bool OnHit(ref BeamCursor c, RaycastHit hit) { /* removed */ }
}
public sealed class BeamHoming : BeamModifier
{
    private readonly float degreesPerMeter, cone, range;
    private Enemy target;
    private float nextSearch;
    public BeamHoming(float degreesPerMeter, float cone, float range) { /* removed */ }
    public override void Begin(ref BeamCursor c) { /* removed */ }
    public override void Step(ref BeamCursor c, float ds) { /* removed */ }
}
public sealed class BeamSweep : BeamModifier
{
    private readonly float arc, speed, roll;
    public BeamSweep(float arc, float speed, float roll) { /* removed */ }
    public override bool KeepsAim;
    public override void Begin(ref BeamCursor c) { /* removed */ }
}
public static class BeamPath
{
    private const float MinStep;
    private const int MaxSteps;
    public static float March(Vector3 origin, Vector3 forward, Vector3 up, float time, float range, int mask, System.Collections.Generic.IReadOnlyList<BeamModifier> modifiers, System.Collections.Generic.List<Vector3> path, out bool didHit, out RaycastHit hit) { /* removed */ }
    public static float Length(System.Collections.Generic.IReadOnlyList<Vector3> path) { /* removed */ }
    public static void Sample(System.Collections.Generic.IReadOnlyList<Vector3> path, float distance, out Vector3 position, out Vector3 heading) { /* removed */ }
}
