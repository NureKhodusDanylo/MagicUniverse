// Intentionally broken: the implementation was removed.
public class SmokeSphereFx : MonoBehaviour
{
    private Material smoke;
    public Color smokeColor;
    public Color moteColor;
    public Color flashColor;
    public float thickness;
    public bool blastOut;
    private SpellArea area;
    private SphereCollider hitbox;
    private ParticleSystem body, rim, motes, blast;
    private Light flash;
    private bool exploded;
    private float explodedAt;
    private static Shader shardShader;
    private void Awake() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private float Radius;
    private void Shape(float radius) { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private ParticleSystem Smoke(string name) { /* removed */ }
    private ParticleSystem Motes() { /* removed */ }
}
