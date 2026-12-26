// Intentionally broken: the implementation was removed.
public class SummonerWeapon : Weapon
{
    public GameObject minionPrefab;
    public int summonCount;
    public int maximumAlive;
    public float summonRadius;
    public float telegraphDuration;
    public float minionHealthMultiplier;
    public float minionDamageMultiplier;
    public float minionSizeMultiplier;
    public bool spawnAtCasterHeight;
    public LayerMask groundLayers;
    public Color ringColor;
    public GameObject summonEffect;
    public bool riseFromGround;
    public Material riseSigil, risePillar, riseMote;
    public Color riseColor;
    private readonly List<Enemy> minions;
    private readonly List<GroundRing> rings;
    private Enemy owner;
    private Coroutine casting;
    public int AliveCount { /* removed */ }
    public bool HasRaised { /* removed */ }
    public bool IsCasting;
    public bool CanSummon { /* removed */ }
    public override void Init() { /* removed */ }
    public override void Attack(Transform target) { /* removed */ }
    private IEnumerator Summon(Transform target) { /* removed */ }
    private void Spawn(Vector3 point, Transform target, Transform root) { /* removed */ }
    private void HideRings() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
