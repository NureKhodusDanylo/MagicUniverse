// Intentionally broken: the implementation was removed.
public readonly struct MeleeSpellFrame
{
    public readonly Vector3 position;
    public readonly Quaternion rotation;
    public MeleeSpellFrame(Vector3 position, Quaternion rotation) { /* removed */ }
    public MeleeSpellFrame(Vector3 position, Vector3 forward) { /* removed */ }
    public MeleeSpellFrame Child(MeleeSpellNode node);
}
public sealed class MeleeSpellProjectile : MonoBehaviour
{
    public const int MaxLive;
    private static readonly Collider[] Overlaps;
    private static readonly RaycastHit[] RayHits;
    public static int Live { /* removed */ }
    private MeleeSpellCaster caster;
    private MeleeSpellTree tree;
    private MeleeProjectileDef def;
    private int index, castId;
    private float roll, startedAt, damage, nextHomingScan;
    private Transform ownerRoot, homingTarget;
    private MeleeSpellMotionState motion;
    private MeleeSpellVisual visual;
    private bool finished, counted, hitChildrenSpawned;
    private readonly Dictionary<IDamageable, float> nextHit;
    private readonly Dictionary<IDamageable, int> rank;
    public MeleeProjectileDef Def;
    private float Age;
    private float Progress;
    private float Radius;
    public static MeleeSpellProjectile Spawn(MeleeSpellCaster caster, MeleeSpellTree tree, int index, int castId, MeleeSpellFrame frame, float damage) { /* removed */ }
    private void Begin(MeleeSpellCaster owner, MeleeProjectileDef definition, float nodeRoll, int nodeIndex, int cast, MeleeSpellFrame frame, float baseDamage) { /* removed */ }
    private MeleeSpellFrame SnapToGround(MeleeSpellFrame frame) { /* removed */ }
    private void FixedUpdate() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void Sample();
    private Vector3? HomingPoint() { /* removed */ }
    private Transform FindHomingTarget() { /* removed */ }
    private bool HitsWorld(Vector3 from, Vector3 step, out Vector3 stop) { /* removed */ }
    private void ScanTargets() { /* removed */ }
    private static void SortByDistance(Vector3 center, int count) { /* removed */ }
    private void Push(Collider target, Vector3 direction) { /* removed */ }
    private bool IsOwner(Collider candidate);
    private bool IsEnemy(Collider candidate, out IDamageable target) { /* removed */ }
    private static float lastChildSpawnSfxTime;
    private static float lastExpireSfxTime;
    private void Expire(bool hitWall { /* removed */ }
    private void PlaySpawnSfx() { /* removed */ }
    private void PlayExpireSfx(bool hitWall) { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
