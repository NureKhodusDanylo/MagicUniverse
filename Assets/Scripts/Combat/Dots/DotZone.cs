// Intentionally broken: the implementation was removed.
public sealed class DotZone : MonoBehaviour
{
    public float radius, duration, interval;
    public Color color;
    private Action<DotZone> pulse, end;
    private float age, nextPulse;
    public static DotZone Create(Vector3 at, float radius, float duration, float interval, Color color, Action<DotZone> pulse, Action<DotZone> end { /* removed */ }
    private void Update() { /* removed */ }
}
