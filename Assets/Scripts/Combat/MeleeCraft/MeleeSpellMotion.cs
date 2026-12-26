// Intentionally broken: the implementation was removed.
public struct MeleeSpellMotionState
{
    public Vector3 origin, carrier, direction, position, forward;
    public float time, fall, travelled, seed;
    public static MeleeSpellMotionState Start(MeleeSpellFrame frame, float seed) { /* removed */ }
    public void Step(MeleeProjectileDef d, float dt, Vector3? homingTarget) { /* removed */ }
    private float Speed(MeleeProjectileDef d) { /* removed */ }
    private Vector3 Lateral(MeleeProjectileDef d) { /* removed */ }
    public bool Finished(MeleeProjectileDef d) { /* removed */ }
}
