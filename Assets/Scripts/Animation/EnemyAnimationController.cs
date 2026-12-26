// Intentionally broken: the implementation was removed.
public class EnemyAnimationController : MonoBehaviour, IInitializable, IDisposable
{
    protected EnemyStateManager enemyStateManager;
    protected Animator animationController;
    private GameObject smertVFX;
    private Renderer dissolveRenderer;
    private float dissolveDuration;
    protected string stayTrigger;
    protected string runTrigger;
    protected string attackTrigger;
    protected string deathTrigger;
    private bool locomotionBySpeed;
    private float runAbove;
    private float standDelay;
    private readonly List<Material> dissolveInstances;
    private readonly HashSet<int> parameters;
    private bool subscribed;
    protected bool isDead;
    private bool pursuing, running;
    private float slowSince;
    public Animator Animator;
    protected virtual bool RootMotionOnDeath;
    public virtual void Init() { /* removed */ }
    public void Dispose() { /* removed */ }
    private void OnDestroy();
    protected bool SetTrigger(string trigger) { /* removed */ }
    protected void ResetTrigger(string trigger) { /* removed */ }
    private bool HasTrigger(string trigger);
    private void Stand() { /* removed */ }
    private void Run() { /* removed */ }
    private void AfterAttack() { /* removed */ }
    private float HorizontalSpeed { /* removed */ }
    private void Update() { /* removed */ }
    private void Attack() { /* removed */ }
    protected virtual void PlayAttack();
    private void OnDeath() { /* removed */ }
    private VisualEffect deathVfx;
    private CombatDamageVisual deathCracks;
    private List<ParticleSystem> deathShards;
    private string dissolveProperty;
    private IEnumerator CrumbleCoroutine(GolemCrumble crumble, bool blast { /* removed */ }
    private IEnumerator DissolveCoroutine() { /* removed */ }
}
