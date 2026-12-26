// Intentionally broken: the implementation was removed.
public class ChainerWeapon : Weapon
{
    public Transform hand;
    public GameObject tipPrefab;
    public Material linkMaterialA, linkMaterialB, hazardMaterial, trailMaterial;
    public GameObject impactEffect;
    public float linkLength;
    public bool sparks;
    public bool dangerStrip;
    public bool snareOnTouch;
    public Color glowColor;
    public Color warningColor;
    public float maxRange;
    public float flightSpeed;
    public float arcHeight;
    public float leadFactor;
    public float scatter;
    public LayerMask groundLayers;
    public LayerMask obstacleLayers;
    public float impactRadius;
    public float chainDamageFraction;
    public float hazardRadius;
    public float hitInterval;
    public float holdTime;
    public float breakStretch;
    public Animator animator;
    public string holdLayer;
    public float holdBlendSpeed;
    public Transform holdUpperArm, holdLowerArm;
    public Transform holdFacing;
    public bool ChainOut { /* removed */ }
    public event System.Action<Player> Snared;
    private bool letGo, snared;
    public void LetGo();
    private int holdLayerIndex;
    private float holdWeight;
    private ChainRope rope;
    private Enemy owner;
    private Player victim;
    private Collider victimBody;
    private GroundRing marker;
    private float nextChainHit;
    private Coroutine running;
    public override void Init() { /* removed */ }
    public override void Attack(Transform target) { /* removed */ }
    private IEnumerator Throw(Transform target) { /* removed */ }
    private bool Dead;
    private void Update() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private float StrikeDamage { /* removed */ }
    private Vector3 LandingPoint(Transform target) { /* removed */ }
    private void TouchChain() { /* removed */ }
    private void Snare() { /* removed */ }
    private void Release() { /* removed */ }
    public override void EndAttack() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
