// Intentionally broken: the implementation was removed.
public sealed class EnemyFormationAgent : MonoBehaviour
{
    public enum FormationMode { /* removed */ }
    public enum ClusterShape { /* removed */ }
    private EnemyFormationSettings settings;
    private string squadId;
    private bool drawGizmos;
    private static readonly List<EnemyFormationAgent> ActiveAgents;
    private static readonly List<Group> Groups;
    private EnemyStateManager owner;
    private Transform target;
    private Group group;
    private int slot;
    private EnemyTacticsSettings tactics;
    private string role;
    private bool canForm;
    private string alertGroup;
    private float alertRadius, pursuitDistance;
    private float approachAngle;
    private bool flankReached;
    private float flankUntil;
    private float speedMultiplier;
    private float formationBlend;
    private float blendUpdatedAt;
    public bool IsForming;
    public bool IsHoldingShape;
    private float PursuitLimit;
    public bool ShouldKeepSquadTarget;
    public float FormationBlend;
    private bool engaging, closeQuarters;
    private float leaseUntil;
    private float nextEngageTime;
    private Vector3 desiredPosition;
    private Vector3 transitionOrigin;
    private bool KeepsDistance;
    public EnemyFormationSettings Settings;
    public bool IsConfigured;
    public bool IsEngaging;
    public bool SuppressAttacks { /* removed */ }
    private float marchDistance, marchSpeed;
    public bool IsMarching;
    public void March(float untilDistance, float speed) { /* removed */ }
    public CrowdShape Crowd { /* removed */ }
    private int crowdPlace;
    public void JoinCrowd(CrowdShape crowd, int place) { /* removed */ }
    public float MoveSpeed;
    public Vector3 DesiredPosition;
    public string FormationGroup;
    private static void ResetRegistry() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void OnDisable() { /* removed */ }
    public void Bind(EnemyStateManager manager);
    public void Configure(EnemyFormationSettings preset, string squad { /* removed */ }
    public float PursuitDistance { /* removed */ }
    public void JoinAlertGroup(string group, float radius, float pursuit) { /* removed */ }
    public void SetTarget(Transform value) { /* removed */ }
    public void ClearTarget() { /* removed */ }
    public void RequestReformation() { /* removed */ }
    public void FinishAttack(float cooldown) { /* removed */ }
    public Vector3 GetDesiredPosition(Transform requestedTarget) { /* removed */ }
    public bool CanAttack { /* removed */ }
    public Vector3 GetVelocity(Transform requestedTarget) { /* removed */ }
    private bool UsesFormation;
    private Vector3 LoosePosition() { /* removed */ }
    private Vector3 RadialPosition(float distance) { /* removed */ }
    private static Vector3 Horizontal(Vector3 v) { /* removed */ }
    private sealed class Group
    {
        public readonly Transform Target;
        public readonly EnemyFormationSettings BasePreset;
        public readonly EnemyTacticsSettings Tactics;
        public EnemyFormationSettings Preset;
        public bool IsForming { /* removed */ }
        private EnemyTacticsSettings.FormationRule activeRule;
        private EnemyFormationSettings lastFormation;
        private float nextDecision, endAt, invalidSince;
        private int startingCount;
        private bool regroupPending, hasCasualties;
        private float assembledAt;
        public bool Assembled;
        private int ParticipantCount;
        public bool IsParticipant(int index);
        private readonly float spottedAt;
        public bool Assaulting;
        public int AssaultAttackers;
        public bool CanAttackFromShape;
        public bool CanReleaseAttacker;
        private int ReadyCount() { /* removed */ }
        private float orientation;
        private Vector3 previousTarget;
        private float targetSpeed;
        public readonly string Id;
        private readonly List<EnemyFormationAgent> members;
        public int Count { /* removed */ }
        public int AttackerCount { /* removed */ }
        public Group(Transform t, EnemyFormationSettings p, string id, EnemyTacticsSettings tactics) { /* removed */ }
        public void RequestReformation() { /* removed */ }
        public void Tick() { /* removed */ }
        private bool FitsBest(EnemyTacticsSettings.FormationRule rule, int size);
        private void ResetTransition() { /* removed */ }
        public Vector3 StagingPosition(int index) { /* removed */ }
        private bool Eligible(EnemyTacticsSettings.FormationRule rule, bool continuing, bool ignoreRepeat { /* removed */ }
        private void Reassign() { /* removed */ }
        public void Join(EnemyFormationAgent agent) { /* removed */ }
        public void Leave(EnemyFormationAgent agent) { /* removed */ }
        private void RebuildRing() { /* removed */ }
        public Vector3 Position(int index) { /* removed */ }
    }
    private void OnDrawGizmosSelected() { /* removed */ }
}
