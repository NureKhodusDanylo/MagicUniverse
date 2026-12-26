// Intentionally broken: the implementation was removed.
namespace Assets.Scripts.Enemy.BiomeFormations
{
    public sealed class SpawnFormationConfig
    {
        public string formationName;
        public FormationShapeType shapeType;
        public float weight;
        public bool autoAggro;
        public GameObject customPrefab;
        public EnemyFormationSettings customMovementPreset;
        public float combatRadius;
        public float formationMoveSpeed;
        public string requiredRole;
        public bool allowReducedFormation;
        public int minimumFormationMembers;
        public Vector2 formationDistance;
        public float maximumPlayerSpeed;
        public FormationPlacementSide linePlacement;
        public int lineLength;
        public int lineWidth;
        public float lineLengthSpacing;
        public float lineWidthSpacing;
        public float lineDistance;
        public float ringRadius;
        public int ringEnemyCount;
        public float ringAngleOffset;
        public FormationPlacementSide trianglePlacement;
        public int triangleEnemyCount;
        public float triangleRowSpacing;
        public float triangleLateralSpacing;
        public float triangleDistance;
        public bool trianglePointTowardsPlayer;
        public FormationPlacementSide clusterPlacement;
        public int clusterEnemyCount;
        public float clusterRadius;
        public float clusterDistance;
        public int raidDirections;
        public int raidEnemiesPerDirection;
        public float raidSpawnRadius;
        public float raidGroupSpacing;
        public float orbitRadius;
        public int orbitEnemyCount;
        public float orbitSpeed;
        public bool orbitClockwise;
        public int multiLineCount;
        public int enemiesPerLine;
        public float multiLineSpacing;
        public float multiLineDistance;
        public FormationPlacementSide pincerPlacement;
        public int pincerEnemiesPerArm;
        public float pincerArmSpacing;
        public float pincerOpeningAngle;
        public float pincerDistance;
        public int spiralEnemyCount;
        public float spiralStartRadius;
        public float spiralEndRadius;
        public float spiralCoils;
        public float doubleRingInnerRadius;
        public int doubleRingInnerCount;
        public float doubleRingOuterRadius;
        public int doubleRingOuterCount;
        public FormationPlacementSide arcPlacement;
        public float arcRadius;
        public float arcAngle;
        public int arcEnemyCount;
        public int ExpectedEnemyCount { /* removed */ }
    }
}
