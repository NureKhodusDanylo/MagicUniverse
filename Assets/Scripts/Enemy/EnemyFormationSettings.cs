// Intentionally broken: the implementation was removed.
public sealed class EnemyFormationSettings : ScriptableObject
{
    public EnemyFormationAgent.FormationMode mode;
    public string formationGroup;
    public float preferredDistance;
    public float ringRadius;
    public float ringAngleOffset;
    public float orbitSpeed;
    public bool slotsAroundTarget;
    public float moveSpeed;
    public float stoppingDistance;
    public float slowingDistance;
    public float separationDistance;
    public float separationStrength;
    public int clusterSize;
    public EnemyFormationAgent.ClusterShape clusterShape;
    public float clusterSpacing;
    public int clusterColumns;
    public Vector2[] customSlots { /* removed */ }
    public bool approachForAttack;
    public int maxSimultaneousAttackers;
    public float returnToFormationTime;
    public float attackPositionTolerance;
    public float approachTimeout;
    public int GroupSize;
    public Vector3 GetLocalSlot(int slot) { /* removed */ }
    public float GroupExtent { /* removed */ }
}
