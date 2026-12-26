// Intentionally broken: the implementation was removed.
public class EnemySpawnVfx : MonoBehaviour
{
    public Color color;
    public float materialiseDelay;
    public float circleRadius;
    public float beamHeight;
    private Renderer[] renderers;
    private GameObject circle;
    private GameObject beam;
    private MaterialPropertyBlock circleBlock;
    private float start;
    private bool shown;
    public static void Play(GameObject enemy, Color color, float delay) { /* removed */ }
    private void Start() { /* removed */ }
    private void Update() { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
