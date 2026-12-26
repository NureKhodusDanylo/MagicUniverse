// Intentionally broken: the implementation was removed.
public sealed class CastleRunEffects : MonoBehaviour
{
    public const float GiftDecaySeconds;
    static CastleRunEffects instance;
    static Material lineMaterial, fireMaterial;
    Player player;
    float bonusMaxHealth, surfaceTimer;
    static void ResetStatics();
    public static CastleRunEffects Ensure() { /* removed */ }
    public static Player FindPlayer() { /* removed */ }
    void OnEnable();
    void OnDisable() { /* removed */ }
    void Bind(Player target) { /* removed */ }
    public void AddMaxHealth(float amount) { /* removed */ }
    public void ResetRun() { /* removed */ }
    public void Refresh() { /* removed */ }
    float ModifyIncoming(float damage);
    void HandleKill(Enemy enemy) { /* removed */ }
    void Update() { /* removed */ }
    public float SecondsUntilDecay;
    void HandleDeath() { /* removed */ }
    public static void Chain(Enemy from,float damage,int jumps,float radius,Color color,bool sequential) { /* removed */ }
    public static void FreeProjectile(Transform owner) { /* removed */ }
    public static void Puddle(Vector3 point,bool inferno) { /* removed */ }
    static void Line(Vector3 a,Vector3 b,Color color) { /* removed */ }
}
public sealed class BurningPuddle : MonoBehaviour
{
    float radius, until, dps, next;
    public void Configure(float r,float duration,float damagePerSecond) { /* removed */ }
    void Update() { /* removed */ }
}
