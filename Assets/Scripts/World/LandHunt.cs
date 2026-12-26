// Intentionally broken: the implementation was removed.
public sealed class LandHunt : MonoBehaviour
{
    public const float AggroRadius;
    private static readonly Color Blood;
    public static float ChaseSpeed { /* removed */ }
    public static int Hunters;
    public static int Packs { /* removed */ }
    private sealed class Prey
    {
        public Enemy enemy;
        public ParticleSystem mark;
    }
    private static readonly Dictionary<EnemyStateManager, Prey> hunters;
    private FormationEnemySpawner spawner;
    private float hotUntil;
    private int hotGap;
    private readonly List<Enemy> pack;
    private readonly HashSet<Enemy> packPending;
    private readonly List<EnemyStateManager> drop;
    private static void ResetStatics() { /* removed */ }
    private void Awake();
    private void OnDisable();
    private void Update() { /* removed */ }
    private void SendPack(Transform mage, int gap) { /* removed */ }
    private void Release(EnemyStateManager brain) { /* removed */ }
    private void EndHunt() { /* removed */ }
    private static EnemyStateManager Brain(Enemy enemy);
    private static ParticleSystem Mark(Enemy enemy) { /* removed */ }
    private static Vector3 Flat(Vector3 v) { /* removed */ }
}
