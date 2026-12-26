// Intentionally broken: the implementation was removed.
public sealed class EnemyTacticsSettings : ScriptableObject
{
    public sealed class FormationRule
    {
        public EnemyFormationSettings formation;
        public bool recoveryOnly;
        public float weight;
        public int minimumMembers;
        public Vector2 distanceRange;
        public float maximumPlayerSpeed;
        public string requiredRole;
    }
    public sealed class MobRule
    {
        public GameObject prefab;
        public EnemyFormationSettings movementPreset;
        public float weight;
        public string role;
        public bool canForm;
        public Vector2Int squadSize;
        public int minimumLevel;
        public int biomeMask;
    }
    public MobRule[] mobs;
    public Vector2Int squadSize;
    public float tacticalSquadChance;
    public float scatterRadius;
    public float spawnSpacing;
    public int placementAttempts;
    public int squadsPerTick;
    public int spawnSectors;
    public int chunkPlacementAttempts;
    public float maximumSpawnSlope;
    public float groundOffset;
    public float spawnBodyRadius;
    public float spawnBodyHeight;
    public float approachAngleSpread;
    public float flankingDistance;
    public float directAttackDistance;
    public float maximumFlankTime;
    public float speedVariation;
    public bool enableFormations;
    public Vector2 initialDelay;
    public float decisionInterval;
    public float formationChance;
    public Vector2 formationDuration;
    public Vector2 formationCooldown;
    public float transitionTime;
    public float breakDistance;
    public float minimumSurvivorFraction;
    public float conditionGrace;
    public bool avoidImmediateRepeat;
    public float formationAngleVariation;
    public FormationRule[] formations;
    public float squadAlertRadius;
    public float squadPursuitDistance;
    public float assemblyTimeout;
    public float assemblyTolerance;
    public float assemblyReadyFraction;
    public float minimumShapeHold;
    public float formationAttackFraction;
    public float attackReadyDistance;
    public Vector2 attackDelay;
    public bool maintainFormation;
    public float regroupDistance;
    public float regroupSpacing;
    public float regroupRetryInterval;
    public float assaultAfter;
    public float assaultAttackFraction;
    private void OnValidate() { /* removed */ }
    private static Vector2 Ordered(Vector2 range);
    public static float Sample(Vector2 range);
}
